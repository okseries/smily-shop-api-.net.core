# 🚀 Setup Guide - Tienda Online API

**Guía completa para desarrolladores** - Cómo levantar el sistema desde cero

---

## 📋 **Requisitos del Sistema**

### ✅ **Prerrequisitos Obligatorios**
- **.NET 9 SDK** - [Descargar aquí](https://dotnet.microsoft.com/download/dotnet/9.0)
- **Docker Desktop** - [Descargar aquí](https://www.docker.com/products/docker-desktop)
- **Git** - [Descargar aquí](https://git-scm.com/downloads)

### 🛠️ **Herramientas Recomendadas**
- **Visual Studio Code** - [Descargar aquí](https://code.visualstudio.com/)
- **SQL Server Management Studio (SSMS)** - [Descargar aquí](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms) *(Opcional)*
- **Postman** - [Descargar aquí](https://www.postman.com/downloads/) *(Para testing de API)*

### 🔍 **Verificar Instalaciones**
```bash
# Verificar .NET
dotnet --version
# Debe mostrar: 9.0.x

# Verificar Docker
docker --version
# Debe mostrar: Docker version xx.x.x

# Verificar Git
git --version
# Debe mostrar: git version x.x.x
```

---

## 🏗️ **Instalación Paso a Paso**

### 1️⃣ **Clonar el Repositorio**
```bash
# Clonar el proyecto
git clone [URL_DEL_REPOSITORIO]

# Navegar al directorio
cd Tienda_Online

# Verificar que estés en el directorio correcto
ls
# Debes ver: Program.cs, tienda_linea.csproj, docker-compose.yml, etc.
```

### 2️⃣ **Levantar la Base de Datos**
```bash
# Iniciar SQL Server con Docker
docker-compose up -d

# Verificar que el contenedor esté corriendo
docker ps
# Debes ver: sqlserver2022 en estado "Up"
```

**🔧 Datos de conexión por defecto:**
- **Servidor**: `localhost,1433`
- **Usuario**: `SA`
- **Password**: `MyStrongPass123`
- **Base de datos**: `TIENDA_ONLINE` *(se crea automáticamente)*

### 3️⃣ **Restaurar Dependencias**
```bash
# Restaurar paquetes NuGet
dotnet restore

# Verificar que se descargaron correctamente
dotnet list package
```

### 4️⃣ **Aplicar Migraciones**
```bash
# Crear/actualizar la base de datos
dotnet ef database update

# Si es la primera vez, también puedes usar:
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**✅ Verificación**: La base de datos `TIENDA_ONLINE` debe estar creada con todas las tablas.

### 5️⃣ **Cargar Datos de Prueba**
```bash
# Opción 1: Usando SSMS
# - Abrir SQL Server Management Studio
# - Conectar a localhost,1433 (SA/MyStrongPass123)
# - Ejecutar el archivo test-data.sql

# Opción 2: Usando sqlcmd (desde terminal)
sqlcmd -S localhost,1433 -U SA -P MyStrongPass123 -d TIENDA_ONLINE -i test-data.sql
```

### 6️⃣ **Ejecutar la Aplicación**
```bash
# Modo desarrollo
dotnet run

# O especificando el proyecto
dotnet run --project tienda_linea.csproj
```

**🎯 La API estará disponible en:**
- **HTTP**: `http://localhost:5100`
- **HTTPS**: `https://localhost:7100`
- **Swagger UI**: `http://localhost:5100/swagger`

---

## 🔧 **Configuración**

### ⚙️ **Variables de Entorno**

El sistema funciona con la configuración por defecto, pero puedes personalizar:

#### `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TIENDA_ONLINE;User Id=SA;Password=MyStrongPass123;TrustServerCertificate=True;"
  },
  "Jwt": {
    "SecretKey": "rA9s!kLmN0pQ2tUvWxYz1234567890abcdefGHIJKLmnopqrSTUV",
    "Issuer": "TiendaOnlineAPI",
    "Audience": "TiendaOnlineClients"
  }
}
```

#### `appsettings.Development.json`
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information"
    }
  }
}
```

### 🐳 **Docker Compose**

El archivo `docker-compose.yml` está configurado para:
- **SQL Server 2022**: Puerto 1433
- **Volumen persistente**: Los datos sobreviven al reinicio
- **Configuración de desarrollo**: Optimizada para desarrollo local

---

## 🗄️ **Estructura del Proyecto**

```
Tienda_Online/
├── 📁 controller/          # Controladores de la API
│   ├── Categoria.controller.cs
│   ├── Genero.controller.cs
│   ├── Item.controller.cs
│   ├── Orden.controller.cs      # ← Incluye módulo de pagos
│   ├── Producto.controller.cs
│   ├── ProductoTalla.controller.cs
│   ├── Role.controller.cs
│   └── Usuario.controller.cs
├── 📁 data/                # Contexto de Entity Framework
│   └── AppDbContext.cs
├── 📁 dto/                 # Data Transfer Objects
│   ├── categoria.dto.cs
│   ├── genero.dto.cs
│   ├── item.dto.cs
│   ├── orden.dto.cs         # ← DTOs de pagos incluidos
│   ├── producto.dto.cs
│   ├── role.dto.cs
│   ├── talla.dto.cs
│   └── usuario.dto.cs
├── 📁 model/               # Modelos de datos
│   ├── categoria.model.cs
│   ├── Genero.models.cs
│   ├── Item.models.cs
│   ├── Orden.models.cs
│   ├── Pago.models.cs      # ← Modelo de pagos
│   ├── Producto.models.cs
│   ├── ProductoTalla.models.cs
│   ├── Role.models.cs
│   └── Usuario.models.cs
├── 📁 repository/          # Patrón Repository
│   ├── 📁 repositoryImpl/
│   └── *.cs (interfaces)
├── 📁 Migrations/          # Migraciones de EF Core
├── 📄 Program.cs           # Punto de entrada de la aplicación
├── 📄 tienda_linea.csproj  # Archivo de proyecto
├── 📄 docker-compose.yml   # Configuración de Docker
├── 📄 test-data.sql        # Datos de prueba
├── 📄 modulo_pagos.md      # ← Documentación del módulo de pagos
└── 📄 readme.md            # Documentación principal
```

---

## 🔑 **Usuarios de Prueba**

Después de cargar `test-data.sql`, tendrás estos usuarios disponibles:

### 👑 **Administrador**
- **Email**: `admin@tienda.com`
- **Password**: `admin123`
- **Rol**: Admin
- **Permisos**: Acceso completo al sistema

### 👤 **Usuarios Normales**
- **Email**: `juan.perez@email.com` | **Password**: `user123`
- **Email**: `maria.garcia@email.com` | **Password**: `user123`
- **Email**: `carlos.rodriguez@email.com` | **Password**: `user123`
- **Rol**: Usuario/Cliente
- **Permisos**: Crear órdenes, procesar pagos, ver sus órdenes

### 🔐 **Obtener Token JWT**
```bash
curl -X POST http://localhost:5100/api/usuario/login \
  -H "Content-Type: application/json" \
  -d '{
    "correo": "juan.perez@email.com",
    "password": "user123"
  }'
```

---

## 🧪 **Testing de la API**

### 🚀 **Endpoints Principales**

#### 1. **Autenticación**
```bash
# Login
POST http://localhost:5100/api/usuario/login
Content-Type: application/json

{
  "correo": "juan.perez@email.com",
  "password": "user123"
}
```

#### 2. **Productos**
```bash
# Obtener todos los productos
GET http://localhost:5100/api/producto

# Obtener producto por ID
GET http://localhost:5100/api/producto/1
```

#### 3. **Órdenes**
```bash
# Crear orden (requiere token)
POST http://localhost:5100/api/orden
Authorization: Bearer {tu_token_jwt}
Content-Type: application/json

{
  "items": [
    {
      "productoId": 1,
      "productoTallaId": 1,
      "cantidad": 2,
      "precio": 25.99
    }
  ],
  "subtotal": 51.98,
  "itebis": 9.36,
  "total": 61.34,
  "pago": {
    "metodoPago": "tarjeta",
    "monto": 61.34,
    "datosPago": "Visa **** 1234"
  },
  "datosEnvio": {
    "nombre": "Juan Pérez",
    "telefono": "+1234567890",
    "direccion": "Calle Principal 123",
    "ciudad": "Ciudad",
    "codigoPostal": "12345"
  }
}
```

#### 4. **💳 Procesar Pago**
```bash
# Procesar pago de orden existente
POST http://localhost:5100/api/orden/1/procesar-pago
Authorization: Bearer {tu_token_jwt}
Content-Type: application/json

{
  "metodoPago": "tarjeta",
  "monto": 61.34,
  "datosPago": "{\"numeroTarjeta\":\"**** **** **** 1234\", \"titular\":\"Juan Pérez\"}"
}
```

### 📄 **Documentación Completa**
- **API General**: `readme.md`
- **Módulo de Pagos**: `modulo_pagos.md`
- **Swagger UI**: `http://localhost:5100/swagger` *(cuando la app esté corriendo)*

---

## 🐛 **Solución de Problemas**

### ❌ **Error: "No se puede conectar a SQL Server"**
```bash
# Verificar que Docker esté corriendo
docker ps

# Si no hay contenedores, reiniciar Docker
docker-compose down
docker-compose up -d

# Verificar logs del contenedor
docker logs sqlserver2022
```

### ❌ **Error: "Database does not exist"**
```bash
# Aplicar migraciones
dotnet ef database update

# Si hay problemas, resetear migraciones
dotnet ef database drop --force
dotnet ef database update
```

### ❌ **Error: "Package references"**
```bash
# Limpiar y restaurar
dotnet clean
dotnet restore
dotnet build
```

### ❌ **Error: "Puerto 5100 ya en uso"**
```bash
# Ver qué proceso usa el puerto
netstat -ano | findstr :5100

# Matar el proceso (reemplaza PID)
taskkill /PID [PID_NUMBER] /F

# O cambiar puerto en launchSettings.json
```

### ❌ **Error: "JWT Token inválido"**
- Verificar que el token no haya expirado
- Asegurarte de incluir `Bearer ` antes del token
- Verificar que el `SecretKey` en `appsettings.json` sea correcto

---

## 🚀 **Modo Producción**

### 🔒 **Configuración de Seguridad**
```json
{
  "Jwt": {
    "SecretKey": "TU_SECRETO_SUPER_SEGURO_DE_AL_MENOS_64_CARACTERES",
    "Issuer": "TuEmpresa",
    "Audience": "TusClientes"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=tu-servidor-prod;Database=TIENDA_ONLINE_PROD;User Id=tu_usuario;Password=tu_password_seguro;TrustServerCertificate=True;"
  }
}
```

### 🏗️ **Build de Producción**
```bash
# Compilar para producción
dotnet publish -c Release -o ./publish

# Ejecutar en producción
cd publish
dotnet tienda_linea.dll
```

---

