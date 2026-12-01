-- Esquema de TareasV2. Es idempotente: la Api lo ejecuta en cada arranque.
-- Collation utf8mb4_0900_ai_ci: no distingue mayúsculas (punto 2 acordado) ni acentos.

CREATE TABLE IF NOT EXISTS usuarios (
    id            INT          NOT NULL AUTO_INCREMENT,
    username      VARCHAR(30)  NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    PRIMARY KEY (id),
    UNIQUE KEY uq_usuarios_username (username)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci;

CREATE TABLE IF NOT EXISTS tareas (
    id          INT          NOT NULL AUTO_INCREMENT,
    usuario_id  INT          NOT NULL,
    title       VARCHAR(200) NOT NULL,
    description TEXT         NULL,
    completed   TINYINT(1)   NOT NULL DEFAULT 0,
    created_at  DATETIME(3)  NOT NULL COMMENT 'UTC',
    PRIMARY KEY (id),
    KEY ix_tareas_usuario (usuario_id),
    CONSTRAINT fk_tareas_usuarios FOREIGN KEY (usuario_id) REFERENCES usuarios (id)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci;
