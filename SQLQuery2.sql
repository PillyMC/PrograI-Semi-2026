-- 1. Renombrar el rol 3 a 'Mesero' y crear el rol 5 'Recepcion'
UPDATE roles SET nombre_rol = 'Mesero', descripcion = 'Toma de pedidos, cobro y seguimiento de estado' WHERE id_rol = 3;

IF NOT EXISTS (SELECT 1 FROM roles WHERE nombre_rol = 'Recepcion')
    INSERT INTO roles (nombre_rol, descripcion) VALUES ('Recepcion', 'Supervisión de pedidos en curso, reclamos, menú y cobros');

-- 2. Actualizar usuario 'mesero' y crear 'recepcion' (y un segundo mesero para probar auditoría)
UPDATE usuarios SET nombre_completo = 'Luis Mesero 1', id_rol = 3 WHERE nombre_usuario = 'mesero';

IF NOT EXISTS (SELECT 1 FROM usuarios WHERE nombre_usuario = 'mesero2')
    INSERT INTO usuarios (id_rol, nombre_completo, nombre_usuario, contrasena, activo)
    VALUES (3, 'Ana Mesera 2', 'mesero2', 'mesero123', 1);

DECLARE @idRolRecepcion SMALLINT = (SELECT id_rol FROM roles WHERE nombre_rol = 'Recepcion');

IF NOT EXISTS (SELECT 1 FROM usuarios WHERE nombre_usuario = 'recepcion')
    INSERT INTO usuarios (id_rol, nombre_completo, nombre_usuario, contrasena, activo)
    VALUES (@idRolRecepcion, 'María Recepción', 'recepcion', 'recepcion123', 1);

SELECT u.id_usuario, u.nombre_completo, u.nombre_usuario, u.contrasena, r.nombre_rol 
FROM usuarios u INNER JOIN roles r ON u.id_rol = r.id_rol;