IF DB_ID('BumburysRestaurantDB') IS NULL CREATE DATABASE [BumburysRestaurantDB];
GO
USE [BumburysRestaurantDB];
GO

CREATE TABLE [dbo].[categorias] (
    [id_categoria] SMALLINT IDENTITY(1,1) NOT NULL,
    [nombre_categoria] VARCHAR(50) NOT NULL,
    [descripcion] VARCHAR(150) NULL,
    [orden_visual] SMALLINT NOT NULL,
    [activa] BIT NOT NULL,
    PRIMARY KEY ([id_categoria])
);
GO

CREATE TABLE [dbo].[clientes] (
    [id_cliente] INT IDENTITY(1,1) NOT NULL,
    [nombre_cliente] VARCHAR(100) NOT NULL,
    [telefono] VARCHAR(20) NOT NULL,
    PRIMARY KEY ([id_cliente])
);
GO

CREATE TABLE [dbo].[direccion_cliente] (
    [id_direccion] INT IDENTITY(1,1) NOT NULL,
    [id_cliente] INT NOT NULL,
    [direccion] VARCHAR(255) NOT NULL,
    [referencia] VARCHAR(255) NULL,
    [activa] BIT NOT NULL,
    PRIMARY KEY ([id_direccion])
);
GO

CREATE TABLE [dbo].[estados_orden] (
    [id_estado] SMALLINT IDENTITY(1,1) NOT NULL,
    [nombre_estado] VARCHAR(50) NOT NULL,
    [orden_flujo] SMALLINT NOT NULL,
    [estado_final] BIT NOT NULL,
    PRIMARY KEY ([id_estado])
);
GO

CREATE TABLE [dbo].[mesas] (
    [id_mesa] INT IDENTITY(1,1) NOT NULL,
    [numero_mesa] VARCHAR(20) NOT NULL,
    [capacidad] INT NOT NULL,
    [estado_mesa] VARCHAR(20) NOT NULL,
    PRIMARY KEY ([id_mesa])
);
GO

CREATE TABLE [dbo].[metodos_pago] (
    [id_metodo_pago] SMALLINT IDENTITY(1,1) NOT NULL,
    [nombre_metodo] VARCHAR(50) NOT NULL,
    [requiere_referencia] BIT NOT NULL,
    PRIMARY KEY ([id_metodo_pago])
);
GO

CREATE TABLE [dbo].[productos] (
    [id_producto] INT IDENTITY(1,1) NOT NULL,
    [id_categoria] SMALLINT NOT NULL,
    [nombre_producto] VARCHAR(100) NOT NULL,
    [descripcion] VARCHAR(255) NULL,
    [imagen_producto] VARCHAR(255) NULL,
    [precio_actual] DECIMAL(10,2) NOT NULL,
    [disponible] BIT NOT NULL,
    [activo] BIT NOT NULL,
    PRIMARY KEY ([id_producto])
);
GO

CREATE TABLE [dbo].[roles] (
    [id_rol] SMALLINT IDENTITY(1,1) NOT NULL,
    [nombre_rol] VARCHAR(50) NOT NULL,
    [descripcion] VARCHAR(150) NULL,
    PRIMARY KEY ([id_rol])
);
GO

CREATE TABLE [dbo].[tipos_entrega] (
    [id_tipo_entrega] SMALLINT IDENTITY(1,1) NOT NULL,
    [nombre_tipo] VARCHAR(50) NOT NULL,
    PRIMARY KEY ([id_tipo_entrega])
);
GO

CREATE TABLE [dbo].[usuarios] (
    [id_usuario] INT IDENTITY(1,1) NOT NULL,
    [id_rol] SMALLINT NOT NULL,
    [nombre_completo] VARCHAR(100) NOT NULL,
    [nombre_usuario] VARCHAR(50) NOT NULL,
    [contrasena] VARCHAR(255) NOT NULL,
    [activo] BIT NOT NULL,
    [fecha_creacion] DATETIME NOT NULL,
    PRIMARY KEY ([id_usuario])
);
GO

CREATE TABLE [dbo].[ordenes] (
    [id_orden] BIGINT IDENTITY(1,1) NOT NULL,
    [id_estado] SMALLINT NOT NULL,
    [id_tipo_entrega] SMALLINT NOT NULL,
    [id_usuario] INT NOT NULL,
    [id_cliente] INT NULL,
    [id_direccion] INT NULL,
    [fecha_hora] DATETIME NOT NULL,
    [observacion_general] VARCHAR(255) NULL,
    [id_mesa] INT NULL,
    PRIMARY KEY ([id_orden])
);
GO

CREATE TABLE [dbo].[pagos_ventas] (
    [id_pago] BIGINT IDENTITY(1,1) NOT NULL,
    [id_orden] BIGINT NOT NULL,
    [id_metodo_pago] SMALLINT NOT NULL,
    [fecha_hora_pago] DATETIME NOT NULL,
    [monto_aplicado] DECIMAL(10,2) NOT NULL,
    [monto_recibido] DECIMAL(10,2) NOT NULL,
    [referencia_pago] VARCHAR(100) NULL,
    PRIMARY KEY ([id_pago])
);
GO

CREATE TABLE [dbo].[detalle_orden] (
    [id_detalle] BIGINT IDENTITY(1,1) NOT NULL,
    [id_orden] BIGINT NOT NULL,
    [id_producto] INT NOT NULL,
    [cantidad] SMALLINT NOT NULL,
    [precio_unitario] DECIMAL(10,2) NOT NULL,
    PRIMARY KEY ([id_detalle])
);
GO

CREATE TABLE [dbo].[indicaciones_detalle] (
    [id_indicacion] BIGINT IDENTITY(1,1) NOT NULL,
    [id_detalle] BIGINT NOT NULL,
    [indicacion] VARCHAR(150) NOT NULL,
    PRIMARY KEY ([id_indicacion])
);
GO

SET IDENTITY_INSERT [dbo].[categorias] ON;
INSERT INTO [dbo].[categorias] ([id_categoria], [nombre_categoria], [descripcion], [orden_visual], [activa]) VALUES (1, N'HAMBURGUESAS', N'Hamburguesas clásicas y especiales', 1, NULL);
INSERT INTO [dbo].[categorias] ([id_categoria], [nombre_categoria], [descripcion], [orden_visual], [activa]) VALUES (2, N'ESPECIALIDADES', N'Platillos especiales de la casa', 2, NULL);
INSERT INTO [dbo].[categorias] ([id_categoria], [nombre_categoria], [descripcion], [orden_visual], [activa]) VALUES (3, N'BEBIDAS', N'Refrescos, sodas y bebidas', 3, NULL);
INSERT INTO [dbo].[categorias] ([id_categoria], [nombre_categoria], [descripcion], [orden_visual], [activa]) VALUES (4, N'EXTRAS', N'Acompañamientos y complementos', 4, NULL);
SET IDENTITY_INSERT [dbo].[categorias] OFF;
GO

SET IDENTITY_INSERT [dbo].[clientes] ON;
INSERT INTO [dbo].[clientes] ([id_cliente], [nombre_cliente], [telefono]) VALUES (1, N'Fernanda Valeria Solano Hernández', N'6176-0952');
SET IDENTITY_INSERT [dbo].[clientes] OFF;
GO

SET IDENTITY_INSERT [dbo].[direccion_cliente] ON;
INSERT INTO [dbo].[direccion_cliente] ([id_direccion], [id_cliente], [direccion], [referencia], [activa]) VALUES (1, 1, N'Colonia El milagro #2 pasaje arce, usulutan, usulutan este.', N'es una tienda de esquina color cafe', NULL);
SET IDENTITY_INSERT [dbo].[direccion_cliente] OFF;
GO

SET IDENTITY_INSERT [dbo].[estados_orden] ON;
INSERT INTO [dbo].[estados_orden] ([id_estado], [nombre_estado], [orden_flujo], [estado_final]) VALUES (1, N'Pendiente', 1, 0);
INSERT INTO [dbo].[estados_orden] ([id_estado], [nombre_estado], [orden_flujo], [estado_final]) VALUES (2, N'En Preparación', 2, 0);
INSERT INTO [dbo].[estados_orden] ([id_estado], [nombre_estado], [orden_flujo], [estado_final]) VALUES (3, N'Listo', 3, 0);
INSERT INTO [dbo].[estados_orden] ([id_estado], [nombre_estado], [orden_flujo], [estado_final]) VALUES (4, N'Entregado', 4, NULL);
INSERT INTO [dbo].[estados_orden] ([id_estado], [nombre_estado], [orden_flujo], [estado_final]) VALUES (5, N'Cancelado', 5, NULL);
INSERT INTO [dbo].[estados_orden] ([id_estado], [nombre_estado], [orden_flujo], [estado_final]) VALUES (6, N'Pedido Web (Por Confirmar)', 0, 0);
SET IDENTITY_INSERT [dbo].[estados_orden] OFF;
GO

SET IDENTITY_INSERT [dbo].[mesas] ON;
INSERT INTO [dbo].[mesas] ([id_mesa], [numero_mesa], [capacidad], [estado_mesa]) VALUES (1, N'Mesa 1', 2, N'Disponible');
INSERT INTO [dbo].[mesas] ([id_mesa], [numero_mesa], [capacidad], [estado_mesa]) VALUES (2, N'Mesa 2', 4, N'Sucia');
INSERT INTO [dbo].[mesas] ([id_mesa], [numero_mesa], [capacidad], [estado_mesa]) VALUES (3, N'Mesa 3', 4, N'Disponible');
INSERT INTO [dbo].[mesas] ([id_mesa], [numero_mesa], [capacidad], [estado_mesa]) VALUES (4, N'Mesa 4', 4, N'Disponible');
INSERT INTO [dbo].[mesas] ([id_mesa], [numero_mesa], [capacidad], [estado_mesa]) VALUES (5, N'Mesa 5', 6, N'Ocupada');
INSERT INTO [dbo].[mesas] ([id_mesa], [numero_mesa], [capacidad], [estado_mesa]) VALUES (6, N'Mesa 6', 6, N'Disponible');
INSERT INTO [dbo].[mesas] ([id_mesa], [numero_mesa], [capacidad], [estado_mesa]) VALUES (7, N'Mesa 7', 2, N'Disponible');
INSERT INTO [dbo].[mesas] ([id_mesa], [numero_mesa], [capacidad], [estado_mesa]) VALUES (8, N'Mesa 8', 8, N'Disponible');
SET IDENTITY_INSERT [dbo].[mesas] OFF;
GO

SET IDENTITY_INSERT [dbo].[metodos_pago] ON;
INSERT INTO [dbo].[metodos_pago] ([id_metodo_pago], [nombre_metodo], [requiere_referencia]) VALUES (1, N'Efectivo', 0);
INSERT INTO [dbo].[metodos_pago] ([id_metodo_pago], [nombre_metodo], [requiere_referencia]) VALUES (2, N'Tarjeta', NULL);
INSERT INTO [dbo].[metodos_pago] ([id_metodo_pago], [nombre_metodo], [requiere_referencia]) VALUES (3, N'Transferencia', NULL);
SET IDENTITY_INSERT [dbo].[metodos_pago] OFF;
GO

SET IDENTITY_INSERT [dbo].[productos] ON;
INSERT INTO [dbo].[productos] ([id_producto], [id_categoria], [nombre_producto], [descripcion], [imagen_producto], [precio_actual], [disponible], [activo]) VALUES (1, 1, N'Bumburys Clásica', N'Hamburguesa tradicional con queso', NULL, 4.50, NULL, NULL);
INSERT INTO [dbo].[productos] ([id_producto], [id_categoria], [nombre_producto], [descripcion], [imagen_producto], [precio_actual], [disponible], [activo]) VALUES (2, 1, N'Bumburys Doble', N'Doble carne y doble queso', NULL, 8.00, NULL, NULL);
INSERT INTO [dbo].[productos] ([id_producto], [id_categoria], [nombre_producto], [descripcion], [imagen_producto], [precio_actual], [disponible], [activo]) VALUES (3, 3, N'Soda', N'Bebida fría 500ml', NULL, 1.00, NULL, NULL);
INSERT INTO [dbo].[productos] ([id_producto], [id_categoria], [nombre_producto], [descripcion], [imagen_producto], [precio_actual], [disponible], [activo]) VALUES (4, 4, N'Papas Fritas', N'Porción de papas crujientes', NULL, 2.00, NULL, NULL);
INSERT INTO [dbo].[productos] ([id_producto], [id_categoria], [nombre_producto], [descripcion], [imagen_producto], [precio_actual], [disponible], [activo]) VALUES (5, 4, N'Salsa', N'Porción extra de salsa', NULL, 1.00, 0, NULL);
SET IDENTITY_INSERT [dbo].[productos] OFF;
GO

SET IDENTITY_INSERT [dbo].[roles] ON;
INSERT INTO [dbo].[roles] ([id_rol], [nombre_rol], [descripcion]) VALUES (1, N'Administrador', N'Control total del sistema');
INSERT INTO [dbo].[roles] ([id_rol], [nombre_rol], [descripcion]) VALUES (2, N'Cajero', N'Cobro e impresión de tickets');
INSERT INTO [dbo].[roles] ([id_rol], [nombre_rol], [descripcion]) VALUES (3, N'Mesero', N'Toma de pedidos, cobro y seguimiento de estado');
INSERT INTO [dbo].[roles] ([id_rol], [nombre_rol], [descripcion]) VALUES (4, N'Cocina', N'Visualización y preparación de pedidos');
INSERT INTO [dbo].[roles] ([id_rol], [nombre_rol], [descripcion]) VALUES (5, N'Recepcion', N'Supervisión de pedidos en curso, reclamos, menú y cobros');
SET IDENTITY_INSERT [dbo].[roles] OFF;
GO

SET IDENTITY_INSERT [dbo].[tipos_entrega] ON;
INSERT INTO [dbo].[tipos_entrega] ([id_tipo_entrega], [nombre_tipo]) VALUES (1, N'Comer Aquí');
INSERT INTO [dbo].[tipos_entrega] ([id_tipo_entrega], [nombre_tipo]) VALUES (3, N'Domicilio');
INSERT INTO [dbo].[tipos_entrega] ([id_tipo_entrega], [nombre_tipo]) VALUES (2, N'Para Llevar');
SET IDENTITY_INSERT [dbo].[tipos_entrega] OFF;
GO

SET IDENTITY_INSERT [dbo].[usuarios] ON;
INSERT INTO [dbo].[usuarios] ([id_usuario], [id_rol], [nombre_completo], [nombre_usuario], [contrasena], [activo], [fecha_creacion]) VALUES (1, 1, N'Admin Bumburys', N'admin', N'admin123', NULL, '2026-10-05T07:43:24.627');
INSERT INTO [dbo].[usuarios] ([id_usuario], [id_rol], [nombre_completo], [nombre_usuario], [contrasena], [activo], [fecha_creacion]) VALUES (3, 2, N'Carlos Cajero', N'caja', N'caja123', NULL, '2026-11-17T08:58:10.953');
INSERT INTO [dbo].[usuarios] ([id_usuario], [id_rol], [nombre_completo], [nombre_usuario], [contrasena], [activo], [fecha_creacion]) VALUES (4, 3, N'Luis Mesero 1', N'mesero', N'mesero123', NULL, '2026-11-17T08:58:10.957');
INSERT INTO [dbo].[usuarios] ([id_usuario], [id_rol], [nombre_completo], [nombre_usuario], [contrasena], [activo], [fecha_creacion]) VALUES (5, 4, N'Chef Cocina', N'cocina', N'cocina123', NULL, '2026-11-17T08:58:10.957');
INSERT INTO [dbo].[usuarios] ([id_usuario], [id_rol], [nombre_completo], [nombre_usuario], [contrasena], [activo], [fecha_creacion]) VALUES (6, 2, N'Valeria cajera', N'caja2', N'caja123', NULL, '2026-11-17T09:02:02.857');
INSERT INTO [dbo].[usuarios] ([id_usuario], [id_rol], [nombre_completo], [nombre_usuario], [contrasena], [activo], [fecha_creacion]) VALUES (7, 3, N'Ana Mesera 2', N'mesero2', N'mesero2123', NULL, '2026-11-17T09:33:35.407');
INSERT INTO [dbo].[usuarios] ([id_usuario], [id_rol], [nombre_completo], [nombre_usuario], [contrasena], [activo], [fecha_creacion]) VALUES (8, 5, N'María Recepción', N'recepcion', N'recepcion123', NULL, '2026-11-17T09:33:35.410');
SET IDENTITY_INSERT [dbo].[usuarios] OFF;
GO

SET IDENTITY_INSERT [dbo].[ordenes] ON;
INSERT INTO [dbo].[ordenes] ([id_orden], [id_estado], [id_tipo_entrega], [id_usuario], [id_cliente], [id_direccion], [fecha_hora], [observacion_general], [id_mesa]) VALUES (1, 4, 1, 1, NULL, NULL, '2026-10-05T17:11:09.710', NULL, NULL);
INSERT INTO [dbo].[ordenes] ([id_orden], [id_estado], [id_tipo_entrega], [id_usuario], [id_cliente], [id_direccion], [fecha_hora], [observacion_general], [id_mesa]) VALUES (2, 4, 1, 1, NULL, NULL, '2026-10-07T08:57:17.263', NULL, NULL);
INSERT INTO [dbo].[ordenes] ([id_orden], [id_estado], [id_tipo_entrega], [id_usuario], [id_cliente], [id_direccion], [fecha_hora], [observacion_general], [id_mesa]) VALUES (3, 4, 1, 1, NULL, NULL, '2026-10-07T09:16:06.443', NULL, NULL);
INSERT INTO [dbo].[ordenes] ([id_orden], [id_estado], [id_tipo_entrega], [id_usuario], [id_cliente], [id_direccion], [fecha_hora], [observacion_general], [id_mesa]) VALUES (4, 4, 1, 1, NULL, NULL, '2026-10-23T13:58:05.853', NULL, NULL);
INSERT INTO [dbo].[ordenes] ([id_orden], [id_estado], [id_tipo_entrega], [id_usuario], [id_cliente], [id_direccion], [fecha_hora], [observacion_general], [id_mesa]) VALUES (5, 3, 1, 1, NULL, NULL, '2026-10-23T19:55:31.577', NULL, NULL);
INSERT INTO [dbo].[ordenes] ([id_orden], [id_estado], [id_tipo_entrega], [id_usuario], [id_cliente], [id_direccion], [fecha_hora], [observacion_general], [id_mesa]) VALUES (6, 3, 2, 1, NULL, NULL, '2026-10-23T20:01:28.710', NULL, NULL);
INSERT INTO [dbo].[ordenes] ([id_orden], [id_estado], [id_tipo_entrega], [id_usuario], [id_cliente], [id_direccion], [fecha_hora], [observacion_general], [id_mesa]) VALUES (7, 3, 1, 4, NULL, NULL, '2026-11-17T10:01:43.793', NULL, NULL);
INSERT INTO [dbo].[ordenes] ([id_orden], [id_estado], [id_tipo_entrega], [id_usuario], [id_cliente], [id_direccion], [fecha_hora], [observacion_general], [id_mesa]) VALUES (8, 3, 1, 4, NULL, NULL, '2026-11-17T11:58:30.870', N'[SERVIDA EN MESA]', NULL);
INSERT INTO [dbo].[ordenes] ([id_orden], [id_estado], [id_tipo_entrega], [id_usuario], [id_cliente], [id_direccion], [fecha_hora], [observacion_general], [id_mesa]) VALUES (9, 2, 1, 4, NULL, NULL, '2026-11-17T12:07:15.167', NULL, 5);
INSERT INTO [dbo].[ordenes] ([id_orden], [id_estado], [id_tipo_entrega], [id_usuario], [id_cliente], [id_direccion], [fecha_hora], [observacion_general], [id_mesa]) VALUES (10, 1, 2, 1, NULL, NULL, '2026-11-18T09:01:17.817', NULL, 2);
SET IDENTITY_INSERT [dbo].[ordenes] OFF;
GO

SET IDENTITY_INSERT [dbo].[pagos_ventas] ON;
INSERT INTO [dbo].[pagos_ventas] ([id_pago], [id_orden], [id_metodo_pago], [fecha_hora_pago], [monto_aplicado], [monto_recibido], [referencia_pago]) VALUES (1, 1, 1, '2026-10-23T14:19:54.290', 4.50, 5.00, NULL);
INSERT INTO [dbo].[pagos_ventas] ([id_pago], [id_orden], [id_metodo_pago], [fecha_hora_pago], [monto_aplicado], [monto_recibido], [referencia_pago]) VALUES (2, 2, 1, '2026-10-23T19:56:40.490', 11.00, 15.00, NULL);
INSERT INTO [dbo].[pagos_ventas] ([id_pago], [id_orden], [id_metodo_pago], [fecha_hora_pago], [monto_aplicado], [monto_recibido], [referencia_pago]) VALUES (3, 3, 2, '2026-10-23T20:02:38.880', 28.50, 29.00, NULL);
INSERT INTO [dbo].[pagos_ventas] ([id_pago], [id_orden], [id_metodo_pago], [fecha_hora_pago], [monto_aplicado], [monto_recibido], [referencia_pago]) VALUES (4, 4, 1, '2026-12-02T08:34:50.123', 12.50, 20.00, NULL);
SET IDENTITY_INSERT [dbo].[pagos_ventas] OFF;
GO

SET IDENTITY_INSERT [dbo].[detalle_orden] ON;
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (1, 1, 1, 1, 4.50);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (2, 2, 4, 1, 2.00);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (3, 2, 1, 2, 4.50);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (4, 3, 2, 3, 8.00);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (5, 3, 1, 1, 4.50);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (6, 4, 2, 1, 8.00);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (7, 4, 3, 1, 4.50);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (8, 5, 1, 1, 4.50);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (9, 5, 3, 1, 4.50);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (10, 6, 2, 2, 8.00);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (11, 6, 3, 2, 4.50);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (12, 6, 4, 1, 2.00);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (13, 7, 1, 1, 4.50);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (14, 7, 3, 1, 4.50);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (15, 8, 2, 1, 8.00);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (16, 8, 4, 1, 2.00);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (17, 9, 2, 1, 8.00);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (18, 10, 1, 1, 4.50);
INSERT INTO [dbo].[detalle_orden] ([id_detalle], [id_orden], [id_producto], [cantidad], [precio_unitario]) VALUES (19, 10, 3, 1, 4.50);
SET IDENTITY_INSERT [dbo].[detalle_orden] OFF;
GO

ALTER TABLE [dbo].[productos] ADD CONSTRAINT [FK_productos_categorias] FOREIGN KEY ([id_categoria]) REFERENCES [dbo].[categorias] ([id_categoria]);
GO
ALTER TABLE [dbo].[direccion_cliente] ADD CONSTRAINT [FK_direccion_cliente] FOREIGN KEY ([id_cliente]) REFERENCES [dbo].[clientes] ([id_cliente]);
GO
ALTER TABLE [dbo].[ordenes] ADD CONSTRAINT [FK_ordenes_clientes] FOREIGN KEY ([id_cliente]) REFERENCES [dbo].[clientes] ([id_cliente]);
GO
ALTER TABLE [dbo].[indicaciones_detalle] ADD CONSTRAINT [FK_indicaciones_detalle] FOREIGN KEY ([id_detalle]) REFERENCES [dbo].[detalle_orden] ([id_detalle]);
GO
ALTER TABLE [dbo].[ordenes] ADD CONSTRAINT [FK_ordenes_direcciones] FOREIGN KEY ([id_direccion]) REFERENCES [dbo].[direccion_cliente] ([id_direccion]);
GO
ALTER TABLE [dbo].[ordenes] ADD CONSTRAINT [FK_ordenes_estados] FOREIGN KEY ([id_estado]) REFERENCES [dbo].[estados_orden] ([id_estado]);
GO
ALTER TABLE [dbo].[ordenes] ADD CONSTRAINT [FK_ordenes_mesas] FOREIGN KEY ([id_mesa]) REFERENCES [dbo].[mesas] ([id_mesa]);
GO
ALTER TABLE [dbo].[pagos_ventas] ADD CONSTRAINT [FK_pagos_metodos] FOREIGN KEY ([id_metodo_pago]) REFERENCES [dbo].[metodos_pago] ([id_metodo_pago]);
GO
ALTER TABLE [dbo].[detalle_orden] ADD CONSTRAINT [FK_detalle_ordenes] FOREIGN KEY ([id_orden]) REFERENCES [dbo].[ordenes] ([id_orden]);
GO
ALTER TABLE [dbo].[pagos_ventas] ADD CONSTRAINT [FK_pagos_ordenes] FOREIGN KEY ([id_orden]) REFERENCES [dbo].[ordenes] ([id_orden]);
GO
ALTER TABLE [dbo].[detalle_orden] ADD CONSTRAINT [FK_detalle_productos] FOREIGN KEY ([id_producto]) REFERENCES [dbo].[productos] ([id_producto]);
GO
ALTER TABLE [dbo].[usuarios] ADD CONSTRAINT [FK_usuarios_roles] FOREIGN KEY ([id_rol]) REFERENCES [dbo].[roles] ([id_rol]);
GO
ALTER TABLE [dbo].[ordenes] ADD CONSTRAINT [FK_ordenes_tipos_entrega] FOREIGN KEY ([id_tipo_entrega]) REFERENCES [dbo].[tipos_entrega] ([id_tipo_entrega]);
GO
ALTER TABLE [dbo].[ordenes] ADD CONSTRAINT [FK_ordenes_usuarios] FOREIGN KEY ([id_usuario]) REFERENCES [dbo].[usuarios] ([id_usuario]);
GO
