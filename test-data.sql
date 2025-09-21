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
('BER001', 'Bermudas', 'bermudas-casual', 'Bermudas cómodas para uso casual', 1000, 5, 2, 2, 'bermudas,casual,hombre'),
('PANT001', 'Pantalón Corto de botones', 'pantalon-corto-botones', 'Pantalón corto elegante con botones', 600, 48, 2, 1, 'pantalon,corto,botones,elegante'),
('JEAN001', 'Pantalón corto jeans', 'pantalon-corto-jeans', 'Pantalón corto de mezclilla azul', 600, 7, 2, 1, 'jeans,corto,mezclilla'),
('PANT002', 'Pantalon negro largo', 'pantalon-negro-largo', 'Pantalón largo negro formal', 650, 12, 2, 2, 'pantalon,negro,largo,formal'),
('ENT001', 'Enterizo Corto', 'enterizo-corto-casual', 'Enterizo corto para ocasiones casuales', 600, 20, 1, 1, 'enterizo,corto,casual'),
('CONJ001', 'Conjunto', 'conjunto-completo', 'Conjunto completo de dos piezas', 650, 24, 1, 1, 'conjunto,set,completo'),
('ENT002', 'Enterizo Largo', 'enterizo-largo-elegante', 'Enterizo largo para ocasiones especiales', 600, 24, 1, 1, 'enterizo,largo,elegante'),
('BLU001', 'Blusa con Diamante', 'blusa-con-diamante', 'Blusa elegante decorada con diamantes', 350, 12, 1, 1, 'blusa,diamante,elegante'),
('TOP001', 'top con Diamantes', 'top-diamantes-brillante', 'Top brillante con detalles de diamantes', 350, 10, 1, 1, 'top,diamantes,brillante'),
('BLU002', 'Blusa jeans con flores', 'blusa-jeans-flores', 'Blusa de mezclilla con estampado floral', 350, 12, 1, 1, 'blusa,jeans,flores'),
('BLU003', 'Blusa muñequito', 'blusa-munequito', 'Blusa con estampado de muñequito', 350, 12, 1, 1, 'blusa,munequito,estampado'),
('TOP002', 'top Jeans efecto tornasol', 'top-jeans-tornasol', 'Top de mezclilla con efecto tornasol', 350, 14, 1, 1, 'top,jeans,tornasol'),
('TOP003', 'top jeans tipo Flor', 'top-jeans-flor', 'Top de mezclilla con diseño floral', 350, 4, 1, 1, 'top,jeans,flor'),
('TOP004', 'top malla engomada', 'top-malla-engomada', 'Top de malla con acabado engomado', 350, 26, 1, 1, 'top,malla,engomado'),
('TOP005', 'Top sin costuras', 'top-sin-costuras', 'Top cómodo sin costuras visibles', 250, 0, 1, 1, 'top,sin-costuras,comodo'),
('COR001', 'Corset', 'corset-clasico', 'Corset clásico ajustable', 200, 64, 1, 1, 'corset,clasico,ajustable'),
('TOP006', 'Top con diseño', 'top-con-diseno', 'Top con diseño moderno y atractivo', 350, 2, 1, 1, 'top,diseno,moderno'),
('BRA001', 'Bra set animal print', 'bra-set-animal-print', 'Conjunto de bra con estampado animal', 400, 8, 3, 1, 'bra,set,animal-print'),
('BRA002', 'Bra set transparente', 'bra-set-transparente', 'Conjunto de bra con material transparente', 400, 6, 3, 1, 'bra,set,transparente'),
('TOP007', 'Top Doble forro', 'top-doble-forro', 'Top con doble forro para mayor comodidad', 300, 55, 1, 1, 'top,doble-forro,comodo'),
('BRA003', 'Bra set V', 'bra-set-v', 'Conjunto de bra con escote en V', 400, 6, 3, 1, 'bra,set,escote-v'),
('COR002', 'Corset Mis', 'corset-mis', 'Corset Miss con diseño especial', 400, 25, 1, 1, 'corset,miss,especial'),
('PANT003', 'Panti victorias secret', 'panti-victorias-secret', 'Panti estilo Victoria''s Secret', 150, 49, 3, 1, 'panti,victorias-secret,intimo'),
('POLO001', 'Polos T-shirt en algodón seco', 'polo-algodon-seco', 'Polo T-shirt de algodón seco transpirable', 350, 61, 2, 3, 'polo,algodon,seco,transpirable'),
('TOP008', 'top descontado', 'top-descontado', 'Top con descuento especial', 250, 11, 1, 1, 'top,descuento,oferta'),
('TOP009', 'Top tipo bra', 'top-tipo-bra', 'Top estilo bra deportivo', 250, 94, 1, 1, 'top,bra,deportivo'),
('TOP010', 'top reductor', 'top-reductor', 'Top con efecto reductor', 300, 3, 1, 1, 'top,reductor,moldeador'),
('TOP011', 'Top Fashion', 'top-fashion', 'Top fashion moderno', 250, 13, 1, 1, 'top,fashion,moderno'),
('TOP012', 'Top sweet baby', 'top-sweet-baby', 'Top con estampado sweet baby', 250, 3, 1, 1, 'top,sweet,baby'),
('TOP013', 'Top con flores', 'top-con-flores', 'Top decorado con flores', 350, 5, 1, 1, 'top,flores,floral');

-- ===========================================
-- INSERTAR TALLAS PARA PRODUCTOS
-- ===========================================
-- Tallas para Bermudas (ID: 1)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(1, 'S', 1), (1, 'M', 2), (1, 'L', 2);

-- Tallas para Pantalón Corto de botones (ID: 2)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(2, 'XS', 10), (2, 'S', 12), (2, 'M', 15), (2, 'L', 11);

-- Tallas para Pantalón corto jeans (ID: 3)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(3, 'XS', 1), (3, 'S', 2), (3, 'M', 2), (3, 'L', 2);

-- Tallas para Pantalon negro largo (ID: 4)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(4, 'S', 3), (4, 'M', 4), (4, 'L', 3), (4, 'XL', 2);

-- Tallas para Enterizo Corto (ID: 5)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(5, 'XS', 4), (5, 'S', 6), (5, 'M', 6), (5, 'L', 4);

-- Tallas para Conjunto (ID: 6)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(6, 'S', 6), (6, 'M', 8), (6, 'L', 6), (6, 'XL', 4);

-- Tallas para Enterizo Largo (ID: 7)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(7, 'XS', 6), (7, 'S', 8), (7, 'M', 6), (7, 'L', 4);

-- Tallas para productos one-size (ID: 8-30)
INSERT INTO ProductoTallas (ProductoId, Talla, Stock) VALUES
(8, 'Única', 12), (9, 'Única', 10), (10, 'Única', 12), (11, 'Única', 12),
(12, 'Única', 14), (13, 'Única', 4), (14, 'Única', 26), (15, 'Única', 0),
(16, 'Única', 64), (17, 'Única', 2), (18, 'Única', 8), (19, 'Única', 6),
(20, 'Única', 55), (21, 'Única', 6), (22, 'Única', 25), (23, 'Única', 49),
(24, 'Única', 61), (25, 'Única', 11), (26, 'Única', 94), (27, 'Única', 3),
(28, 'Única', 13), (29, 'Única', 3), (30, 'Única', 5);

-- ===========================================
-- INSERTAR IMÁGENES DE PRODUCTOS
-- ===========================================
INSERT INTO ProductoImagenes (ProductoId, Url, AltText, EsPrincipal, Orden, CreatedAt) VALUES
-- Bermudas (ID: 1)
(1, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1755012380/kmn0y3ku7chkbvnt95d1.jpg', 'Bermudas casuales cómodas', 1, 1, '2024-03-20 10:30:00'),

-- Pantalón corto jeans (ID: 3)  
(3, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1755011409/oi2zaxuko8fbrumcnmyb.jpg', 'Pantalón corto de mezclilla', 1, 1, '2024-03-20 10:30:00'),

-- top con Diamantes (ID: 9)
(9, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1755268549/rqepbai7xsve5vssxwbi.jpg', 'Top brillante con diamantes', 1, 1, '2024-03-20 10:30:00'),

-- top Jeans efecto tornasol (ID: 12)
(12, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754931154/hjroal60lashml6flfcb.jpg', 'Top de mezclilla con efecto tornasol', 1, 1, '2024-03-20 10:30:00'),

-- top jeans tipo Flor (ID: 13)
(13, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754931269/vrh0dg5zt2b1bdj9lktl.jpg', 'Top de mezclilla con diseño floral', 1, 1, '2024-03-20 10:30:00'),

-- top malla engomada (ID: 14)
(14, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754931368/mnne1kz2pfixfq4hvw8w.jpg', 'Top de malla engomada', 1, 1, '2024-03-20 10:30:00'),

-- Top sin costuras (ID: 15)
(15, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754931405/mthr4nqbnkziiw0rswl0.jpg', 'Top sin costuras cómodo', 1, 1, '2024-03-20 10:30:00'),

-- Corset (ID: 16)
(16, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754931550/oy6ryuetttmv0nqlyua7.jpg', 'Corset clásico ajustable', 1, 1, '2024-03-20 10:30:00'),

-- Top con diseño (ID: 17)
(17, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754931674/ao4hvwjk1xovbmjqtgdp.jpg', 'Top con diseño moderno', 1, 1, '2024-03-20 10:30:00'),

-- Bra set animal print (ID: 18)
(18, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754931748/aienqrp9edcoulznfupx.jpg', 'Conjunto bra con estampado animal', 1, 1, '2024-03-20 10:30:00'),

-- Bra set transparente (ID: 19)
(19, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754931816/zve2ukslnvqotk98isek.jpg', 'Conjunto bra transparente', 1, 1, '2024-03-20 10:30:00'),

-- Top Doble forro (ID: 20)
(20, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754931869/tenia10c2j0czrfzuehi.jpg', 'Top con doble forro', 1, 1, '2024-03-20 10:30:00'),

-- Bra set V (ID: 21)
(21, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754931967/z8qqhnjjmd7tjzpf9586.jpg', 'Conjunto bra con escote V', 1, 1, '2024-03-20 10:30:00'),

-- Corset Mis (ID: 22)
(22, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754932039/skpjbt4cvhvj3qykpfyu.jpg', 'Corset Miss especial', 1, 1, '2024-03-20 10:30:00'),

-- Panti victorias secret (ID: 23)
(23, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754932235/uv1ajkcwdiuxuw0m1upj.jpg', 'Panti estilo Victoria Secret', 1, 1, '2024-03-20 10:30:00'),

-- Polos T-shirt en algodón seco (ID: 24)
(24, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754932455/spqsag79wpubjdsya60f.jpg', 'Polo de algodón seco transpirable', 1, 1, '2024-03-20 10:30:00'),

-- top descontado (ID: 25)
(25, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754935892/efoxqprjydu9elf1tmle.jpg', 'Top con descuento especial', 1, 1, '2024-03-20 10:30:00'),

-- Top tipo bra (ID: 26)
(26, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754935920/aey8xiqocafs33atccvp.jpg', 'Top estilo bra deportivo', 1, 1, '2024-03-20 10:30:00'),

-- top reductor (ID: 27)
(27, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754935984/o5hridhryltafocptov8.jpg', 'Top con efecto reductor', 1, 1, '2024-03-20 10:30:00'),

-- Top Fashion (ID: 28)
(28, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754936218/attkpusayr21uxhgzvge.jpg', 'Top fashion moderno', 1, 1, '2024-03-20 10:30:00'),

-- Top sweet baby (ID: 29)
(29, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754936267/vyb9crzjcohamyfn9ri7.jpg', 'Top con estampado sweet baby', 1, 1, '2024-03-20 10:30:00'),

-- Top con flores (ID: 30)
(30, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754936313/a4o0np2n6w2kubzmqjip.jpg', 'Top decorado con flores', 1, 1, '2024-03-20 10:30:00');

-- ===========================================
-- INSERTAR ÓRDENES
-- ===========================================
INSERT INTO Ordenes (UserId, NumeroOrden, Fecha, Subtotal, Itebis, Total, Estado) VALUES
(2, 'ORD-2024-001', '2024-03-20', 1350.00, 243.00, 1593.00, 'Entregado'),
(3, 'ORD-2024-002', '2024-03-22', 600.00, 108.00, 708.00, 'Enviado'),
(4, 'ORD-2024-003', '2024-03-25', 650.00, 117.00, 767.00, 'Confirmado'),
(5, 'ORD-2024-004', '2024-03-28', 200.00, 36.00, 236.00, 'Pendiente'),
(6, 'ORD-2024-005', '2024-04-01', 950.00, 171.00, 1121.00, 'Entregado'),
(7, 'ORD-2024-006', '2024-04-03', 250.00, 45.00, 295.00, 'Enviado'),
(8, 'ORD-2024-007', '2024-04-05', 1000.00, 180.00, 1180.00, 'Confirmado'),
(9, 'ORD-2024-008', '2024-04-08', 650.00, 117.00, 767.00, 'Pendiente'),
(10, 'ORD-2024-009', '2024-04-10', 700.00, 126.00, 826.00, 'Entregado'),
(2, 'ORD-2024-010', '2024-04-12', 300.00, 54.00, 354.00, 'Enviado');

-- ===========================================
-- INSERTAR ITEMS DE ÓRDENES
-- ===========================================
-- Orden 1: Juan Pérez - Bermudas x1 + Top con diamantes x1
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(1, 1, 2, 1, 1000), -- 1 bermuda M
(1, 9, 41, 1, 350); -- 1 top con diamantes

-- Orden 2: María García - Pantalón corto jeans
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(2, 3, 6, 1, 600); -- 1 pantalón corto jeans M

-- Orden 3: Carlos Rodríguez - Pantalón negro largo
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(3, 4, 9, 1, 650); -- 1 pantalón negro L

-- Orden 4: Ana López - Corset
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(4, 16, 47, 1, 200); -- 1 corset

-- Orden 5: Pedro Martínez - Varios productos
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(5, 12, 43, 1, 350), -- Top jeans tornasol
(5, 28, 59, 1, 250), -- Top fashion
(5, 24, 55, 1, 350); -- Polo algodón

-- Orden 6: Laura Sánchez - Top tipo bra
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(6, 26, 57, 1, 250); -- 1 top tipo bra

-- Orden 7: Miguel Torres - Bra set y Enterizo
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(7, 18, 49, 1, 400), -- Bra set animal print
(7, 5, 17, 1, 600); -- Enterizo corto

-- Orden 8: Isabel Ramírez - Conjunto
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(8, 6, 21, 1, 650); -- Conjunto M

-- Orden 9: David González - Top con flores y Polo
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(9, 30, 61, 1, 350), -- Top con flores
(9, 24, 55, 1, 350); -- Polo algodón

-- Orden 10: Juan Pérez - Top reductor
INSERT INTO Items (OrdenId, ProductoId, TallaId, Cantidad, Precio) VALUES
(10, 27, 58, 1, 300); -- Top reductor

-- ===========================================
-- INSERTAR PAGOS
-- ===========================================
INSERT INTO Pagos (OrdenId, MetodoPago, Monto, Estado, FechaPago, NumeroTransaccion, DatosPago) VALUES
(1, 'TarjetaCredito', 1593.00, 'Completado', '2024-03-20 10:30:00', 'TXN-001-2024', 'Visa **** 1234'),
(2, 'PayPal', 708.00, 'Completado', '2024-03-22 14:15:00', 'PP-002-2024', 'PayPal: maria.garcia@email.com'),
(3, 'TarjetaCredito', 767.00, 'Completado', '2024-03-25 09:45:00', 'TXN-003-2024', 'MasterCard **** 5678'),
(4, 'Transferencia', 236.00, 'Pendiente', NULL, NULL, 'Cuenta: 1234567890'),
(5, 'TarjetaCredito', 1121.00, 'Completado', '2024-04-01 16:20:00', 'TXN-005-2024', 'Visa **** 9012'),
(6, 'Efectivo', 295.00, 'Completado', '2024-04-03 11:10:00', 'EF-006-2024', 'Pago en tienda'),
(7, 'TarjetaCredito', 1180.00, 'Completado', '2024-04-05 13:25:00', 'TXN-007-2024', 'American Express **** 3456'),
(8, 'PayPal', 767.00, 'Pendiente', NULL, 'PP-008-2024', 'PayPal: isabel.ramirez@email.com'),
(9, 'TarjetaCredito', 826.00, 'Completado', '2024-04-10 15:40:00', 'TXN-009-2024', 'Visa **** 7890'),
(10, 'TarjetaCredito', 354.00, 'Completado', '2024-04-12 12:05:00', 'TXN-010-2024', 'MasterCard **** 1357');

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
PRINT '- 30 productos con imágenes reales';
PRINT '- Tallas configuradas para todos los productos';
PRINT '- 22 imágenes de productos de Cloudinary';
PRINT '- 10 órdenes completas';
PRINT '- 15 items de órdenes';
PRINT '- 10 registros de pagos';
PRINT '- 10 registros de datos de envío';