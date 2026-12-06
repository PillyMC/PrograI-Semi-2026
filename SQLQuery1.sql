-- 1. Asegurar que admin tenga clave 'admin123', rol Administrador (1) y esté activo (1)
UPDATE usuarios 
SET contrasena = 'admin123', id_rol = 1, activo = 1 
WHERE nombre_usuario = 'admin';

-- 2. Insertar los otros 3 usuarios solo si aún no existen
IF NOT EXISTS (SELECT 1 FROM usuarios WHERE nombre_usuario = 'caja')
    INSERT INTO usuarios (id_rol, nombre_completo, nombre_usuario, contrasena, activo)
    VALUES (2, 'Carlos Cajero', 'caja', 'caja123', 1);

IF NOT EXISTS (SELECT 1 FROM usuarios WHERE nombre_usuario = 'mesero')
    INSERT INTO usuarios (id_rol, nombre_completo, nombre_usuario, contrasena, activo)
    VALUES (3, 'María Recepción', 'mesero', 'mesero123', 1);

IF NOT EXISTS (SELECT 1 FROM usuarios WHERE nombre_usuario = 'cocina')
    INSERT INTO usuarios (id_rol, nombre_completo, nombre_usuario, contrasena, activo)
    VALUES (4, 'Chef Cocina', 'cocina', 'cocina123', 1);

-- 3. Mostrar la lista final de usuarios
SELECT u.id_usuario, u.nombre_usuario, u.contrasena, u.activo, r.nombre_rol 
FROM usuarios u 
INNER JOIN roles r ON u.id_rol = r.id_rol;