-- Ejecutar después del dump y de la migración de agenda global de canchas.
-- Quita de la agenda los turnos de Consumidor Final y crea el turno anual
-- semanal de Martina Benítez, los domingos de 10:00 a 11:00.
USE cantina_padel;

DROP PROCEDURE IF EXISTS preparar_turno_anual_benitez_martina;
DELIMITER $$
CREATE PROCEDURE preparar_turno_anual_benitez_martina()
BEGIN
    DECLARE v_cliente INT DEFAULT NULL;
    DECLARE v_empleado INT DEFAULT NULL;
    DECLARE v_cancha INT DEFAULT NULL;
    DECLARE v_horario INT DEFAULT NULL;
    DECLARE v_turno INT DEFAULT NULL;
    DECLARE v_existente INT DEFAULT 0;
    DECLARE v_ocupado INT DEFAULT 0;
    DECLARE v_cantidad_instancias INT DEFAULT 0;
    DECLARE v_fecha DATE DEFAULT '2026-12-20';
    DECLARE v_fecha_fin DATE DEFAULT '2027-12-20';

    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    START TRANSACTION;

    SELECT c.id_cliente INTO v_cliente
    FROM clientes c
    JOIN personas p ON p.id_persona = c.id_persona
    WHERE c.email = 'cliente029@cantinapadel.test'
      AND p.dni = '45000029'
      AND p.nombre = 'Martina'
      AND p.apellido = 'Benítez'
    LIMIT 1;

    SELECT id_empleado INTO v_empleado
    FROM empleados
    WHERE nombre_usuario = 'admin'
    LIMIT 1;

    SELECT id_cancha INTO v_cancha
    FROM canchas
    WHERE nombre = 'Cancha 1'
    ORDER BY id_cancha
    LIMIT 1;

    SELECT id_horario INTO v_horario
    FROM horarios_cancha
    WHERE dia_semana = 'Domingo'
      AND hora_inicio = '10:00:00'
      AND hora_fin = '11:00:00'
      AND activo = 1
    LIMIT 1;

    IF v_cliente IS NULL OR v_empleado IS NULL OR v_cancha IS NULL OR v_horario IS NULL THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Faltan Martina Benítez, el empleado admin, Cancha 1 o la franja global del domingo 10:00-11:00.';
    END IF;

    -- Inactiva los turnos de Consumidor Final. Los que tienen movimientos o
    -- detalles de venta se conservan cancelados para no romper el historial.
    UPDATE instancias_turno i
    JOIN turnos_reservados tr ON tr.id_turno = i.id_turno
    JOIN clientes c ON c.id_cliente = tr.id_cliente
    JOIN personas p ON p.id_persona = c.id_persona
    SET i.estado = 'Cancelada',
        i.fecha_hora_cancelacion = COALESCE(i.fecha_hora_cancelacion, NOW())
    WHERE p.dni = '00000000'
       OR c.email = 'cf@cantinapadel.com';

    UPDATE turnos_reservados tr
    JOIN clientes c ON c.id_cliente = tr.id_cliente
    JOIN personas p ON p.id_persona = c.id_persona
    SET tr.estado = 'Cancelado'
    WHERE p.dni = '00000000'
       OR c.email = 'cf@cantinapadel.com';

    -- Borra físicamente solo los turnos de Consumidor Final sin referencias
    -- contables; los referenciados permanecen cancelados como historial.
    DELETE tr
    FROM turnos_reservados tr
    JOIN clientes c ON c.id_cliente = tr.id_cliente
    JOIN personas p ON p.id_persona = c.id_persona
    WHERE (p.dni = '00000000' OR c.email = 'cf@cantinapadel.com')
      AND NOT EXISTS (
          SELECT 1
          FROM detalles_venta dv
          WHERE dv.id_turno = tr.id_turno
      )
      AND NOT EXISTS (
          SELECT 1
          FROM instancias_turno i
          JOIN movimientos_cuenta_corriente m ON m.id_instancia_turno = i.id_instancia
          WHERE i.id_turno = tr.id_turno
      );

    SELECT COUNT(*) INTO v_existente
    FROM turnos_reservados
    WHERE id_cliente = v_cliente
      AND modalidad = 'Fijo'
      AND fecha_inicio = '2026-12-20'
      AND fecha_fin = v_fecha_fin
      AND estado = 'Activo';

    IF v_existente = 0 THEN
        -- Verifica que las 53 fechas semanales estén libres antes de insertar.
        SET v_fecha = '2026-12-20';
        WHILE v_fecha <= v_fecha_fin DO
            SELECT COUNT(*) INTO v_ocupado
            FROM instancias_turno
            WHERE id_cancha = v_cancha
              AND id_horario = v_horario
              AND fecha = v_fecha
              AND estado = 'Activa';

            IF v_ocupado > 0 THEN
                SIGNAL SQLSTATE '45000'
                    SET MESSAGE_TEXT = 'La franja del domingo 10:00-11:00 de Cancha 1 ya está ocupada en una fecha del turno anual.';
            END IF;

            SET v_fecha = DATE_ADD(v_fecha, INTERVAL 7 DAY);
        END WHILE;

        INSERT INTO turnos_reservados
            (id_cliente, id_empleado, modalidad, fecha_inicio, fecha_fin, estado)
        VALUES
            (v_cliente, v_empleado, 'Fijo', '2026-12-20', v_fecha_fin, 'Activo');

        SET v_turno = LAST_INSERT_ID();
        SET v_fecha = '2026-12-20';

        WHILE v_fecha <= v_fecha_fin DO
            INSERT INTO instancias_turno
                (id_turno, id_cancha, id_horario, fecha, estado, estado_pago, forma_pago)
            VALUES
                (v_turno, v_cancha, v_horario, v_fecha, 'Activa', 'Pendiente', NULL);

            SET v_cantidad_instancias = v_cantidad_instancias + 1;
            SET v_fecha = DATE_ADD(v_fecha, INTERVAL 7 DAY);
        END WHILE;

        IF v_cantidad_instancias <> 53 THEN
            SIGNAL SQLSTATE '45000'
                SET MESSAGE_TEXT = 'No se generaron las 53 instancias semanales esperadas para el turno anual.';
        END IF;
    END IF;

    COMMIT;
END$$
DELIMITER ;

CALL preparar_turno_anual_benitez_martina();
DROP PROCEDURE IF EXISTS preparar_turno_anual_benitez_martina;