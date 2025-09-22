using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

[Route("api/[controller]")]
[ApiController]
public class OrdenController : ControllerBase
{
    private readonly IOrdenRepository _ordenRepository;

    public OrdenController(IOrdenRepository ordenRepository)
    {
        _ordenRepository = ordenRepository;
    }

    [HttpGet]
    [Authorize] // Solo administradores pueden ver todas las órdenes
    public async Task<IActionResult> GetAll()
    {
        try
        {
            // TODO: Agregar validación de rol de administrador aquí
            // Por ahora, cualquier usuario autenticado puede ver todas las órdenes
            // En producción, esto debería restringirse solo a administradores
            
            var ordenes = await _ordenRepository.GetAllAsync();
            return Ok(new 
            { 
                message = "Todas las órdenes obtenidas exitosamente",
                cantidad = ordenes.Count(),
                ordenes = ordenes 
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    [Authorize] // Requiere autenticación JWT
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            // Obtener el ID del usuario del token JWT
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int authenticatedUserId))
            {
                return Unauthorized(new { message = "Token JWT inválido o usuario no encontrado" });
            }

            var orden = await _ordenRepository.GetByIdAsync(id);
            if (orden == null)
            {
                return NotFound(new { message = "Orden no encontrada" });
            }

            // SEGURIDAD: Verificar que la orden pertenece al usuario autenticado
            if (orden.UserId != authenticatedUserId)
            {
                return Forbid("No tienes permiso para ver esta orden");
            }

            return Ok(new 
            { 
                message = "Orden obtenida exitosamente",
                orden = orden 
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("usuario/{userId}")]
    [Authorize] // Requiere autenticación JWT
    public async Task<IActionResult> GetByUserId(int userId)
    {
        try
        {
            // Obtener el ID del usuario del token JWT
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int authenticatedUserId))
            {
                return Unauthorized(new { message = "Token JWT inválido o usuario no encontrado" });
            }

            // SEGURIDAD: Verificar que el usuario solo pueda acceder a sus propias órdenes
            if (userId != authenticatedUserId)
            {
                return Forbid("No tienes permiso para ver las órdenes de otros usuarios");
            }

            var ordenes = await _ordenRepository.GetByUserIdAsync(userId);
            return Ok(new 
            { 
                message = "Órdenes del usuario obtenidas exitosamente",
                userId = userId,
                cantidad = ordenes.Count(),
                ordenes = ordenes 
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost]
    [Authorize] // Requiere autenticación JWT
    public async Task<IActionResult> Create([FromBody] CreateOrdenDto createOrdenDto)
    {
        try
        {
            // Obtener el ID del usuario del token JWT
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "Token JWT inválido o usuario no encontrado" });
            }

            // Asignar el userId real del token al DTO (ignorar el que viene del frontend)
            createOrdenDto.UserId = userId;

            var orden = await _ordenRepository.CreateOrdenAsync(createOrdenDto);
            return CreatedAtAction(nameof(GetById), new { id = orden.Id }, new
            {
                id = orden.Id,
                message = "Orden creada exitosamente",
                numeroOrden = orden.NumeroOrden,
                total = orden.Total,
                estado = orden.Estado,
                userId = orden.UserId
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id}/estado")]
    public async Task<IActionResult> UpdateEstado(int id, [FromBody] ActualizarEstadoDto actualizarEstadoDto)
    {
        try
        {
            var orden = await _ordenRepository.UpdateEstadoAsync(id, actualizarEstadoDto);
            return Ok(new
            {
                message = "Estado de orden actualizado exitosamente",
                orden = orden
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ===== ENDPOINTS SEGUROS PARA USUARIOS =====
    
    [HttpGet("mis-ordenes")]
    [Authorize] // Solo usuarios autenticados
    public async Task<IActionResult> GetMisOrdenes()
    {
        try
        {
            // Obtener el ID del usuario del token JWT
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "Token JWT inválido o usuario no encontrado" });
            }

            var ordenes = await _ordenRepository.GetByUserIdAsync(userId);
            return Ok(new 
            { 
                message = "Órdenes obtenidas exitosamente",
                cantidad = ordenes.Count(),
                ordenes = ordenes 
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("mi-orden/{id}")]
    [Authorize] // Solo usuarios autenticados
    public async Task<IActionResult> GetMiOrden(int id)
    {
        try
        {
            // Obtener el ID del usuario del token JWT
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new { message = "Token JWT inválido o usuario no encontrado" });
            }

            var orden = await _ordenRepository.GetByIdAsync(id);
            if (orden == null)
            {
                return NotFound(new { message = "Orden no encontrada" });
            }

            // SEGURIDAD: Verificar que la orden pertenece al usuario autenticado
            if (orden.UserId != userId)
            {
                return Forbid("No tienes permiso para ver esta orden");
            }

            return Ok(new 
            { 
                message = "Detalle de orden obtenido exitosamente",
                orden = orden 
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _ordenRepository.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound(new { message = "Orden no encontrada" });
            }
            return Ok(new { message = "Orden eliminada exitosamente" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // ===================================================================
    // ENDPOINTS PARA PROCESAMIENTO DE PAGOS
    // ===================================================================

    [HttpPost("{id}/procesar-pago")]
    [Authorize] // Solo usuarios autenticados
    public async Task<IActionResult> ProcesarPago(int id, [FromBody] ProcesarPagoDto procesarPagoDto)
    {
        try
        {
            // Obtener el ID del usuario del token JWT
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new { error = "Token de usuario inválido" });
            }

            var respuestaPago = await _ordenRepository.ProcesarPagoAsync(id, userId, procesarPagoDto);
            
            var statusCode = respuestaPago.ExitoTransaccion ? 200 : 400;
            
            return StatusCode(statusCode, new
            {
                message = respuestaPago.ExitoTransaccion 
                    ? "Pago procesado exitosamente" 
                    : "Error al procesar el pago",
                pago = respuestaPago
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id}/pago")]
    [Authorize] // Solo usuarios autenticados
    public async Task<IActionResult> ActualizarEstadoPago(int id, [FromBody] ActualizarPagoDto actualizarPagoDto)
    {
        try
        {
            // Obtener el ID del usuario del token JWT
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new { error = "Token de usuario inválido" });
            }

            var respuestaPago = await _ordenRepository.ActualizarEstadoPagoAsync(id, userId, actualizarPagoDto);
            
            return Ok(new
            {
                message = "Estado del pago actualizado exitosamente",
                pago = respuestaPago
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id}/pago")]
    [Authorize] // Solo usuarios autenticados
    public async Task<IActionResult> GetPagoPorOrden(int id)
    {
        try
        {
            // Obtener el ID del usuario del token JWT
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
            {
                return Unauthorized(new { error = "Token de usuario inválido" });
            }

            var pago = await _ordenRepository.GetPagoByOrdenIdAsync(id, userId);
            
            if (pago == null)
            {
                return NotFound(new { message = "No se encontró información de pago para esta orden" });
            }

            return Ok(new
            {
                message = "Información de pago obtenida exitosamente",
                pago = pago
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}