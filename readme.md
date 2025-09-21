# 🛍️ Tienda Online API

API REST para e-commerce desarrollada con .NET 9, Entity Framework Core y SQL Server.

## 🚀 Configuración Inicial

### Prerrequisitos
- .NET 9 SDK
- Docker (para SQL Server)
- SQL Server Management Studio (opcional)

### Instalación
1. Clonar el repositorio
2. Ejecutar SQL Server con Docker:
   ```bash
   docker-compose up -d
   ```
3. Aplicar migraciones:
   ```bash
   dotnet ef database update
   ```
4. Ejecutar la aplicación:
   ```bash
   dotnet run
   ```

La API estará disponible en: `http://localhost:5100`

---

## 📚 Endpoints de la API

### 🛍️ Productos

#### Obtener todos los productos
```http
GET http://localhost:5100/api/producto
```

#### Obtener producto por ID (incluye tallas disponibles)
```http
GET http://localhost:5100/api/producto/{id}
```

#### Filtrar productos por categoría
```http
GET http://localhost:5100/api/producto/categoria/{categoriaId}
```

#### Filtrar productos por género
```http
GET http://localhost:5100/api/producto/genero/{generoId}
```

#### Crear nuevo producto
```http
POST http://localhost:5100/api/producto
Content-Type: application/json

{
  "codigo": "PROD001",
  "nombre": "Camiseta Deportiva",
  "slug": "camiseta-deportiva-nike",
  "descripcion": "Camiseta de alta calidad para deportes",
  "precio": 29.99,
  "stock": 100,
  "tags": ["deportivo", "camiseta", "nike"],
  "categoriaId": 1,
  "generoId": 1
}
```

### 👥 Usuarios y Autenticación

#### Registro de nuevo usuario
```http
POST http://localhost:5100/api/usuario/register
Content-Type: application/json

{
  "nombre": "Juan Pérez",
  "telefono": "809-123-4567",
  "correo": "juan@email.com",
  "password": "password123",
  "direccion": "Calle Principal 123, Santo Domingo"
}
```

> **Nota:** El `roleId` es opcional. Si no se especifica, automáticamente se asigna el rol 2 (Usuario/Cliente) por defecto.

#### Login
```http
POST http://localhost:5100/api/usuario/login
Content-Type: application/json

{
  "correo": "usuario@email.com",
  "password": "password123"
}
```

### 🏷️ Categorías

#### Obtener todas las categorías
```http
GET http://localhost:5100/api/categoria
```

#### Obtener categoría por ID
```http
GET http://localhost:5100/api/categoria/{id}
```

### 👤 Géneros

#### Obtener todos los géneros
```http
GET http://localhost:5100/api/genero
```

#### Obtener género por ID
```http
GET http://localhost:5100/api/genero/{id}
```

### 🛒 Órdenes y Pagos

#### Crear nueva orden completa
```http
POST http://localhost:5100/api/Orden
Content-Type: application/json

{
  "usuarioId": 1,
  "items": [
    {
      "productoId": 1,
      "productoTallaId": 1,
      "cantidad": 2,
      "precio": 25.99
    },
    {
      "productoId": 2,
      "productoTallaId": 3,
      "cantidad": 1,
      "precio": 45.50
    }
  ],
  "pago": {
    "metodoPago": "TarjetaCredito",
    "datosPago": "Visa **** 1234",
    "numeroTransaccion": "TXN123456789"
  },
  "datosEnvio": {
    "nombre": "Juan Pérez",
    "telefono": "+1234567890",
    "direccion": "Calle Principal 123",
    "ciudad": "Ciudad Ejemplo",
    "codigoPostal": "12345",
    "notas": "Entregar en horario de oficina"
  }
}
```

#### Obtener todas las órdenes
```http
GET http://localhost:5100/api/Orden
```

#### Obtener orden por ID (incluye items, pago y envío)
```http
GET http://localhost:5100/api/Orden/{id}
```

#### Obtener órdenes por usuario
```http
GET http://localhost:5100/api/Orden/usuario/{userId}
```

#### Actualizar estado de orden
```http
PUT http://localhost:5100/api/Orden/{id}/estado
Content-Type: application/json

{
  "estado": "Enviado"
}
```

#### Eliminar orden
```http
DELETE http://localhost:5100/api/Orden/{id}
```

---

## 🎯 Interfaces TypeScript para Frontend

### Producto
```typescript
export interface Producto {
    id: number;
    codigo: string;
    nombre: string;
    slug: string;
    descripcion: string;
    precio: number;
    stock: number;
    tags: string[];
    categoriaId: number;
    categoriaNombre: string;
    generoId: number;
    generoNombre: string;
    tallas?: ProductoTalla[]; // Solo en GET por ID
    imagenes?: ProductoImagen[]; // Imágenes del producto
}

export interface ProductoTalla {
    id: number;
    talla: string;
    stock: number;
}

export interface ProductoImagen {
    id: number;
    url: string;
    altText?: string;
    esPrincipal: boolean;
    orden: number;
    createdAt: Date;
    productoId: number;
}

export interface CreateProducto {
    codigo: string;
    nombre: string;
    slug: string;
    descripcion: string;
    precio: number;
    stock: number;
    tags: string[];
    categoriaId: number;
    generoId: number;
}
```

### Usuario y Autenticación
```typescript
export interface CreateUsuario {
    nombre: string;
    telefono: string;
    correo: string;
    password: string;
    direccion: string;
    roleId: number;
}

export interface LoginRequest {
    correo: string;
    password: string;
}

export interface LoginResponse {
    token: string;
    usuario: Usuario;
}

export interface Usuario {
    id: number;
    nombre: string;
    telefono: string;
    correo: string;
    direccion: string;
    roleId: number;
    roleNombre: string;
    createdAt: Date;
}
```

### Categoría
```typescript
export interface Categoria {
    id: number;
    nombre: string;
}
```

### Género
```typescript
export interface Genero {
    id: number;
    nombre: string;
}
```

### Orden y Pagos
```typescript
export interface CreateOrden {
    userId: number;
    items: CreateItem[];
    subtotal: number;
    itebis: number;
    total: number;
    metodoPago: 'efectivo' | 'tarjeta_credito' | 'tarjeta_debito' | 'transferencia';
    datosEnvio: DatosEnvio;
}

export interface CreateItem {
    productoId: number;
    productoTallaId: number;
    cantidad: number;
    precio: number;
}

export interface Orden {
    id: number;
    usuarioId: number;
    usuarioNombre: string;
    numeroOrden: string;
    fechaCreacion: Date;
    total: number;
    estado: string;
    items: Item[];
    pago: Pago;
    datosEnvio: DatosEnvio;
}

export interface Item {
    id: number;
    ordenId: number;
    productoId: number;
    productoNombre: string;
    productoTallaId: number | null;
    talla: string;
    cantidad: number;
    precio: number;
    subtotal: number;
}

export interface Pago {
    id: number;
    metodoPago: string;
    monto: number;
    estado: string;
    fechaPago: Date;
    numeroTransaccion: string | null;
    datosPago: string | null;
    ordenId: number;
}

export interface DatosEnvio {
    id: number;
    nombre: string;
    telefono: string;
    direccion: string;
    ciudad: string;
    codigoPostal: string;
    notas: string | null;
    ordenId: number;
}

export interface CreateOrdenDto {
    usuarioId: number;
    items: CreateItemDto[];
    pago: CreatePagoDto;
    datosEnvio: CreateDatosEnvioDto;
}

export interface CreateItemDto {
    productoId: number;
    productoTallaId: number | null;
    cantidad: number;
    precio: number;
}

export interface CreatePagoDto {
    metodoPago: string;
    datosPago: string | null;
    numeroTransaccion: string | null;
}

export interface CreateDatosEnvioDto {
    nombre: string;
    telefono: string;
    direccion: string;
    ciudad: string;
    codigoPostal: string;
    notas: string | null;
}

export interface ActualizarEstadoDto {
    estado: string;
}
```

---

## 📝 Ejemplos de Respuestas

### Producto Completo (GET /api/producto/1)
```json
{
  "id": 1,
  "codigo": "PROD001",
  "nombre": "Camiseta Deportiva Nike",
  "slug": "camiseta-deportiva-nike",
  "descripcion": "Camiseta de alta calidad para deportes",
  "precio": 29.99,
  "stock": 100,
  "tags": ["deportivo", "camiseta", "nike", "fitness"],
  "categoriaId": 1,
  "categoriaNombre": "Ropa Deportiva",
  "generoId": 1,
  "generoNombre": "Unisex",
  "tallas": [
    {
      "id": 1,
      "talla": "S",
      "stock": 25
    },
    {
      "id": 2,
      "talla": "M",
      "stock": 30
    },
    {
      "id": 3,
      "talla": "L",
      "stock": 20
    },
    {
      "id": 4,
      "talla": "XL",
      "stock": 25
    }
  ]
}
```

### Lista de Productos (GET /api/producto)
```json
[
  {
    "id": 1,
    "codigo": "PROD001",
    "nombre": "Camiseta Deportiva",
    "slug": "camiseta-deportiva-nike",
    "descripcion": "Camiseta de alta calidad",
    "precio": 29.99,
    "stock": 100,
    "tags": ["deportivo", "camiseta", "nike"],
    "categoriaId": 1,
    "categoriaNombre": "Ropa Deportiva",
    "generoId": 1,
    "generoNombre": "Unisex"
  }
]
```

### Response de Login
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "usuario": {
    "id": 1,
    "nombre": "Juan Pérez",
    "telefono": "809-123-4567",
    "correo": "juan@email.com",
    "direccion": "Calle Principal 123",
    "roleId": 2,
    "roleNombre": "Cliente",
    "createdAt": "2024-01-15T10:30:00Z"
  }
}
```

### Response de Registro Exitoso
```json
{
  "message": "Usuario registrado exitosamente."
}
```

### Orden Completa (GET /api/orden/1)
```json
{
  "id": 1,
  "userId": 1,
  "usuarioNombre": "Juan Pérez",
  "subtotal": 104.98,
  "itebis": 18.90,
  "total": 123.88,
  "fecha": "2024-01-15T14:30:00Z",
  "estado": "confirmado",
  "metodoPago": "tarjeta_credito",
  "datosEnvio": {
    "nombre": "Juan Pérez",
    "telefono": "809-123-4567",
    "direccion": "Calle Principal 123",
    "ciudad": "Santo Domingo",
    "codigoPostal": "10100"
  },
  "items": [
    {
      "id": 1,
      "productoId": 1,
      "productoNombre": "Camiseta Deportiva Nike",
      "productoTallaId": 2,
      "talla": "M",
      "cantidad": 2,
      "precio": 29.99,
      "subtotal": 59.98
    },
    {
      "id": 2,
      "productoId": 3,
      "productoNombre": "Zapatillas Running",
      "productoTallaId": 8,
      "talla": "42",
      "cantidad": 1,
      "precio": 45.00,
      "subtotal": 45.00
    }
  ]
}
```

### Response de Orden Creada
```json
{
  "id": 1,
  "message": "Orden creada exitosamente",
  "numeroOrden": "ORD-2024-001",
  "total": 123.88,
  "estado": "pendiente"
}
```

---

## 🔧 Características Técnicas

### Nuevas Funcionalidades
- ✅ **Slug**: URLs amigables para SEO
- ✅ **Tags**: Etiquetas para filtrado y búsqueda
- ✅ **Tallas**: Información completa de tallas disponibles con stock
- ✅ **Imágenes**: Galería de imágenes por producto con orden y imagen principal
- ✅ **Relaciones**: Datos completos de categoría y género
- ✅ **Validaciones**: Validación de tipos de datos y precisión decimal
- ✅ **Órdenes**: Sistema completo de gestión de pedidos
- ✅ **Pagos**: Soporte para múltiples métodos de pago
- ✅ **Estados**: Seguimiento de estado de órdenes
- ✅ **Envíos**: Gestión de datos de envío por orden

### Base de Datos
- **Motor**: SQL Server 2022
- **ORM**: Entity Framework Core 9.0
- **Migraciones**: Automáticas con EF Core
- **Conexión**: Configurada en `appsettings.json`

### Autenticación
- **JWT**: Tokens de autenticación
- **Roles**: Sistema de roles de usuario
  - `roleId: 1` - Admin (Administrador del sistema)
  - `roleId: 2` - Usuario (Cliente/Usuario estándar) 
  - `roleId: 3` - Moderador (Permisos intermedios)
- **Registro**: Asignación automática de rol 2 (Usuario) si no se especifica `roleId`
- **Seguridad**: Passwords hasheados con BCrypt

---

## 🎨 Recomendaciones para Frontend

### Gestión de Estado
- Usar contexto/store para productos, categorías y géneros
- Cachear datos de categorías y géneros (cambian poco)
- Implementar loading states para mejorar UX

### Funcionalidades Sugeridas
- **Búsqueda**: Por nombre, tags, o descripción
- **Filtros**: Por categoría, género, precio, disponibilidad
- **Ordenamiento**: Por precio, nombre, fecha, popularidad
- **Paginación**: Para listas grandes de productos
- **Carrito**: Gestión de productos seleccionados
- **Favoritos**: Lista de productos guardados
- **Validaciones**: Validar email único, passwords seguros, campos requeridos

### URLs Amigables
Usar el campo `slug` para crear URLs SEO-friendly:
```
/productos/camiseta-deportiva-nike
```

### Manejo de Tallas
- Mostrar tallas disponibles solo en la página de detalle
- Indicar stock disponible por talla
- Deshabilitar tallas sin stock

### Gestión de Imágenes
- **Múltiples Imágenes**: Cada producto puede tener varias imágenes
- **Imagen Principal**: Una imagen marcada como principal para miniatura
- **Orden Personalizado**: Las imágenes se ordenan por el campo `orden`
- **Texto Alternativo**: Soporte para accesibilidad con `altText`
- **Galería Automática**: Las imágenes se incluyen automáticamente en todas las consultas de productos
- **Sin CRUD**: Las imágenes se gestionan a nivel de administración, no hay endpoints públicos de creación/edición

#### Estructura de Respuesta
```json
{
  "id": 1,
  "codigo": "CAM001",
  "nombre": "Camiseta Básica",
  "imagenes": [
    {
      "id": 1,
      "url": "https://ejemplo.com/imagen1.jpg",
      "altText": "Camiseta básica vista frontal",
      "esPrincipal": true,
      "orden": 1
    },
    {
      "id": 2,
      "url": "https://ejemplo.com/imagen2.jpg",
      "altText": "Camiseta básica vista posterior",
      "esPrincipal": false,
      "orden": 2
    }
  ]
}
```

### Gestión de Órdenes
- **Carrito Persistente**: Guardar carrito en localStorage
- **Validación de Stock**: Verificar disponibilidad antes de crear orden
- **Estados Visuales**: Mostrar progreso de la orden con iconos
- **Notificaciones**: Confirmar acciones del usuario
- **Cálculos Automáticos**: ITEBIS = 18% del subtotal
- **Métodos de Pago**: Implementar validaciones por tipo de pago

### Flujo de Checkout
1. **Carrito** → Revisar productos y cantidades
2. **Datos de Envío** → Formulario de dirección
3. **Método de Pago** → Selección y validación
4. **Confirmación** → Resumen final antes de procesar
5. **Resultado** → Mostrar número de orden y estado

---

## 🐛 Solución de Problemas

### Errores Comunes
1. **Error de conexión a BD**: Verificar que Docker esté corriendo
2. **Token expirado**: Implementar refresh token o relogin
3. **CORS**: Ya configurado para permitir todos los orígenes
4. **Email duplicado**: El sistema no permite emails duplicados en el registro
5. **Campos requeridos**: Todos los campos del registro son obligatorios

### Logs
Los logs de la aplicación se muestran en la consola durante el desarrollo.

---

## 🚀 Próximos Pasos

### Para el Backend
- [ ] Implementar paginación
- [ ] Agregar búsqueda por texto
- [ ] Sistema de reviews/calificaciones
- [ ] Gestión de inventario automática
- [ ] Notificaciones push
- [ ] Integración con pasarelas de pago (Stripe, PayPal)
- [ ] Sistema de cupones y descuentos
- [ ] Cálculo automático de envío
- [ ] Reportes de ventas

### Para el Frontend
- [ ] Implementar carrito de compras persistente
- [ ] Sistema de checkout completo
- [ ] Perfil de usuario con historial de órdenes
- [ ] Seguimiento de órdenes en tiempo real
- [ ] Panel de administración para gestión de órdenes
- [ ] Sistema de notificaciones
- [ ] Integración con métodos de pago
- [ ] Calculadora de envío
- [ ] Sistema de wishlist/favoritos
- [ ] **Galería de Imágenes**: Implementar carrusel/slideshow para múltiples imágenes
- [ ] **Lazy Loading**: Cargar imágenes bajo demanda para mejor rendimiento
- [ ] **Zoom de Imágenes**: Funcionalidad de zoom en imágenes de producto
- [ ] **Optimización**: Implementar diferentes tamaños de imagen (thumbnail, medium, full)

---

*Última actualización: 21 de septiembre, 2025*