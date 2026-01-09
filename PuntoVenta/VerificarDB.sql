-- Script para verificar la base de datos PuntoVentaDB
-- Ejecuta este script en Visual Studio o SQL Server Management Studio

-- Mostrar todas las tablas
SELECT 
    TABLE_SCHEMA,
    TABLE_NAME,
    TABLE_TYPE
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- Contar registros en cada tabla
PRINT '=== Clientes ===';
SELECT COUNT(*) AS TotalClientes FROM Clientes;

PRINT '=== Productos ===';
SELECT COUNT(*) AS TotalProductos FROM Productos;

PRINT '=== Ventas ===';
SELECT COUNT(*) AS TotalVentas FROM Ventas;

PRINT '=== Detalles de Venta ===';
SELECT COUNT(*) AS TotalDetalles FROM DetallesVenta;

-- Ver estructura de la tabla Clientes
PRINT '=== Estructura de Clientes ===';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Clientes';

-- Ver estructura de la tabla Productos
PRINT '=== Estructura de Productos ===';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Productos';

-- Ver estructura de la tabla Ventas
PRINT '=== Estructura de Ventas ===';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'Ventas';

-- Ver estructura de la tabla DetallesVenta
PRINT '=== Estructura de DetallesVenta ===';
SELECT 
    COLUMN_NAME,
    DATA_TYPE,
    CHARACTER_MAXIMUM_LENGTH,
    IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'DetallesVenta';





