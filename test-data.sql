-- Script SQL para insertar datos de prueba en la tienda online
-- Ejecutar después de aplicar todas las migraciones

USE tienda_linea;
GO

-- ===========================================
-- INSERTAR ROLES
-- ===========================================
INSERT INTO Roles (Nombre) VALUES
('Admin'),
('Usuario'),
('Moderador');

-- ===========================================
-- INSERTAR USUARIOS
-- ===========================================
INSERT INTO Usuarios (Nombre, Telefono, Correo, Password, Direccion, CreatedAt, RoleId) VALUES
('Admin Principal', '+1-809-000-0000', 'admin@tienda.com', '$2a$11$encryptedpassword1', 'Oficina Central', '2024-01-01', 1),
('Juan Pérez', '+1-809-123-4567', 'juan.perez@email.com', '$2a$11$encryptedpassword2', 'Calle Principal 123, Apt 4B', '2024-01-15', 2),
('María García', '+1-809-234-5678', 'maria.garcia@email.com', '$2a$11$encryptedpassword3', 'Avenida Independencia 456', '2024-01-20', 2),
('Carlos Rodríguez', '+1-809-345-6789', 'carlos.rodriguez@email.com', '$2a$11$encryptedpassword4', 'Calle Duarte 789', '2024-02-01', 2),
('Ana López', '+1-809-456-7890', 'ana.lopez@email.com', '$2a$11$encryptedpassword5', 'Sector Los Cacicazgos, Calle 8 #12', '2024-02-10', 2),
('Pedro Martínez', '+1-809-567-8901', 'pedro.martinez@email.com', '$2a$11$encryptedpassword6', 'Avenida 27 de Febrero 1010', '2024-02-15', 2),
('Laura Sánchez', '+1-809-678-9012', 'laura.sanchez@email.com', '$2a$11$encryptedpassword7', 'Calle El Conde 234', '2024-03-01', 2),
('Miguel Torres', '+1-809-789-0123', 'miguel.torres@email.com', '$2a$11$encryptedpassword8', 'Avenida Abraham Lincoln 567', '2024-03-05', 2),
('Isabel Ramírez', '+1-809-890-1234', 'isabel.ramirez@email.com', '$2a$11$encryptedpassword9', 'Calle Sánchez Ramírez 890', '2024-03-10', 2),
('David González', '+1-809-901-2345', 'david.gonzalez@email.com', '$2a$11$encryptedpassword10', 'Avenida Winston Churchill 111', '2024-03-15', 2);

-- ===========================================
-- INSERTAR CATEGORÍAS
-- ===========================================
INSERT INTO Categorias (Nombre) VALUES
('Ropa Mujer'),
('Ropa Hombre'),
('Accesorios'),
('Calzado'),
('Deportes');

-- ===========================================
-- INSERTAR GÉNEROS
-- ===========================================
INSERT INTO Generos (Nombre) VALUES
('Mujer'),
('Hombre'),
('Unisex'),
('Niños'),
('Niñas');

-- ===========================================
-- INSERTAR PRODUCTOS
-- ===========================================
INSERT INTO Productos (Codigo, Nombre, Slug, Descripcion, Precio, Stock, CategoriaId, GeneroId, Tags) VALUES
('CAM001', 'Camiseta Básica Blanca', 'camiseta-basica-blanca', 'Camiseta de algodón 100% básica en color blanco. Perfecta para uso diario.', 15.99, 100, 1, 1, 'camiseta,basica,algodon,blanca'),
('CAM002', 'Camiseta Estampada Rock', 'camiseta-estampada-rock', 'Camiseta negra con estampado de banda de rock. Diseño exclusivo.', 24.99, 75, 2, 2, 'camiseta,estampada,rock,negra'),
('JEAN001', 'Jeans Clásicos Azul', 'jeans-clasicos-azul', 'Jeans de mezclilla azul clásico. Corte recto y comodidad garantizada.', 49.99, 50, 1, 1, 'jeans,mezclilla,azul,clasico'),
('JEAN002', 'Jeans Slim Fit Negro', 'jeans-slim-fit-negro', 'Jeans ajustados en color negro. Perfectos para ocasiones especiales.', 59.99, 40, 2, 2, 'jeans,slim,negro,ajustado'),
('VEST001', 'Vestido Elegante Rojo', 'vestido-elegante-rojo', 'Vestido largo elegante en color rojo. Ideal para eventos formales.', 79.99, 25, 1, 1, 'vestido,elegante,rojo,largo'),
('CHAQ001', 'Chaqueta Cuero Negra', 'chaqueta-cuero-negra', 'Chaqueta de cuero genuino negra. Diseño clásico y duradero.', 129.99, 20, 2, 2, 'chaqueta,cuero,negra,clasica'),
('ZAP001', 'Zapatillas Deportivas Blancas', 'zapatillas-deportivas-blancas', 'Zapatillas deportivas blancas con tecnología de amortiguación.', 89.99, 60, 4, 3, 'zapatillas,deportivas,blancas,running'),
('BOL001', 'Bolso de Mano Negro', 'bolso-mano-negro', 'Bolso de mano elegante en color negro. Espacioso y versátil.', 39.99, 35, 3, 1, 'bolso,mano,negro,elegante'),
('GOR001', 'Gorra Baseball Azul', 'gorra-baseball-azul', 'Gorra de béisbol ajustable en color azul marino.', 19.99, 80, 3, 3, 'gorra,baseball,azul,ajustable'),
('SUD001', 'Sudadera con Capucha Gris', 'sudadera-capucha-gris', 'Sudadera cómoda con capucha en color gris. Perfecta para el frío.', 34.99, 45, 5, 3, 'sudadera,capucha,gris,comoda'),
('CAM003', 'Camiseta Polo Azul', 'camiseta-polo-azul', 'Camiseta polo de algodón en color azul. Estilo casual elegante.', 29.99, 55, 2, 2, 'camiseta,polo,azul,algodon'),
('FAL001', 'Falda Plisada Negra', 'falda-plisada-negra', 'Falda plisada negra de longitud media. Versátil y elegante.', 44.99, 30, 1, 1, 'falda,plisada,negra,media'),
('PAN001', 'Pantalón Chino Beige', 'pantalon-chino-beige', 'Pantalón chino en color beige. Cómodo y versátil.', 39.99, 40, 2, 2, 'pantalon,chino,beige,comodo'),
('BLU001', 'Blusa de Seda Rosa', 'blusa-seda-rosa', 'Blusa elegante de seda en color rosa. Perfecta para ocasiones especiales.', 54.99, 25, 1, 1, 'blusa,seda,rosa,elegante'),
('TEN001', 'Tenis Casual Blanco', 'tenis-casual-blanco', 'Tenis casuales blancos con diseño moderno.', 69.99, 50, 4, 3, 'tenis,casual,blanco,moderno');

-- ===========================================
-- INSERTAR TALLAS PARA PRODUCTOS
-- ===========================================
-- Tallas para Camiseta Básica Blanca (ID: 1)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(1, 'XS', 10), (1, 'S', 20), (1, 'M', 30), (1, 'L', 25), (1, 'XL', 15);

-- Tallas para Camiseta Estampada Rock (ID: 2)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(2, 'S', 15), (2, 'M', 25), (2, 'L', 20), (2, 'XL', 15);

-- Tallas para Jeans Clásicos Azul (ID: 3)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(3, '28', 5), (3, '30', 10), (3, '32', 15), (3, '34', 12), (3, '36', 8);

-- Tallas para Jeans Slim Fit Negro (ID: 4)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(4, '28', 4), (4, '30', 8), (4, '32', 12), (4, '34', 10), (4, '36', 6);

-- Tallas para Vestido Elegante Rojo (ID: 5)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(5, 'XS', 3), (5, 'S', 7), (5, 'M', 8), (5, 'L', 5), (5, 'XL', 2);

-- Tallas para Chaqueta Cuero Negra (ID: 6)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(6, 'S', 4), (6, 'M', 6), (6, 'L', 6), (6, 'XL', 4);

-- Tallas para Zapatillas Deportivas Blancas (ID: 7)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(7, '36', 5), (7, '37', 8), (7, '38', 10), (7, '39', 12), (7, '40', 10), (7, '41', 8), (7, '42', 7);

-- Tallas para Bolso de Mano Negro (ID: 8) - Sin tallas específicas
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES (8, 'Única', 35);

-- Tallas para Gorra Baseball Azul (ID: 9) - Sin tallas específicas
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES (9, 'Única', 80);

-- Tallas para Sudadera con Capucha Gris (ID: 10)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(10, 'S', 8), (10, 'M', 12), (10, 'L', 15), (10, 'XL', 10);

-- Tallas para Camiseta Polo Azul (ID: 11)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(11, 'S', 10), (11, 'M', 15), (11, 'L', 18), (11, 'XL', 12);

-- Tallas para Falda Plisada Negra (ID: 12)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(12, 'XS', 5), (12, 'S', 8), (12, 'M', 10), (12, 'L', 7);

-- Tallas para Pantalón Chino Beige (ID: 13)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(13, '28', 6), (13, '30', 8), (13, '32', 12), (13, '34', 10), (13, '36', 4);

-- Tallas para Blusa de Seda Rosa (ID: 14)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(14, 'XS', 4), (14, 'S', 7), (14, 'M', 8), (14, 'L', 6);

-- Tallas para Tenis Casual Blanco (ID: 15)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(15, '36', 6), (15, '37', 8), (15, '38', 10), (15, '39', 12), (15, '40', 8), (15, '41', 6);

-- ===========================================
-- INSERTAR ÓRDENES
-- ===========================================
INSERT INTO Ordenes (UserId, NumeroOrden, Fecha, Subtotal, Itebis, Total, Estado) VALUES
(2, 'ORD-2024-001', '2024-03-20', 79.98, 14.40, 94.38, 'Entregado'),
(3, 'ORD-2024-002', '2024-03-22', 49.99, 9.00, 58.99, 'Enviado'),
(4, 'ORD-2024-003', '2024-03-25', 129.99, 23.40, 153.39, 'Confirmado'),
(5, 'ORD-2024-004', '2024-03-28', 89.99, 16.20, 106.19, 'Pendiente'),
(6, 'ORD-2024-005', '2024-04-01', 164.97, 29.69, 194.66, 'Entregado'),
(7, 'ORD-2024-006', '2024-04-03', 39.99, 7.20, 47.19, 'Enviado'),
(8, 'ORD-2024-007', '2024-04-05', 109.98, 19.80, 129.78, 'Confirmado'),
(9, 'ORD-2024-008', '2024-04-08', 59.99, 10.80, 70.79, 'Pendiente'),
(10, 'ORD-2024-009', '2024-04-10', 199.98, 36.00, 235.98, 'Entregado'),
(2, 'ORD-2024-010', '2024-04-12', 34.99, 6.30, 41.29, 'Enviado');

-- ===========================================
-- INSERTAR ITEMS DE ÓRDENES
-- ===========================================
-- Orden 1: Juan Pérez - Camiseta Básica Blanca x2
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(1, 1, 3, 2, 15.99), -- 2 camisetas M
(1, 9, 36, 1, 19.99); -- 1 gorra

-- Orden 2: María García - Jeans Clásicos Azul
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(2, 3, 8, 1, 49.99); -- 1 jeans talla 32

-- Orden 3: Carlos Rodríguez - Chaqueta Cuero Negra
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(3, 6, 18, 1, 129.99); -- 1 chaqueta L

-- Orden 4: Ana López - Zapatillas Deportivas Blancas
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(4, 7, 23, 1, 89.99); -- 1 zapatillas talla 39

-- Orden 5: Pedro Martínez - Varios productos
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(5, 2, 6, 1, 24.99), -- Camiseta estampada M
(5, 10, 37, 1, 34.99), -- Sudadera M
(5, 11, 40, 1, 29.99); -- Camiseta polo L

-- Orden 6: Laura Sánchez - Bolso de Mano Negro
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(6, 8, 35, 1, 39.99); -- 1 bolso

-- Orden 7: Miguel Torres - Vestido y Blusa
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(7, 5, 14, 1, 79.99), -- Vestido M
(7, 14, 49, 1, 29.99); -- Blusa M

-- Orden 8: Isabel Ramírez - Pantalón Chino
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(8, 13, 44, 1, 59.99); -- Pantalón talla 32

-- Orden 9: David González - Tenis y Sudadera
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(9, 15, 52, 1, 69.99), -- Tenis talla 38
(9, 10, 38, 1, 34.99); -- Sudadera L

-- Orden 10: Juan Pérez - Sudadera
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(10, 10, 39, 1, 34.99); -- Sudadera XL

-- ===========================================
-- INSERTAR PAGOS
-- ===========================================
INSERT INTO Pagos (OrdenId, MetodoPago, Monto, Estado, FechaPago, NumeroTransaccion, DatosPago) VALUES
(1, 'TarjetaCredito', 94.38, 'Completado', '2024-03-20 10:30:00', 'TXN-001-2024', 'Visa **** 1234'),
(2, 'PayPal', 58.99, 'Completado', '2024-03-22 14:15:00', 'PP-002-2024', 'PayPal: maria.garcia@email.com'),
(3, 'TarjetaCredito', 153.39, 'Completado', '2024-03-25 09:45:00', 'TXN-003-2024', 'MasterCard **** 5678'),
(4, 'Transferencia', 106.19, 'Pendiente', NULL, NULL, 'Cuenta: 1234567890'),
(5, 'TarjetaCredito', 194.66, 'Completado', '2024-04-01 16:20:00', 'TXN-005-2024', 'Visa **** 9012'),
(6, 'Efectivo', 47.19, 'Completado', '2024-04-03 11:10:00', 'EF-006-2024', 'Pago en tienda'),
(7, 'TarjetaCredito', 129.78, 'Completado', '2024-04-05 13:25:00', 'TXN-007-2024', 'American Express **** 3456'),
(8, 'PayPal', 70.79, 'Pendiente', NULL, 'PP-008-2024', 'PayPal: isabel.ramirez@email.com'),
(9, 'TarjetaCredito', 235.98, 'Completado', '2024-04-10 15:40:00', 'TXN-009-2024', 'Visa **** 7890'),
(10, 'TarjetaCredito', 41.29, 'Completado', '2024-04-12 12:05:00', 'TXN-010-2024', 'MasterCard **** 1357');

-- ===========================================
-- INSERTAR DATOS DE ENVÍO
-- ===========================================
INSERT INTO DatosEnvios (OrdenId, Nombre, Telefono, Direccion, Ciudad, CodigoPostal, Notas) VALUES
(1, 'Juan Pérez', '+1-809-123-4567', 'Calle Principal 123, Apt 4B', 'Santo Domingo', '10101', 'Entregar en horario de oficina'),
(2, 'María García', '+1-809-234-5678', 'Avenida Independencia 456', 'Santiago', '51000', 'Casa con rejas negras'),
(3, 'Carlos Rodríguez', '+1-809-345-6789', 'Calle Duarte 789, Edificio Central', 'Santo Domingo', '10203', 'Oficina piso 5'),
(4, 'Ana López', '+1-809-456-7890', 'Sector Los Cacicazgos, Calle 8 #12', 'Santo Domingo', '10304', 'Casa esquina con parqueo'),
(5, 'Pedro Martínez', '+1-809-567-8901', 'Avenida 27 de Febrero 1010', 'Santo Domingo', '10405', 'Condominio Las Palmeras'),
(6, 'Laura Sánchez', '+1-809-678-9012', 'Calle El Conde 234, Local 5', 'Santo Domingo', '10506', 'Tienda de ropa'),
(7, 'Miguel Torres', '+1-809-789-0123', 'Avenida Abraham Lincoln 567', 'Santo Domingo', '10607', 'Torre Empresarial, piso 12'),
(8, 'Isabel Ramírez', '+1-809-890-1234', 'Calle Sánchez Ramírez 890', 'Santiago', '51001', 'Casa de dos pisos'),
(9, 'David González', '+1-809-901-2345', 'Avenida Winston Churchill 111', 'Santo Domingo', '10708', 'Urbanización Bella Vista'),
(10, 'Juan Pérez', '+1-809-123-4567', 'Calle Principal 123, Apt 4B', 'Santo Domingo', '10101', 'Entrega express');

PRINT 'Datos de prueba insertados exitosamente en la base de datos de la tienda online.';
PRINT 'Se han creado:';
PRINT '- 3 roles';
PRINT '- 10 usuarios';
PRINT '- 5 categorías';
PRINT '- 5 géneros';
PRINT '- 15 productos con tallas';
PRINT '- 10 órdenes completas';
PRINT '- 18 items de órdenes';
PRINT '- 10 registros de pagos';
PRINT '- 10 registros de datos de envío';