-- Migración única para una base cantina_padel con el esquema anterior.
-- Antes de ejecutarla: hacer backup y detener la aplicación para evitar escrituras concurrentes.
-- Agrega la cancha directamente a cada instancia y reemplaza los horarios por franjas globales.

USE cantina_padel;

-- Agrega la segunda cancha usando el mismo producto de servicio que Cancha 1.
-- Es idempotente: si Cancha 2 ya existe, no inserta otra fila.
INSERT INTO canchas (nombre, id_producto, activa)
SELECT 'Cancha 2', cancha_existente.id_producto, 1
FROM canchas cancha_existente
WHERE cancha_existente.nombre = 'Cancha 1'
  AND NOT EXISTS (
      SELECT 1
      FROM canchas
      WHERE nombre = 'Cancha 2'
  )
ORDER BY cancha_existente.id_cancha
LIMIT 1;

CREATE TABLE horarios_cancha_global (
    id_horario INT NOT NULL AUTO_INCREMENT,
    dia_semana VARCHAR(15) NOT NULL,
    hora_inicio TIME NOT NULL,
    hora_fin TIME NOT NULL,
    activo TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (id_horario),
    UNIQUE KEY uq_horario_dia_franja (dia_semana, hora_inicio, hora_fin),
    INDEX idx_horario_dia_activo_inicio (dia_semana, activo, hora_inicio)
) ENGINE=InnoDB;

-- 19 franjas consecutivas por día: 08:00-09:00 hasta 02:00-03:00.
INSERT INTO horarios_cancha_global (dia_semana, hora_inicio, hora_fin, activo)
WITH RECURSIVE dias (orden, dia_semana) AS (
    SELECT 1, 'Lunes' UNION ALL
    SELECT 2, 'Martes' UNION ALL
    SELECT 3, 'Miercoles' UNION ALL
    SELECT 4, 'Jueves' UNION ALL
    SELECT 5, 'Viernes' UNION ALL
    SELECT 6, 'Sabado' UNION ALL
    SELECT 7, 'Domingo'
), horas (hora) AS (
    SELECT 8
    UNION ALL
    SELECT hora + 1 FROM horas WHERE hora < 26
)
SELECT d.dia_semana,
       SEC_TO_TIME(h.hora * 3600),
       SEC_TO_TIME((h.hora + 1) * 3600),
       1
FROM dias d
CROSS JOIN horas h
ORDER BY d.orden, h.hora;

-- Conserva la cancha asociada actualmente a cada reserva antes de quitarla de horarios_cancha.
ALTER TABLE instancias_turno
    ADD COLUMN id_cancha INT NULL AFTER id_turno;

UPDATE instancias_turno i
JOIN horarios_cancha h ON h.id_horario = i.id_horario
SET i.id_cancha = h.id_cancha;

-- Conserva, inactivas, las franjas antiguas que usan reservas existentes pero no coinciden con la agenda fija.
INSERT INTO horarios_cancha_global (dia_semana, hora_inicio, hora_fin, activo)
SELECT DISTINCT h.dia_semana, h.hora_inicio, h.hora_fin, 0
FROM instancias_turno i
JOIN horarios_cancha h ON h.id_horario = i.id_horario
LEFT JOIN horarios_cancha_global nueva
    ON nueva.dia_semana = h.dia_semana
   AND nueva.hora_inicio = h.hora_inicio
   AND nueva.hora_fin = h.hora_fin
WHERE nueva.id_horario IS NULL;

-- Se quita primero la FK antigua para permitir remapear las instancias al catálogo nuevo.
ALTER TABLE instancias_turno
    DROP FOREIGN KEY fk_instancia_horario;

UPDATE instancias_turno i
JOIN horarios_cancha anterior ON anterior.id_horario = i.id_horario
JOIN horarios_cancha_global nueva
    ON nueva.dia_semana = anterior.dia_semana
   AND nueva.hora_inicio = anterior.hora_inicio
   AND nueva.hora_fin = anterior.hora_fin
SET i.id_horario = nueva.id_horario;

ALTER TABLE instancias_turno
    MODIFY COLUMN id_cancha INT NOT NULL;

-- El catálogo nuevo es global: ya no contiene id_cancha ni una FK hacia canchas.
RENAME TABLE horarios_cancha TO horarios_cancha_anterior,
             horarios_cancha_global TO horarios_cancha;

DROP TABLE horarios_cancha_anterior;

ALTER TABLE instancias_turno
    ADD INDEX idx_instancia_cancha_fecha_estado (id_cancha, fecha, estado),
    ADD CONSTRAINT fk_instancia_cancha
        FOREIGN KEY (id_cancha) REFERENCES canchas(id_cancha)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    ADD CONSTRAINT fk_instancia_horario
        FOREIGN KEY (id_horario) REFERENCES horarios_cancha(id_horario);

-- Verificación: horarios_globales debe ser 133; instancias_sin_referencia debe ser 0.
SELECT COUNT(*) AS horarios_globales
FROM horarios_cancha
WHERE activo = 1;

SELECT COUNT(*) AS instancias_sin_referencia
FROM instancias_turno i
LEFT JOIN horarios_cancha h ON h.id_horario = i.id_horario
LEFT JOIN canchas c ON c.id_cancha = i.id_cancha
WHERE h.id_horario IS NULL OR c.id_cancha IS NULL;