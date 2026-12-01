<#
.SYNOPSIS
    Prueba de humo de TareasV2 contra MySQL real.
.DESCRIPTION
    Compila y arranca la Api en http://localhost:5080 (entorno Development, con los user-secrets del desarrollador),
    recorre el contrato con usuarios nuevos y detiene la Api al terminar. No lee ni muestra secretos.
    Los usuarios y tareas creados se quedan en la base, con prefijo "humo_" para identificarlos.
.EXAMPLE
    pwsh -File pruebas/humo.ps1
#>
[CmdletBinding()]
param(
    [string] $UrlBase = 'http://localhost:5080',
    [int] $SegundosEsperaArranque = 60
)

$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$proyecto = Join-Path $raiz 'src/TareasV2.Api'
$bitacora = Join-Path ([IO.Path]::GetTempPath()) 'tareasv2-humo-api.log'
$resultados = [System.Collections.Generic.List[object]]::new()

function Invoke-Api {
    param([string] $Metodo, [string] $Ruta, [object] $Cuerpo, [string] $Token)
    $parametros = @{
        Uri                = "$UrlBase$Ruta"
        Method             = $Metodo
        SkipHttpErrorCheck = $true
        Headers            = @{}
    }
    if ($Token) { $parametros.Headers['Authorization'] = "Bearer $Token" }
    if ($null -ne $Cuerpo) {
        $parametros.Body = ($Cuerpo | ConvertTo-Json -Compress)
        $parametros.ContentType = 'application/json'
    }
    $r = Invoke-WebRequest @parametros
    $json = $null
    if ($r.Content) { try { $json = $r.Content | ConvertFrom-Json } catch { } }
    [pscustomobject]@{ Codigo = [int]$r.StatusCode; Json = $json; Crudo = [string]$r.Content }
}

function Test-Caso {
    param([string] $Nombre, [scriptblock] $Condicion, [string] $Detalle = '')
    $ok = $false
    try { $ok = [bool](& $Condicion) } catch { $Detalle = "$Detalle excepción: $($_.Exception.Message)" }
    $resultados.Add([pscustomobject]@{ Resultado = $(if ($ok) { 'OK' } else { 'FALLA' }); Caso = $Nombre; Detalle = $(if ($ok) { '' } else { $Detalle }) })
}

function Get-CreatedAtCrudo([string] $Json) {
    # Se extrae del texto porque ConvertFrom-Json convierte las fechas y perdería el formato original.
    if ($Json -match '"createdAt":"([^"]+)"') { $Matches[1] }
}

function Get-Campos($Objeto) { ($Objeto.PSObject.Properties.Name | Sort-Object) -join ',' }

# --- Arranque -------------------------------------------------------------------------------------
Write-Host 'Compilando...'
dotnet build $proyecto --nologo -v quiet | Out-Null
if ($LASTEXITCODE -ne 0) { throw 'La compilación falló.' }

Write-Host "Arrancando la Api (bitácora en $bitacora)..."
$proceso = Start-Process dotnet -ArgumentList @('run', '--project', $proyecto, '--no-build', '--launch-profile', 'http') `
    -RedirectStandardOutput $bitacora -RedirectStandardError "$bitacora.err" -PassThru -WindowStyle Hidden

try {
    $limite = (Get-Date).AddSeconds($SegundosEsperaArranque)
    $lista = $false
    while ((Get-Date) -lt $limite -and -not $proceso.HasExited) {
        try {
            if ((Invoke-WebRequest "$UrlBase/api/tasks" -SkipHttpErrorCheck -TimeoutSec 2).StatusCode -eq 401) { $lista = $true; break }
        } catch { }
        Start-Sleep -Milliseconds 500
    }
    if (-not $lista) {
        Write-Host '--- Últimas líneas de la bitácora ---'
        Get-Content $bitacora, "$bitacora.err" -Tail 30 -ErrorAction SilentlyContinue
        throw 'La Api no arrancó a tiempo.'
    }
    Write-Host "Api arriba. Recorriendo el contrato contra MySQL...`n"

    # --- Registro -------------------------------------------------------------------------------
    $sufijo = Get-Date -Format 'yyMMddHHmmssfff'
    $userA = "humo_a_$sufijo"
    $userB = "humo_b_$sufijo"
    $clave = 'clave-de-humo-123'

    $r = Invoke-Api POST /api/auth/register @{ username = $userA; password = $clave }
    Test-Caso 'register válido → 201 {id, username}' { $r.Codigo -eq 201 -and (Get-Campos $r.Json) -eq 'id,username' -and $r.Json.username -eq $userA } "$($r.Codigo) $($r.Crudo)"
    $idA = $r.Json.id

    $r = Invoke-Api POST /api/auth/register @{ username = $userA; password = $clave }
    Test-Caso 'register repetido → 409 {error}' { $r.Codigo -eq 409 -and (Get-Campos $r.Json) -eq 'error' } "$($r.Codigo) $($r.Crudo)"

    $r = Invoke-Api POST /api/auth/register @{ username = $userA.ToUpperInvariant(); password = $clave }
    Test-Caso 'register mismo usuario en MAYÚSCULAS → 409 (collation)' { $r.Codigo -eq 409 } "$($r.Codigo) $($r.Crudo)"

    $r = Invoke-Api POST /api/auth/register @{ username = 'ab'; password = $clave }
    Test-Caso 'register username de 2 → 400' { $r.Codigo -eq 400 } "$($r.Codigo) $($r.Crudo)"

    $r = Invoke-Api POST /api/auth/register @{ username = $userB; password = $clave }
    Test-Caso 'register segundo usuario → 201' { $r.Codigo -eq 201 } "$($r.Codigo) $($r.Crudo)"

    # --- Login ----------------------------------------------------------------------------------
    $r = Invoke-Api POST /api/auth/login @{ username = $userA; password = $clave }
    Test-Caso 'login correcto → 200 {token}' { $r.Codigo -eq 200 -and (Get-Campos $r.Json) -eq 'token' } "$($r.Codigo)"
    $tokenA = $r.Json.token

    $r = Invoke-Api POST /api/auth/login @{ username = $userA; password = 'incorrecta-123' }
    Test-Caso 'login contraseña incorrecta → 401' { $r.Codigo -eq 401 } "$($r.Codigo) $($r.Crudo)"

    $r = Invoke-Api POST /api/auth/login @{ username = "humo_no_existe_$sufijo"; password = $clave }
    Test-Caso 'login usuario inexistente → 401' { $r.Codigo -eq 401 } "$($r.Codigo) $($r.Crudo)"

    $tokenB = (Invoke-Api POST /api/auth/login @{ username = $userB; password = $clave }).Json.token

    # --- Tareas ---------------------------------------------------------------------------------
    $r = Invoke-Api POST /api/tasks @{ title = 'Café ☕ con acentos: ñáéíóú'; description = 'Descripción con emoji 🚀' } $tokenA
    Test-Caso 'crear tarea → 201 con los 5 campos y completed=false' {
        $r.Codigo -eq 201 -and (Get-Campos $r.Json) -eq 'completed,createdAt,description,id,title' -and $r.Json.completed -eq $false
    } "$($r.Codigo) $($r.Crudo)"
    $tarea1 = $r.Json.id
    $creada1 = Get-CreatedAtCrudo $r.Crudo
    Test-Caso 'createdAt en ISO 8601 UTC con Z' { $creada1 -match '^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(\.\d+)?Z$' } "createdAt=$creada1"

    $r = Invoke-Api POST /api/tasks @{ title = 'Sin descripción' } $tokenA
    Test-Caso 'crear sin description → 201 description=null' { $r.Codigo -eq 201 -and $r.Crudo -match '"description":null' } "$($r.Codigo) $($r.Crudo)"

    $r = Invoke-Api POST /api/tasks @{ title = ('t' * 200) } $tokenA
    Test-Caso 'title de 200 caracteres cabe en la columna → 201' { $r.Codigo -eq 201 } "$($r.Codigo) $($r.Crudo)"

    $r = Invoke-Api POST /api/tasks @{ title = ('t' * 201) } $tokenA
    Test-Caso 'title de 201 → 400' { $r.Codigo -eq 400 } "$($r.Codigo) $($r.Crudo)"

    $r = Invoke-Api POST /api/tasks @{ title = '   ' } $tokenA
    Test-Caso 'title solo espacios → 400' { $r.Codigo -eq 400 } "$($r.Codigo) $($r.Crudo)"

    $r = Invoke-Api POST /api/tasks @{ title = 'Sin token' }
    Test-Caso 'crear sin token → 401' { $r.Codigo -eq 401 } "$($r.Codigo)"

    $r = Invoke-Api POST /api/tasks @{ title = 'De B' } $tokenB
    $tareaB = $r.Json.id

    # --- Listar ---------------------------------------------------------------------------------
    $r = Invoke-Api GET /api/tasks -Token $tokenA
    $propias = @($r.Json)
    Test-Caso 'listar A → 200 con sus 3 tareas, ninguna de B' {
        $r.Codigo -eq 200 -and $propias.Count -eq 3 -and -not ($propias.id -contains $tareaB)
    } "$($r.Codigo) count=$($propias.Count)"
    # Se comparan valores ya interpretados: el JSON puede escapar el emoji como 🚀 y sigue siendo el mismo texto.
    $conAcentos = $propias | Where-Object id -eq $tarea1
    Test-Caso 'texto UTF-8 (acentos y emoji) sobrevive el viaje a MySQL' {
        $conAcentos.title -ceq 'Café ☕ con acentos: ñáéíóú' -and $conAcentos.description -ceq 'Descripción con emoji 🚀'
    } $r.Crudo
    $creadaListada = if ($r.Crudo -match ('"id":' + $tarea1 + ',[^}]*"createdAt":"([^"]+)"')) { $Matches[1] }
    Test-Caso 'createdAt idéntico al crear y al listar' { $creadaListada -eq $creada1 } "crear=$creada1 listar=$creadaListada"

    $r = Invoke-Api GET /api/tasks -Token $tokenB
    Test-Caso 'listar B → solo su tarea' { $r.Codigo -eq 200 -and @($r.Json).Count -eq 1 -and @($r.Json)[0].id -eq $tareaB } "$($r.Crudo)"

    $r = Invoke-Api GET /api/tasks
    Test-Caso 'listar sin token → 401' { $r.Codigo -eq 401 } "$($r.Codigo)"

    $r = Invoke-Api GET /api/tasks -Token ($tokenA.Substring(0, $tokenA.Length - 3) + 'xyz')
    Test-Caso 'listar con token alterado → 401' { $r.Codigo -eq 401 } "$($r.Codigo)"

    # --- Completar ------------------------------------------------------------------------------
    $r = Invoke-Api PATCH "/api/tasks/$tarea1/complete" -Token $tokenB
    Test-Caso 'B completa tarea de A → 404 {error}' { $r.Codigo -eq 404 -and (Get-Campos $r.Json) -eq 'error' } "$($r.Codigo) $($r.Crudo)"

    $r = Invoke-Api GET /api/tasks -Token $tokenA
    Test-Caso 'la tarea de A sigue sin completar' { (@($r.Json) | Where-Object id -eq $tarea1).completed -eq $false } $r.Crudo

    $r = Invoke-Api PATCH "/api/tasks/$tarea1/complete" -Token $tokenA
    Test-Caso 'A completa su tarea → 200 completed=true' { $r.Codigo -eq 200 -and $r.Json.completed -eq $true -and $r.Json.id -eq $tarea1 } "$($r.Codigo) $($r.Crudo)"

    $r = Invoke-Api PATCH "/api/tasks/$tarea1/complete" -Token $tokenA
    Test-Caso 'completar de nuevo → 200' { $r.Codigo -eq 200 -and $r.Json.completed -eq $true } "$($r.Codigo) $($r.Crudo)"

    $r = Invoke-Api GET /api/tasks -Token $tokenA
    Test-Caso 'completada persiste en MySQL al listar' { (@($r.Json) | Where-Object id -eq $tarea1).completed -eq $true } $r.Crudo

    $r = Invoke-Api PATCH '/api/tasks/2147483647/complete' -Token $tokenA
    Test-Caso 'completar inexistente → 404' { $r.Codigo -eq 404 } "$($r.Codigo) $($r.Crudo)"

    $r = Invoke-Api PATCH "/api/tasks/$tarea1/complete"
    Test-Caso 'completar sin token → 401' { $r.Codigo -eq 401 } "$($r.Codigo)"
}
finally {
    if (-not $proceso.HasExited) { Stop-Process -Id $proceso.Id -Force }
    # dotnet run lanza la Api como proceso hijo; se detiene también para liberar el puerto.
    Get-CimInstance Win32_Process -Filter "Name = 'TareasV2.Api.exe'" -ErrorAction SilentlyContinue |
        ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
}

$resultados | Format-Table -AutoSize -Wrap
$fallas = @($resultados | Where-Object Resultado -eq 'FALLA').Count
Write-Host "Casos: $($resultados.Count)  OK: $($resultados.Count - $fallas)  FALLA: $fallas"
Write-Host "Usuarios creados en la base: $userA, $userB"
exit $(if ($fallas -eq 0) { 0 } else { 1 })
