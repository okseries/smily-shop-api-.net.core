public class Orden
    {
        public int Id { get; set; }
        public string NumeroOrden { get; set; } = null!;
        public decimal Itebis { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = "pendiente"; // pendiente, confirmado, enviado, entregado, cancelado

        // FK
        public int UserId { get; set; }
        public Usuario? Usuario { get; set; }

        // Relaciones
        public ICollection<Item> Items { get; set; } = [];
        public Pago? Pago { get; set; }
        public DatosEnvio? DatosEnvio { get; set; }
    }