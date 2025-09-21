using Microsoft.AspNetCore.Mvc;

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
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var ordenes = await _ordenRepository.GetAllAsync();
            return Ok(ordenes);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var orden = await _ordenRepository.GetByIdAsync(id);
            if (orden == null)
            {
                return NotFound(new { message = "Orden no encontrada" });
            }
            return Ok(orden);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("usuario/{userId}")]
    public async Task<IActionResult> GetByUserId(int userId)
    {
        try
        {
            var ordenes = await _ordenRepository.GetByUserIdAsync(userId);
            return Ok(ordenes);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrdenDto createOrdenDto)
    {
        try
        {
            var orden = await _ordenRepository.CreateOrdenAsync(createOrdenDto);
            return CreatedAtAction(nameof(GetById), new { id = orden.Id }, new
            {
                id = orden.Id,
                message = "Orden creada exitosamente",
                numeroOrden = orden.NumeroOrden,
                total = orden.Total,
                estado = orden.Estado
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
}