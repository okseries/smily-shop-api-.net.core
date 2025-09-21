using Tienda_Online.DTOs;

public class ProductoDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string[] Tags { get; set; } = [];
        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; } = null!;
        public int GeneroId { get; set; }
        public string GeneroNombre { get; set; } = null!;
        public List<ProductoTallaDto>? Tallas { get; set; }
        public List<ProductoImagenDto>? Imagenes { get; set; }
    }

    public class CreateProductoDto
    {
        public string Codigo { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string[] Tags { get; set; } = [];
        public int CategoriaId { get; set; }
        public int GeneroId { get; set; }
    }