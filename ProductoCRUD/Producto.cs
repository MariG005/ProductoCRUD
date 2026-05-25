namespace ProductoCRUD
{
    /// <summary>
    /// Representa un producto en el sistema de inventario.
    /// </summary>
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }

        public override string ToString()
        {
            return $"[ID: {Id}] {Nombre} | Precio: ${Precio:F2} | Cantidad: {Cantidad}\n" +
                   $"  Descripción: {Descripcion}";
        }
    }
}
