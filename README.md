# 🛒 Sistema de Punto de Venta

Sistema completo de punto de venta desarrollado con **Windows Forms** y **.NET 8** usando **Entity Framework Core** con enfoque **Code First**.

## 📋 Características

### Módulo de Clientes (CRUD)
- Gestión completa de clientes
- Campos: Nombre, Teléfono, Dirección
- Operaciones: Crear, Leer, Actualizar, Eliminar

### Módulo de Productos (CRUD)
- Gestión completa de productos
- Campos: Clave (única), Descripción, Precio, Existencias
- Operaciones: Crear, Leer, Actualizar, Eliminar
- Validación de clave única

### Módulo de Ventas
- **Selección de cliente obligatoria** para cada venta
- Ingresar productos por clave
- Si se agrega el mismo producto, aumenta la cantidad automáticamente
- Vista de tabla con: Clave, Descripción, Precio, Cantidad, Importe, Existencias
- Cálculo automático del total
- Descuenta automáticamente las existencias al guardar
- Guarda tickets en base de datos con todos los detalles

### Módulo de Consulta de Ventas ✨ NUEVO
- Visualizar todas las ventas realizadas
- Búsqueda por número de ticket
- Filtrado por rango de fechas
- Ver detalle completo de cada venta
- Muestra cliente, fecha, total y productos vendidos
- Cálculo de total de ventas del período

## 🚀 Instalación y Configuración

### Prerrequisitos
- Visual Studio 2022 o superior
- .NET 8 SDK
- SQL Server LocalDB (viene con Visual Studio)

### Paso 1: Restaurar paquetes NuGet

Abre el proyecto en Visual Studio y ejecuta:

```bash
dotnet restore
```

O deja que Visual Studio restaure automáticamente los paquetes al abrir el proyecto.

### Paso 2: Crear la Base de Datos (Code First)

#### Opción A: Usando PowerShell o Terminal (Recomendado)

1. **Instalar las herramientas de Entity Framework** (solo la primera vez):
```powershell
dotnet tool install --global dotnet-ef --version 8.0.0
```

2. **Navegar a la carpeta del proyecto**:
```powershell
cd PuntoVenta
```

3. **Crear la migración inicial**:
```powershell
dotnet ef migrations add InitialCreate
```

4. **Aplicar la migración y crear la base de datos**:
```powershell
dotnet ef database update
```

#### Opción B: Usando la Consola del Administrador de Paquetes de Visual Studio

1. Abre la **Consola del Administrador de Paquetes** en Visual Studio:
   - Menú: `Herramientas` > `Administrador de paquetes NuGet` > `Consola del Administrador de paquetes`

2. Asegúrate de que el proyecto predeterminado sea `PuntoVenta`

3. Ejecuta los siguientes comandos:
```powershell
Add-Migration InitialCreate
Update-Database
```

---

Esto creará automáticamente la base de datos `PuntoVentaDB` en tu SQL Server LocalDB con todas las tablas necesarias:
- Clientes
- Productos
- Ventas
- DetallesVenta

### Paso 3: Ejecutar el Proyecto

Presiona **F5** o haz clic en el botón **▶ Iniciar** en Visual Studio.

## 📦 Paquetes NuGet Utilizados

- `Microsoft.EntityFrameworkCore` (8.0.0)
- `Microsoft.EntityFrameworkCore.SqlServer` (8.0.0)
- `Microsoft.EntityFrameworkCore.Tools` (8.0.0)

## 🗄️ Estructura de la Base de Datos

### Tabla: Clientes
| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Clave primaria |
| Nombre | nvarchar(100) | Nombre del cliente |
| Telefono | nvarchar(20) | Teléfono del cliente |
| Direccion | nvarchar(200) | Dirección del cliente |

### Tabla: Productos
| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Clave primaria |
| Clave | nvarchar(50) | Clave única del producto |
| Descripcion | nvarchar(200) | Descripción del producto |
| Precio | decimal(18,2) | Precio del producto |
| Existencias | int | Cantidad en stock |

### Tabla: Ventas
| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Clave primaria (Ticket) |
| Fecha | datetime2 | Fecha y hora de la venta |
| ClienteId | int | FK a Clientes (obligatorio) |
| Total | decimal(18,2) | Total de la venta |

### Tabla: DetallesVenta
| Campo | Tipo | Descripción |
|-------|------|-------------|
| Id | int | Clave primaria |
| VentaId | int | FK a Ventas |
| ProductoId | int | FK a Productos |
| ClaveProducto | nvarchar(max) | Clave del producto |
| Descripcion | nvarchar(max) | Descripción del producto |
| Precio | decimal(18,2) | Precio al momento de la venta |
| Cantidad | int | Cantidad vendida |
| Importe | decimal(18,2) | Total del detalle |

## 🔍 Cómo Ver la Base de Datos

### Opción 1: Explorador de Objetos de SQL Server en Visual Studio

1. En Visual Studio, ve a: **Ver** → **Explorador de objetos de SQL Server**
2. Expande: **SQL Server** → **(localdb)\mssqllocaldb**
3. Expande: **Bases de datos** → **PuntoVentaDB**
4. Ahí verás todas tus tablas: `Clientes`, `Productos`, `Ventas`, `DetallesVenta`

### Opción 2: SQL Server Management Studio (SSMS)

1. Abre **SQL Server Management Studio**
2. En "Conectar al servidor" usa estos datos:
   - **Tipo de servidor**: Motor de base de datos
   - **Nombre del servidor**: `(localdb)\mssqllocaldb`
   - **Autenticación**: Autenticación de Windows
3. Haz clic en **Conectar**
4. Expande **Bases de datos** → **PuntoVentaDB**

### Opción 3: Verificar desde la línea de comandos

```powershell
# Ver todas las instancias de LocalDB
sqllocaldb info

# Iniciar LocalDB (si no está corriendo)
sqllocaldb start mssqllocaldb

# Ver información de la instancia
sqllocaldb info mssqllocaldb
```

### Cadena de Conexión

Si necesitas conectarte desde otra herramienta, usa esta cadena:

```
Server=(localdb)\mssqllocaldb;Database=PuntoVentaDB;Trusted_Connection=True;
```

## 🎯 Uso del Sistema

### Gestión de Clientes
1. Desde el menú principal, haz clic en "📋 Gestión de Clientes"
2. Completa los campos y haz clic en "Guardar"
3. Selecciona un cliente de la tabla para editarlo
4. Usa "Eliminar" para borrar un cliente seleccionado

### Gestión de Productos
1. Desde el menú principal, haz clic en "📦 Gestión de Productos"
2. Ingresa una clave única para el producto
3. Completa descripción, precio y existencias
4. Haz clic en "Guardar"
5. La clave del producto debe ser única

### Realizar Ventas
1. Desde el menú principal, haz clic en "💰 Realizar Venta"
2. **Selecciona un cliente** del menú desplegable (obligatorio)
3. Ingresa la clave del producto y presiona Enter o haz clic en "Agregar"
4. Si ingresas el mismo producto nuevamente, solo aumentará la cantidad
5. El total se actualiza automáticamente
6. Haz clic en "Guardar Venta" para completar
7. Las existencias se descontarán automáticamente
8. Se generará un ticket con número de folio

### Consultar Ventas
1. Desde el menú principal, haz clic en "📊 Consultar Ventas"
2. **Ver todas las ventas**: Haz clic en "Ver Todas"
3. **Buscar por ticket**: Ingresa el número de ticket y haz clic en "Buscar"
4. **Buscar por fechas**: Selecciona rango de fechas y haz clic en "Buscar"
5. Al seleccionar una venta, verás el detalle completo de productos
6. Se muestra el total de ventas del período consultado

## ⚙️ Configuración de la Cadena de Conexión

Si necesitas cambiar la cadena de conexión, edita el archivo:

`PuntoVenta/Data/PuntoVentaContext.cs`

```csharp
optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=PuntoVentaDB;Trusted_Connection=True;");
```

### Para usar SQL Server completo:
```csharp
optionsBuilder.UseSqlServer(@"Server=localhost;Database=PuntoVentaDB;User Id=tu_usuario;Password=tu_password;TrustServerCertificate=True;");
```

## 🔧 Comandos Útiles de Entity Framework

### Usando dotnet ef (PowerShell/Terminal)

#### Ver las migraciones aplicadas
```powershell
dotnet ef migrations list
```

#### Crear nueva migración después de cambios en los modelos
```powershell
dotnet ef migrations add NombreDeLaMigracion
dotnet ef database update
```

#### Revertir la última migración
```powershell
dotnet ef database update NombreMigracionAnterior
```

#### Eliminar la última migración (sin aplicar)
```powershell
dotnet ef migrations remove
```

#### Eliminar la base de datos
```powershell
dotnet ef database drop
```

---

### Usando Consola del Administrador de Paquetes (Visual Studio)

#### Ver las migraciones aplicadas
```powershell
Get-Migration
```

#### Crear nueva migración
```powershell
Add-Migration NombreDeLaMigracion
Update-Database
```

#### Revertir migración
```powershell
Update-Database -Migration NombreMigracionAnterior
```

#### Eliminar la base de datos
```powershell
Drop-Database
```

## 📁 Estructura del Proyecto

```
PuntoVenta/
├── Data/
│   └── PuntoVentaContext.cs       # DbContext para Code First
├── Models/
│   ├── Cliente.cs                 # Entidad Cliente
│   ├── Producto.cs                # Entidad Producto
│   ├── Venta.cs                   # Entidad Venta
│   └── DetalleVenta.cs            # Entidad DetalleVenta
├── Forms/
│   ├── ClientesForm.cs            # Formulario CRUD Clientes
│   ├── ProductosForm.cs           # Formulario CRUD Productos
│   ├── VentasForm.cs              # Formulario de Ventas
│   └── ConsultaVentasForm.cs      # Formulario Consulta de Ventas
├── Form1.cs                       # Menú Principal
├── Program.cs                     # Punto de entrada
└── PuntoVenta.csproj              # Archivo del proyecto
```

## 💡 Notas Importantes

1. **Code First**: Este proyecto usa Entity Framework Core Code First, lo que significa que la base de datos se genera automáticamente desde las clases del modelo.

2. **LocalDB**: Por defecto usa SQL Server LocalDB que viene con Visual Studio. No necesitas instalar SQL Server completo.

3. **Validaciones**: El sistema incluye validaciones para:
   - Claves únicas de productos
   - Existencias suficientes antes de vender
   - Campos obligatorios
   - Formato de precios y cantidades

4. **Transacciones**: Las ventas se guardan usando transacciones para garantizar que las existencias se actualicen correctamente o se revierta todo en caso de error.

5. **Relación Cliente-Venta**: Cada venta está asociada obligatoriamente a un cliente, permitiendo llevar un historial completo de compras por cliente.

## 🐛 Solución de Problemas

### Error: "A network-related or instance-specific error occurred"
- Asegúrate de que SQL Server LocalDB esté instalado
- Ejecuta: `sqllocaldb start mssqllocaldb`

### Error: "Cannot open database"
- Ejecuta `Update-Database` en la Consola del Administrador de Paquetes

### Error: "The Entity Framework tools version X.X.X is older than that of the runtime"
- Actualiza los paquetes NuGet a la misma versión

---

**Desarrollado con ❤️ para proyecto escolar**

