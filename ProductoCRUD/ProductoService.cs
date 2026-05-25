using System.Text.Json;

namespace ProductoCRUD
{
    /// <summary>
    /// Servicio que implementa las operaciones CRUD para Productos.
    /// Persiste los datos en un archivo JSON.
    /// </summary>
    public class ProductoService
    {
        private List<Producto> _productos;
        private readonly string _archivoJson;
        private int _nextId;

        public ProductoService(string archivoJson = "productos.json")
        {
            _archivoJson = archivoJson;
            _productos = CargarDesdeArchivo();
            _nextId = _productos.Count > 0 ? _productos.Max(p => p.Id) + 1 : 1;
        }

        /// <summary>
        /// Crea un nuevo producto y lo guarda en el archivo JSON.
        /// </summary>
        /// <exception cref="ArgumentException">Si nombre o descripción están vacíos,
        /// precio es negativo o cantidad es negativa.</exception>
        public Producto Crear(string nombre, string descripcion, decimal precio, int cantidad)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del producto no puede estar vacío.", nameof(nombre));
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException("La descripción no puede estar vacía.", nameof(descripcion));
            if (precio < 0)
                throw new ArgumentException("El precio no puede ser negativo.", nameof(precio));
            if (cantidad < 0)
                throw new ArgumentException("La cantidad no puede ser negativa.", nameof(cantidad));

            var producto = new Producto
            {
                Id = _nextId++,
                Nombre = nombre.Trim(),
                Descripcion = descripcion.Trim(),
                Precio = precio,
                Cantidad = cantidad
            };

            _productos.Add(producto);
            GuardarEnArchivo();
            return producto;
        }

        /// <summary>
        /// Retorna todos los productos registrados.
        /// </summary>
        public IReadOnlyList<Producto> ObtenerTodos() => _productos.AsReadOnly();

        /// <summary>
        /// Busca un producto por su ID.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Si el producto no existe.</exception>
        public Producto ObtenerPorId(int id)
        {
            var producto = _productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
                throw new KeyNotFoundException($"No existe un producto con ID {id}.");
            return producto;
        }

        /// <summary>
        /// Actualiza los datos de un producto existente.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Si el producto no existe.</exception>
        /// <exception cref="ArgumentException">Si los datos son inválidos.</exception>
        public Producto Actualizar(int id, string nombre, string descripcion, decimal precio, int cantidad)
        {
            var producto = ObtenerPorId(id); // lanza KeyNotFoundException si no existe

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del producto no puede estar vacío.", nameof(nombre));
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException("La descripción no puede estar vacía.", nameof(descripcion));
            if (precio < 0)
                throw new ArgumentException("El precio no puede ser negativo.", nameof(precio));
            if (cantidad < 0)
                throw new ArgumentException("La cantidad no puede ser negativa.", nameof(cantidad));

            producto.Nombre = nombre.Trim();
            producto.Descripcion = descripcion.Trim();
            producto.Precio = precio;
            producto.Cantidad = cantidad;

            GuardarEnArchivo();
            return producto;
        }

        /// <summary>
        /// Elimina un producto por su ID.
        /// </summary>
        /// <exception cref="KeyNotFoundException">Si el producto no existe.</exception>
        public void Eliminar(int id)
        {
            var producto = ObtenerPorId(id); // lanza KeyNotFoundException si no existe
            _productos.Remove(producto);
            GuardarEnArchivo();
        }

        private void GuardarEnArchivo()
        {
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(_productos, opciones);
            File.WriteAllText(_archivoJson, json);
        }

        private List<Producto> CargarDesdeArchivo()
        {
            if (!File.Exists(_archivoJson))
                return new List<Producto>();

            var json = File.ReadAllText(_archivoJson);
            if (string.IsNullOrWhiteSpace(json))
                return new List<Producto>();

            return JsonSerializer.Deserialize<List<Producto>>(json) ?? new List<Producto>();
        }

        /// <summary>
        /// Limpia todos los productos (útil para pruebas).
        /// </summary>
        public void LimpiarTodo()
        {
            _productos.Clear();
            _nextId = 1;
            if (File.Exists(_archivoJson))
                File.Delete(_archivoJson);
        }
    }
}
