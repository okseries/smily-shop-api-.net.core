-- Script de actualización para agregar imágenes faltantes a productos
-- Ejecutar después de tener la base de datos con productos creados

USE tienda_linea;
GO

-- ===========================================
-- AGREGAR IMÁGENES FALTANTES A PRODUCTOS
-- ===========================================

-- Insertar imágenes para productos que no las tienen
INSERT INTO ProductoImagenes (ProductoId, Url, AltText, EsPrincipal, Orden, CreatedAt) VALUES

-- Pantalón Corto de botones (ID: 2) - No tenía imagen en la data original, usar una similar
(2, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1755012380/kmn0y3ku7chkbvnt95d1.jpg', 'Pantalón corto elegante con botones', 1, 1, '2024-03-20 10:30:00'),

-- Pantalon negro largo (ID: 4) - No tenía imagen en la data original
(4, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1755012744/ahjteojbqpz3zgmv8exm.jpg', 'Pantalón largo negro formal', 1, 1, '2024-03-20 10:30:00'),

-- Enterizo Corto (ID: 5) - No tenía imagen en la data original, usar enterizo disponible
(5, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754942693/rn8gybiytaio4yw9vucb.jpg', 'Enterizo corto para ocasiones casuales', 1, 1, '2024-03-20 10:30:00'),

-- Conjunto (ID: 6) - No tenía imagen en la data original, usar set disponible
(6, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1755015533/ugd6kpnwgsddwazanaen.jpg', 'Conjunto completo de dos piezas', 1, 1, '2024-03-20 10:30:00'),

-- Enterizo Largo (ID: 7) - No tenía imagen en la data original
(7, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1755015081/ozb4nitydjmcdrco3zqe.jpg', 'Enterizo largo para ocasiones especiales', 1, 1, '2024-03-20 10:30:00'),

-- Blusa con Diamante (ID: 8) - No tenía imagen en la data original, usar blusa con diamantes
(8, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1755869453/t4k9puncss6bv9nzqcap.jpg', 'Blusa elegante decorada con diamantes', 1, 1, '2024-03-20 10:30:00'),

-- Blusa jeans con flores (ID: 10) - No tenía imagen en la data original
(10, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754936724/s2swsbgyutu7aqijerqg.jpg', 'Blusa de mezclilla con estampado floral', 1, 1, '2024-03-20 10:30:00'),

-- Blusa muñequito (ID: 11) - No tenía imagen en la data original, usar top con diseño
(11, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754936524/rgchi5hx23dlzkldrjvs.jpg', 'Blusa con estampado de muñequito', 1, 1, '2024-03-20 10:30:00');

-- ===========================================
-- ACTUALIZAR PRODUCTOS EXISTENTES CON IMÁGENES ADICIONALES
-- ===========================================

-- Agregar imágenes secundarias para productos que ya tienen una imagen principal
-- Esto enriquece la galería de cada producto

-- Bermudas (ID: 1) - Agregar vista lateral o detalle
INSERT INTO ProductoImagenes (ProductoId, Url, AltText, EsPrincipal, Orden, CreatedAt) VALUES
(1, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1755010722/tab6p5mjhbp3unxk58rj.jpg', 'Bermudas vista lateral', 0, 2, '2024-03-20 10:31:00');

-- Top con diamantes (ID: 9) - Agregar vista de detalle
INSERT INTO ProductoImagenes (ProductoId, Url, AltText, EsPrincipal, Orden, CreatedAt) VALUES
(9, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1755869628/ghxpwnx9ocjcijhjeipi.jpg', 'Top con diamantes vista detalle', 0, 2, '2024-03-20 10:31:00');

-- Corset (ID: 16) - Agregar vista posterior
INSERT INTO ProductoImagenes (ProductoId, Url, AltText, EsPrincipal, Orden, CreatedAt) VALUES
(16, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1758381957/wz6nsf3uovgylj4qm0q0.jpg', 'Corset vista posterior', 0, 2, '2024-03-20 10:31:00');

-- Top fashion (ID: 28) - Agregar vista alternativa
INSERT INTO ProductoImagenes (ProductoId, Url, AltText, EsPrincipal, Orden, CreatedAt) VALUES
(28, 'https://res.cloudinary.com/duy4vkzet/image/upload/v1754936356/l28pmusu62pnocagf6ne.jpg', 'Top fashion vista alternativa', 0, 2, '2024-03-20 10:31:00');

PRINT 'Script de actualización de imágenes ejecutado exitosamente.';
PRINT 'Se han agregado:';
PRINT '- 8 imágenes principales para productos sin imagen';
PRINT '- 4 imágenes secundarias para enriquecer galerías';
PRINT 'Total: 12 nuevas imágenes agregadas a la base de datos.';

-- ===========================================
-- VERIFICAR RESULTADOS
-- ===========================================

-- Consulta para verificar productos sin imágenes (debe retornar 0 filas)
SELECT p.Id, p.Nombre, COUNT(pi.Id) as CantidadImagenes
FROM Productos p
LEFT JOIN ProductoImagenes pi ON p.Id = pi.ProductoId
GROUP BY p.Id, p.Nombre
HAVING COUNT(pi.Id) = 0;

-- Consulta para ver resumen de imágenes por producto
SELECT p.Id, p.Nombre, COUNT(pi.Id) as CantidadImagenes,
       MAX(CASE WHEN pi.EsPrincipal = 1 THEN 'Sí' ELSE 'No' END) as TieneImagenPrincipal
FROM Productos p
LEFT JOIN ProductoImagenes pi ON p.Id = pi.ProductoId
GROUP BY p.Id, p.Nombre
ORDER BY p.Id;