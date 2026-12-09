CREATE TABLE IF NOT EXISTS mesas (
    numero     INT          NOT NULL PRIMARY KEY,
    capacidad  INT          NOT NULL CHECK (capacidad BETWEEN 1 AND 20),
    ubicacion  VARCHAR(50)  NOT NULL
);

CREATE TABLE IF NOT EXISTS clientes (
    cedula    CHAR(11)      NOT NULL PRIMARY KEY,
    nombre    VARCHAR(100)  NOT NULL,
    telefono  CHAR(10)      NOT NULL
);

CREATE TABLE IF NOT EXISTS reservas (
    id        INT          NOT NULL AUTO_INCREMENT PRIMARY KEY,
    cedula    CHAR(11)     NOT NULL,
    mesa      INT          NOT NULL,
    fecha     DATETIME     NOT NULL,
    personas  INT          NOT NULL CHECK (personas > 0),
    estado    ENUM('Activa', 'Cancelada') NOT NULL DEFAULT 'Activa',
    CONSTRAINT fk_reserva_cliente FOREIGN KEY (cedula) REFERENCES clientes (cedula) ON DELETE CASCADE,
    CONSTRAINT fk_reserva_mesa    FOREIGN KEY (mesa)   REFERENCES mesas (numero)    ON DELETE CASCADE,
    INDEX ix_reserva_mesa_fecha (mesa, fecha),
    INDEX ix_reserva_estado_fecha (estado, fecha)
);

INSERT IGNORE INTO mesas (numero, capacidad, ubicacion) VALUES
    (1, 2, 'Terraza'),
    (2, 4, 'Salón'),
    (3, 4, 'Salón'),
    (4, 6, 'Salón'),
    (5, 8, 'Privado');

INSERT IGNORE INTO clientes (cedula, nombre, telefono) VALUES
    ('00112345678', 'Ana Pérez', '8095551234'),
    ('40298765432', 'Luis Gómez', '8295554321');

INSERT INTO reservas (cedula, mesa, fecha, personas)
SELECT '00112345678', 2, TIMESTAMP(CURDATE() + INTERVAL 1 DAY, '20:00:00'), 3
FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM reservas);
