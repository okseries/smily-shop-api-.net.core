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

#### Crear nueva orden completa (🔒 Requiere autenticación)
```http
POST http://localhost:5100/api/Orden
Authorization: Bearer {jwt_token}
Content-Type: application/json

{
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
  "subtotal": 97.48,
  "itebis": 17.55,
  "total": 115.03,
  "pago": {
    "metodoPago": "tarjeta",
    "monto": 115.03,
    "datosPago": "Visa **** 1234"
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

#### 📱 **Mis Órdenes (Para Usuarios) - 🔒 Requiere autenticación**

#### Obtener todas mis órdenes
```http
GET http://localhost:5100/api/Orden/mis-ordenes
Authorization: Bearer {jwt_token}
```
**Descripción**: Obtiene todas las órdenes del usuario autenticado. El `userId` se extrae automáticamente del token JWT.

**Respuesta**:
```json
{
  "message": "Órdenes obtenidas exitosamente",
  "cantidad": 3,
  "ordenes": [
    {
      "id": 1,
      "numeroOrden": "ORD-2025-09-21-123456789",
      "userId": 42,
      "usuarioNombre": "Juan Pérez",
      "subtotal": 2000.00,
      "itebis": 360.00,
      "total": 2360.00,
      "fecha": "2025-09-21T10:30:00",
      "estado": "pendiente",
      "items": [...],
      "pago": {...},
      "datosEnvio": {...}
    }
  ]
}
```

#### Obtener detalle de mi orden específica
```http
GET http://localhost:5100/api/orden/mi-orden/{id}
```
**Descripción**: Obtiene el detalle completo de una orden específica. Solo se puede acceder si la orden pertenece al usuario autenticado.

#### 💳 **Procesar Pago de Orden (🔒 Requiere autenticación)**

#### Procesar pago
```http
POST http://localhost:5100/api/Orden/{id}/procesar-pago
Authorization: Bearer {jwt_token}
Content-Type: application/json

{
  "metodoPago": "tarjeta",
  "monto": 123.45,
  "datosPago": "{\"numeroTarjeta\":\"**** **** **** 1234\", \"titular\":\"Juan Pérez\"}",
  "numeroTransaccion": "opcional"
}
```
**Descripción**: Procesa el pago de una orden existente con diferentes métodos de pago (tarjeta, PayPal, transferencia, Bizum, efectivo, contra reembolso).

**Métodos de pago soportados**:
- `tarjeta` - Tarjeta de crédito/débito (90% éxito simulado)
- `paypal` - PayPal (95% éxito simulado) 
- `transferencia` - Transferencia bancaria (siempre pendiente)
- `bizum` - Bizum (92% éxito simulado)
- `efectivo` - Pago en efectivo (siempre pendiente)
- `contrareembolso` - Pago contra reembolso (siempre pendiente)

**Respuesta exitosa**:
```json
{
  "message": "Pago procesado exitosamente",
  "pago": {
    "id": 123,
    "metodoPago": "tarjeta",
    "monto": 123.45,
    "estado": "completado",
    "fechaPago": "2025-09-21T14:30:00.000Z",
    "numeroTransaccion": "TXN-20250921-A1B2C3D4",
    "ordenNumero": "ORD-2025-09-21-123456789",
    "exitoTransaccion": true,
    "mensajeResultado": "Pago con tarjeta procesado exitosamente"
  }
}
```

#### Actualizar estado de pago
```http
PUT http://localhost:5100/api/Orden/{id}/pago
Authorization: Bearer {jwt_token}
Content-Type: application/json

{
  "estado": "completado",
  "numeroTransaccion": "TXN-EXTERNAL-123456",
  "motivoFallo": "Solo si estado es 'fallido'",
  "notasAdicionales": "Pago confirmado por webhook"
}
```
**Descripción**: Actualiza el estado de un pago existente. Útil para confirmaciones manuales o notificaciones de webhook.

#### Consultar estado de pago
```http
GET http://localhost:5100/api/Orden/{id}/pago
Authorization: Bearer {jwt_token}
```
**Descripción**: Consulta el estado actual del pago de una orden específica.

**Estados de pago posibles**:
- `pendiente` - Pago registrado pero no procesado
- `procesando` - En proceso de verificación
- `completado` - Pago exitoso y confirmado
- `fallido` - Pago rechazado o con error
- `cancelado` - Pago cancelado por el usuario
- `reembolsado` - Pago devuelto al usuario

> 📖 **Documentación completa de pagos**: Consulta [`guia_pagos_completa.md`](./guia_pagos_completa.md) para información detallada sobre procesamiento de pagos, simuladores, ejemplos de frontend y casos de prueba.

**Respuesta**:
Authorization: Bearer {jwt_token}
```
**Descripción**: Obtiene el detalle completo de una orden específica. Solo se puede acceder si la orden pertenece al usuario autenticado.

**Respuesta**:
```json
{
  "message": "Detalle de orden obtenido exitosamente",
  "orden": {
    "id": 1,
    "numeroOrden": "ORD-2025-09-21-123456789",
    "userId": 42,
    "usuarioNombre": "Juan Pérez",
    "subtotal": 2000.00,
    "itebis": 360.00,
    "total": 2360.00,
    "fecha": "2025-09-21T10:30:00",
    "estado": "pendiente",
    "items": [
      {
        "id": 1,
        "ordenId": 1,
        "productoId": 1,
        "productoNombre": "Bermudas",
        "productoTallaId": 1,
        "talla": "M",
        "precio": 1000.00,
        "cantidad": 2,
        "subtotal": 2000.00
      }
    ],
    "pago": {
      "id": 1,
      "metodoPago": "tarjeta",
      "monto": 2360.00,
      "estado": "completado",
      "fechaPago": "2025-09-21T10:35:00",
      "numeroTransaccion": "TXN123456789"
    },
    "datosEnvio": {
      "id": 1,
      "nombre": "Juan Pérez",
      "telefono": "809-123-4567",
      "direccion": "Calle Principal #123",
      "ciudad": "Santo Domingo",
      "codigoPostal": "10001",
      "notas": "Entregar en horario de oficina"
    }
  }
}
```

#### 🔧 **Endpoints Administrativos - 🔒 Requiere autenticación**

#### Obtener todas las órdenes (Solo usuarios autenticados)
```http
GET http://localhost:5100/api/Orden
Authorization: Bearer {jwt_token}
```
**Nota**: En producción, este endpoint debería restringirse solo a administradores con validación de roles.

#### Obtener orden por ID (🔒 Requiere autenticación)
```http
GET http://localhost:5100/api/Orden/{id}
Authorization: Bearer {jwt_token}
```
**Descripción**: Obtiene una orden específica. **Solo el propietario de la orden puede acceder a ella** (validación automática de pertenencia).

#### Obtener órdenes por usuario (🔒 Requiere autenticación)
```http
GET http://localhost:5100/api/Orden/usuario/{userId}
Authorization: Bearer {jwt_token}
```
**Descripción**: Obtiene órdenes de un usuario específico. **Solo el usuario puede acceder a sus propias órdenes** (validación automática de seguridad).

**Respuesta**:
```json
{
  "message": "Órdenes del usuario obtenidas exitosamente",
  "userId": 42,
  "cantidad": 3,
  "ordenes": [...]
}
```

#### Actualizar estado de orden (Solo admins)
```http
PUT http://localhost:5100/api/Orden/{id}/estado
Content-Type: application/json

{
  "estado": "enviado"
}
```

#### Eliminar orden (Solo admins)
```http
DELETE http://localhost:5100/api/Orden/{id}
```

### 🔐 **Seguridad de Órdenes**

#### ✅ **Endpoints Seguros para Usuarios:**
- `/api/orden/mis-ordenes` - Solo ve sus propias órdenes (filtra automáticamente por userId del token)
- `/api/orden/mi-orden/{id}` - Solo ve órdenes que le pertenecen (validación de pertenencia)
- `/api/orden/{id}` - Solo ve órdenes que le pertenecen (validación de pertenencia)
- `/api/orden/usuario/{userId}` - Solo puede acceder a sus propias órdenes (validación de userId)
- `POST /api/orden` - La orden se asigna automáticamente al usuario del token

#### 🛡️ **Validaciones de Seguridad Implementadas:**
- **Token JWT obligatorio** para TODOS los endpoints de órdenes
- **Filtrado automático por usuario** - Los datos se filtran por el userId extraído del token
- **Validación de pertenencia** - Los usuarios solo ven/acceden a sus propias órdenes
- **UserId del token** - Se extrae del JWT, no del request body ni parámetros
- **Validación de parámetros** - Si un usuario intenta acceder a datos de otro usuario, recibe 403 Forbidden
- **Autenticación robusta** - Validación de token en cada petición

#### 🔒 **Nuevas Protecciones Agregadas:**
- ✅ `GET /api/orden` - Requiere autenticación (TODO: Restringir a solo administradores)
- ✅ `GET /api/orden/{id}` - Valida que la orden pertenezca al usuario autenticado
- ✅ `GET /api/orden/usuario/{userId}` - Valida que el userId coincida con el del token
- ✅ `GET /api/orden/mis-ordenes` - Filtra automáticamente por usuario del token
- ✅ `GET /api/orden/mi-orden/{id}` - Validación doble de pertenencia
- ✅ `POST /api/orden` - UserId asignado automáticamente del token
- **Códigos de error claros**:
  - `401 Unauthorized` - Token inválido o expirado
  - `403 Forbidden` - Intento de acceder a orden ajena
  - `404 Not Found` - Orden no existe

#### 🔑 **Cómo incluir el token JWT:**

**JavaScript/Fetch:**
```javascript
fetch('/api/orden/mis-ordenes', {
  headers: {
    'Authorization': `Bearer ${localStorage.getItem('authToken')}`,
    'Content-Type': 'application/json'
  }
})
```

**Axios:**
```javascript
axios.defaults.headers.common['Authorization'] = `Bearer ${token}`;
```

**cURL:**
```bash
curl -H "Authorization: Bearer your_jwt_token_here" \
     http://localhost:5100/api/orden/mis-ordenes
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
// ==============================================
// 📋 INTERFACES PRINCIPALES DE ORDEN
// ==============================================

/**
 * Interface principal para el detalle completo de una orden
 */
export interface OrdenDetalle {
  id: number;
  numeroOrden: string;
  userId: number;
  usuarioNombre: string;
  itebis: number;
  subtotal: number;
  total: number;
  fecha: string; // ISO 8601 date string
  estado: EstadoOrden;
  items: ItemOrden[];
  pago: PagoDetalle | null;
  datosEnvio: DatosEnvioDetalle | null;
}

/**
 * Interface para crear una nueva orden (usuarioId se obtiene del JWT)
 */
export interface CrearOrden {
  items: CrearItem[];
  subtotal: number;
  itebis: number;
  total: number;
  pago: CrearPago;
  datosEnvio: CrearDatosEnvio;
}

// ==============================================
// 📦 INTERFACES DE ITEMS
// ==============================================

export interface ItemOrden {
  id: number;
  ordenId: number;
  productoId: number;
  productoNombre: string;
  productoTallaId: number | null;
  talla: string | null;
  precio: number;
  cantidad: number;
  subtotal: number;
}

export interface CrearItem {
  productoId: number;
  productoTallaId?: number;
  precio: number;
  cantidad: number;
}

// ==============================================
// 💳 INTERFACES DE PAGO
// ==============================================

export interface PagoDetalle {
  id: number;
  metodoPago: MetodoPago;
  monto: number;
  estado: EstadoPago;
  fechaPago: string;
  numeroTransaccion: string | null;
}

export interface CrearPago {
  metodoPago: MetodoPago;
  monto: number;
  datosPago?: string;
}

// ==============================================
// 💳 INTERFACES PARA PROCESAMIENTO DE PAGOS
// ==============================================

export interface ProcesarPago {
  metodoPago: MetodoPago;
  monto: number;
  datosPago?: string; // JSON stringificado con datos específicos
  numeroTransaccion?: string; // Opcional, se genera automáticamente
}

export interface ActualizarPago {
  estado: EstadoPago;
  numeroTransaccion?: string;
  motivoFallo?: string; // Solo para estados 'fallido'
  notasAdicionales?: string;
}

export interface RespuestaPago {
  id: number;
  metodoPago: MetodoPago;
  monto: number;
  estado: EstadoPago;
  fechaPago: string; // ISO 8601
  numeroTransaccion?: string;
  ordenNumero: string;
  exitoTransaccion: boolean;
  mensajeResultado: string;
}

// Interfaces específicas por método de pago
export interface DatosTarjeta {
  numeroTarjeta: string; // Últimos 4 dígitos o enmascarado
  titular: string;
  fechaExpiracion?: string; // MM/YY
}

export interface DatosPayPal {
  email: string;
  paypalOrderId?: string;
  descripcion?: string;
}

export interface DatosBizum {
  telefono: string;
  concepto?: string;
}

// ==============================================
// 🚚 INTERFACES DE ENVÍO
// ==============================================

export interface DatosEnvioDetalle {
  id: number;
  nombre: string;
  telefono: string;
  direccion: string;
  ciudad: string;
  codigoPostal: string;
  notas: string | null;
}

export interface CrearDatosEnvio {
  nombre: string;
  telefono: string;
  direccion: string;
  ciudad: string;
  codigoPostal: string;
  notas?: string;
}

// ==============================================
// 🔄 INTERFACES DE RESPUESTA API
// ==============================================

/**
 * Respuesta para GET /api/orden/mis-ordenes
 */
export interface RespuestaMisOrdenes {
  message: string;
  cantidad: number;
  ordenes: OrdenDetalle[];
}

/**
 * Respuesta para GET /api/orden/mi-orden/{id}
 */
export interface RespuestaDetalleOrden {
  message: string;
  orden: OrdenDetalle;
}

/**
 * Respuesta para POST /api/orden
 */
export interface RespuestaCrearOrden {
  id: number;
  message: string;
  numeroOrden: string;
  total: number;
  estado: EstadoOrden;
  userId: number;
}

// ==============================================
// 📊 TIPOS Y ENUMS
// ==============================================

export type EstadoOrden = 
  | 'pendiente'
  | 'confirmado'
  | 'procesando'
  | 'enviado'
  | 'entregado'
  | 'cancelado'
  | 'devuelto';

export type MetodoPago = 
  | 'tarjeta'
  | 'efectivo'
  | 'transferencia'
  | 'paypal'
  | 'bizum'
  | 'contrareembolso';

export type EstadoPago = 
  | 'pendiente'
  | 'procesando'
  | 'completado'
  | 'fallido'
  | 'cancelado'
  | 'reembolsado';

// ==============================================
// 🎨 INTERFACES PARA UI
// ==============================================

export interface OrdenResumen {
  id: number;
  numeroOrden: string;
  total: number;
  estado: EstadoOrden;
  fecha: string;
  cantidadItems: number;
}

export interface FiltrosOrden {
  estado?: EstadoOrden;
  fechaDesde?: string;
  fechaHasta?: string;
  montoMinimo?: number;
  montoMaximo?: number;
}

// ==============================================
// 🛠️ UTILIDADES
// ==============================================

export interface ErrorAPI {
  error: string;
  message?: string;
  code?: string;
}

export interface EstadoCarga<T> {
  datos: T | null;
  cargando: boolean;
  error: string | null;
}

// ==============================================
// 📝 CONSTANTES Y LABELS
// ==============================================

export const LABELS_ESTADO_ORDEN: Record<EstadoOrden, string> = {
  pendiente: 'Pendiente',
  confirmado: 'Confirmado',
  procesando: 'Procesando',
  enviado: 'Enviado',
  entregado: 'Entregado',
  cancelado: 'Cancelado',
  devuelto: 'Devuelto',
};

export const LABELS_METODO_PAGO: Record<MetodoPago, string> = {
  tarjeta: 'Tarjeta de Crédito/Débito',
  efectivo: 'Efectivo',
  transferencia: 'Transferencia Bancaria',
  paypal: 'PayPal',
  bizum: 'Bizum',
  contrareembolso: 'Contraembolso',
};

export const LABELS_ESTADO_PAGO: Record<EstadoPago, string> = {
  pendiente: 'Pendiente',
  procesando: 'Procesando',
  completado: 'Completado',
  fallido: 'Fallido',
  cancelado: 'Cancelado',
  reembolsado: 'Reembolsado',
};

export const ICONOS_METODO_PAGO: Record<MetodoPago, string> = {
  tarjeta: '💳',
  paypal: '🅿️',
  transferencia: '🏦',
  efectivo: '💰',
  contrareembolso: '📦',
  bizum: '📱',
};

export const COLORES_ESTADO: Record<EstadoOrden, string> = {
  pendiente: '#fbbf24',      // amarillo
  confirmado: '#3b82f6',     // azul
  procesando: '#8b5cf6',     // púrpura
  enviado: '#06b6d4',        // cyan
  entregado: '#10b981',      // verde
  cancelado: '#ef4444',      // rojo
  devuelto: '#f97316',       // naranja
};
```

### 🎯 **Ejemplo de Uso en Frontend**

```typescript
// Hook personalizado para procesar pagos
function useProcesarPago() {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const procesarPago = async (
    ordenId: number, 
    datosPago: ProcesarPago
  ): Promise<RespuestaPago | null> => {
    setLoading(true);
    setError(null);

    try {
      const token = localStorage.getItem('authToken');
      const response = await fetch(`/api/orden/${ordenId}/procesar-pago`, {
        method: 'POST',
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(datosPago)
      });

      const data = await response.json();

      if (!response.ok) {
        throw new Error(data.error || 'Error al procesar el pago');
      }

      return data.pago;
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error desconocido');
      return null;
    } finally {
      setLoading(false);
    }
  };

  return { procesarPago, loading, error };
}

// Ejemplo de uso del hook
function ComponentePago({ orden }: { orden: OrdenDetalle }) {
  const { procesarPago, loading, error } = useProcesarPago();

  const manejarPagoTarjeta = async () => {
    const datosPago: ProcesarPago = {
      metodoPago: 'tarjeta',
      monto: orden.total,
      datosPago: JSON.stringify({
        numeroTarjeta: '**** **** **** 1234',
        titular: 'Juan Pérez'
      })
    };

    const resultado = await procesarPago(orden.id, datosPago);
    
    if (resultado?.exitoTransaccion) {
      console.log('✅ Pago exitoso:', resultado.numeroTransaccion);
      // Redirigir a página de confirmación
    } else {
      console.log('❌ Pago fallido:', resultado?.mensajeResultado);
      // Mostrar error y permitir reintento
    }
  };

  return (
    <div>
      <h3>💳 Procesar Pago - ${orden.total.toFixed(2)}</h3>
      <button onClick={manejarPagoTarjeta} disabled={loading}>
        {loading ? '⏳ Procesando...' : '💳 Pagar con Tarjeta'}
      </button>
      {error && <p className="error">❌ {error}</p>}
    </div>
  );
}
```

### 🎯 **Ejemplo de Uso en Frontend**

```typescript
// Hook personalizado para órdenes del usuario
function useUserOrders() {
  const [ordenes, setOrdenes] = useState<OrdenDetalle[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const cargarOrdenes = async () => {
    setLoading(true);
    setError(null);
    
    try {
      const token = localStorage.getItem('authToken');
      const response = await fetch('/api/orden/mis-ordenes', {
        headers: {
          'Authorization': `Bearer ${token}`,
          'Content-Type': 'application/json'
        }
      });

      if (!response.ok) {
        throw new Error('Error al cargar órdenes');
      }

      const data: RespuestaMisOrdenes = await response.json();
      setOrdenes(data.ordenes);
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    cargarOrdenes();
  }, []);

  return { ordenes, loading, error, recargar: cargarOrdenes };
}

// Hook para detalle de orden específica
function useOrderDetail(ordenId: number) {
  const [orden, setOrden] = useState<OrdenDetalle | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!ordenId) return;

    const cargarOrden = async () => {
      setLoading(true);
      setError(null);
      
      try {
        const token = localStorage.getItem('authToken');
        const response = await fetch(`/api/orden/mi-orden/${ordenId}`, {
          headers: {
            'Authorization': `Bearer ${token}`,
            'Content-Type': 'application/json'
          }
        });

        if (!response.ok) {
          if (response.status === 403) {
            throw new Error('No tienes permiso para ver esta orden');
          }
          throw new Error('Error al cargar orden');
        }

        const data: RespuestaDetalleOrden = await response.json();
        setOrden(data.orden);
      } catch (err) {
        setError(err.message);
      } finally {
        setLoading(false);
      }
    };

    cargarOrden();
  }, [ordenId]);

  return { orden, loading, error };
}
```

---

---

## 🔐 **Guía de Seguridad para Órdenes**

### 🎯 **Flujo de Autenticación y Órdenes**

1. **Usuario se registra/login** → Recibe token JWT con su `userId`
2. **Frontend guarda el token** → En localStorage, sessionStorage, etc.
3. **Usuario hace petición** → Envía token en header `Authorization: Bearer {token}`
4. **API valida token** → Extrae `userId` del token JWT automáticamente
5. **API filtra datos** → **SOLO retorna/modifica datos del usuario autenticado**
6. **Respuesta segura** → Usuario solo ve sus propios datos

### 🔍 **Filtrado Automático por Usuario**

Todos los endpoints de órdenes ahora **filtran automáticamente** los datos por el usuario autenticado:

#### Ejemplo de Seguridad:
```javascript
// ❌ ANTES: El usuario podía intentar ver órdenes de otros
GET /api/orden/usuario/999  // Podía ver órdenes del usuario 999

// ✅ AHORA: Solo ve sus propias órdenes
GET /api/orden/usuario/999  
// Si el token es del usuario 42, recibirá 403 Forbidden
// Solo funcionará si userId=42 (mismo del token)

// ✅ RECOMENDADO: Usar endpoints seguros
GET /api/orden/mis-ordenes  // Automáticamente filtra por usuario del token
```

#### Proceso Interno de Seguridad:
1. **Token recibido** → `Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...`
2. **Token decodificado** → Extrae `userId: 42`
3. **Validación de pertenencia** → Si petición es para usuario 999, retorna 403
4. **Filtrado automático** → Solo retorna órdenes donde `orden.userId == 42`
5. **Respuesta segura** → Usuario solo ve sus propios datos

### ⚠️ **Importantes Consideraciones de Seguridad**

#### ✅ **Lo que SÍ es posible:**
- ✅ Usuarios autenticados pueden crear órdenes
- ✅ Usuarios solo ven sus propias órdenes
- ✅ Token JWT válido requerido para todos los endpoints de usuario
- ✅ Validación automática de permisos
- ✅ Órdenes se asignan automáticamente al usuario del token

#### ❌ **Lo que NO es posible:**
- ❌ Crear órdenes sin autenticación
- ❌ Ver órdenes de otros usuarios
- ❌ Manipular el `userId` desde el frontend
- ❌ Acceder con tokens expirados o inválidos

### 🛡️ **Códigos de Error HTTP**

| Código | Descripción | Cuándo ocurre |
|--------|-------------|---------------|
| `200` | Éxito | Operación realizada correctamente |
| `201` | Creado | Orden creada exitosamente |
| `400` | Bad Request | Datos inválidos en la petición |
| `401` | Unauthorized | Token JWT inválido, expirado o faltante |
| `403` | Forbidden | Token válido pero intenta acceder a orden ajena |
| `404` | Not Found | Orden no existe |
| `500` | Server Error | Error interno del servidor |

### 🔑 **Ejemplos de Autenticación**

#### JavaScript/Fetch:
```javascript
const token = localStorage.getItem('authToken');

// Obtener mis órdenes
const response = await fetch('/api/orden/mis-ordenes', {
  headers: {
    'Authorization': `Bearer ${token}`,
    'Content-Type': 'application/json'
  }
});

// Crear nueva orden
const nuevaOrden = await fetch('/api/orden', {
  method: 'POST',
  headers: {
    'Authorization': `Bearer ${token}`,
    'Content-Type': 'application/json'
  },
  body: JSON.stringify({
    // No incluir userId - se obtiene automáticamente del token
    items: [...],
    subtotal: 100.00,
    // ...resto de datos
  })
});
```

#### Axios con Interceptor:
```javascript
// Configurar axios para incluir token automáticamente
axios.interceptors.request.use((config) => {
  const token = localStorage.getItem('authToken');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Usar axios normalmente
const misOrdenes = await axios.get('/api/orden/mis-ordenes');
const detalleOrden = await axios.get(`/api/orden/mi-orden/${ordenId}`);
```

#### cURL:
```bash
# Obtener mis órdenes
curl -H "Authorization: Bearer your_jwt_token_here" \
     http://localhost:5100/api/orden/mis-ordenes

# Crear nueva orden
curl -X POST \
     -H "Authorization: Bearer your_jwt_token_here" \
     -H "Content-Type: application/json" \
     -d '{"items":[...], "subtotal":100.00, ...}' \
     http://localhost:5100/api/orden
```

### 🎯 **Mejores Prácticas para Frontend**

1. **Almacenar token seguro**: Usar httpOnly cookies si es posible
2. **Manejar expiración**: Renovar token antes de que expire
3. **Logout al 401**: Redirigir a login si token es inválido
4. **No enviar userId**: Dejar que el backend lo extraiga del token
5. **Validar respuestas**: Siempre verificar códigos de estado HTTP
6. **Loading states**: Mostrar indicadores de carga durante peticiones
7. **Error handling**: Manejar errores de red y del servidor graciosamente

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