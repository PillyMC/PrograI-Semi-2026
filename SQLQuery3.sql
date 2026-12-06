IF NOT EXISTS (SELECT 1 FROM estados_orden WHERE id_estado = 6)
BEGIN
    SET IDENTITY_INSERT estados_orden ON;
    INSERT INTO estados_orden (id_estado, nombre_estado, orden_flujo) 
    VALUES (6, 'Pedido Web (Por Confirmar)', 0);
    SET IDENTITY_INSERT estados_orden OFF;
END

SELECT * FROM estados_orden ORDER BY id_estado;