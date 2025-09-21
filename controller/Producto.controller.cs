
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class ProductoController : ControllerBase
{
    private readonly IProductoRepository _productoRepository;

    public ProductoController(IProductoRepository productoRepository)
    {
        _productoRepository = productoRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var productos = await _productoRepository.GetAllProductosAsync();
            return Ok(productos);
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
            var producto = await _productoRepository.GetProductoByIdAsync(id);
            if (producto == null)
            {
                return NotFound();
            }
            return Ok(producto);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("categoria/{categoriaid}")]
    public async Task<IActionResult> GetByCategoria(int categoriaid)
    {
        try
        {
            var productos = await _productoRepository.GetAllProductosByCategoriaAsync(categoriaid);
            return Ok(productos);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("genero/{generoid}")]
    public async Task<IActionResult> GetByGenero(int generoid)
    {
        try
        {
            var productos = await _productoRepository.GetAllProductosByGeneroAsync(generoid);
            return Ok(productos);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}