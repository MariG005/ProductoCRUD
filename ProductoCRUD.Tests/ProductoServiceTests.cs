using Microsoft.VisualStudio.TestTools.UnitTesting;
using ProductoCRUD;

namespace ProductoCRUD.Tests
{
    /// <summary>
    /// Pruebas unitarias para ProductoService.
    /// Cada prueba usa un archivo JSON temporal independiente.
    /// </summary>
    [TestClass]
    public class ProductoServiceTests
    {
        private ProductoService _servicio = null!;
        private string _archivoTemporal = null!;

        // Se ejecuta antes de cada prueba
        [TestInitialize]
        public void Setup()
        {
            _archivoTemporal = Path.Combine(Path.GetTempPath(), $"test_productos_{Guid.NewGuid()}.json");
            _servicio = new ProductoService(_archivoTemporal);
        }

        // Se ejecuta después de cada prueba (limpieza)
        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(_archivoTemporal))
                File.Delete(_archivoTemporal);
        }

        [TestMethod]
        [TestCategory("Crear")]
        public void Crear_ProductoValido_RetornaProductoConId()
        {
            // Arrange
            string nombre = "Laptop Lenovo";
            string descripcion = "Laptop para programación";
            decimal precio = 2500000m;
            int cantidad = 10;

            // Act
            var producto = _servicio.Crear(nombre, descripcion, precio, cantidad);

            // Assert
            Assert.IsNotNull(producto);
            Assert.AreEqual(1, producto.Id);
            Assert.AreEqual(nombre, producto.Nombre);
            Assert.AreEqual(descripcion, producto.Descripcion);
            Assert.AreEqual(precio, producto.Precio);
            Assert.AreEqual(cantidad, producto.Cantidad);
        }

        [TestMethod]
        [TestCategory("Crear")]
        public void Crear_VariosProductos_IdsIncrementales()
        {
            // Arrange & Act
            var p1 = _servicio.Crear("Producto A", "Desc A", 100m, 5);
            var p2 = _servicio.Crear("Producto B", "Desc B", 200m, 3);

            // Assert
            Assert.AreEqual(1, p1.Id);
            Assert.AreEqual(2, p2.Id);
        }

        [TestMethod]
        [TestCategory("Crear")]
        [ExpectedException(typeof(ArgumentException))]
        public void Crear_NombreVacio_LanzaArgumentException()
        {
            // Act (debe lanzar excepción)
            _servicio.Crear("", "Descripción válida", 100m, 5);
        }

        [TestMethod]
        [TestCategory("Crear")]
        [ExpectedException(typeof(ArgumentException))]
        public void Crear_PrecioNegativo_LanzaArgumentException()
        {
            // Act (debe lanzar excepción)
            _servicio.Crear("Producto", "Descripción", -50m, 5);
        }

        [TestMethod]
        [TestCategory("Crear")]
        [ExpectedException(typeof(ArgumentException))]
        public void Crear_CantidadNegativa_LanzaArgumentException()
        {
            // Act (debe lanzar excepción)
            _servicio.Crear("Producto", "Descripción", 100m, -1);
        }

        [TestMethod]
        [TestCategory("Leer")]
        public void ObtenerTodos_SinProductos_RetornaListaVacia()
        {
            // Act
            var lista = _servicio.ObtenerTodos();

            // Assert
            Assert.AreEqual(0, lista.Count);
        }

        [TestMethod]
        [TestCategory("Leer")]
        public void ObtenerTodos_ConProductos_RetornaTodos()
        {
            // Arrange
            _servicio.Crear("P1", "D1", 100m, 1);
            _servicio.Crear("P2", "D2", 200m, 2);
            _servicio.Crear("P3", "D3", 300m, 3);

            // Act
            var lista = _servicio.ObtenerTodos();

            // Assert
            Assert.AreEqual(3, lista.Count);
        }

        [TestMethod]
        [TestCategory("Leer")]
        public void ObtenerPorId_IdExistente_RetornaProducto()
        {
            // Arrange
            _servicio.Crear("Mouse Gamer", "Mouse RGB", 150000m, 20);

            // Act
            var producto = _servicio.ObtenerPorId(1);

            // Assert
            Assert.IsNotNull(producto);
            Assert.AreEqual("Mouse Gamer", producto.Nombre);
        }

        [TestMethod]
        [TestCategory("Leer")]
        [ExpectedException(typeof(KeyNotFoundException))]
        public void ObtenerPorId_IdInexistente_LanzaKeyNotFoundException()
        {
            // Act (debe lanzar excepción)
            _servicio.ObtenerPorId(999);
        }

        [TestMethod]
        [TestCategory("Actualizar")]
        public void Actualizar_ProductoExistente_ActualizaCorrectamente()
        {
            // Arrange
            _servicio.Crear("Teclado básico", "Teclado membrana", 80000m, 15);

            // Act
            var actualizado = _servicio.Actualizar(1, "Teclado mecánico", "Switches Cherry MX", 250000m, 8);

            // Assert
            Assert.AreEqual("Teclado mecánico", actualizado.Nombre);
            Assert.AreEqual("Switches Cherry MX", actualizado.Descripcion);
            Assert.AreEqual(250000m, actualizado.Precio);
            Assert.AreEqual(8, actualizado.Cantidad);
        }

        [TestMethod]
        [TestCategory("Actualizar")]
        [ExpectedException(typeof(KeyNotFoundException))]
        public void Actualizar_ProductoInexistente_LanzaKeyNotFoundException()
        {
            // Act (debe lanzar excepción)
            _servicio.Actualizar(999, "Nombre", "Descripción", 100m, 1);
        }

        [TestMethod]
        [TestCategory("Actualizar")]
        [ExpectedException(typeof(ArgumentException))]
        public void Actualizar_NombreVacio_LanzaArgumentException()
        {
            // Arrange
            _servicio.Crear("Monitor", "Monitor 24 pulgadas", 900000m, 5);

            // Act (debe lanzar excepción)
            _servicio.Actualizar(1, "", "Monitor Full HD", 900000m, 5);
        }

        [TestMethod]
        [TestCategory("Actualizar")]
        [ExpectedException(typeof(ArgumentException))]
        public void Actualizar_PrecioNegativo_LanzaArgumentException()
        {
            // Arrange
            _servicio.Crear("Monitor", "Monitor 24 pulgadas", 900000m, 5);

            // Act (debe lanzar excepción)
            _servicio.Actualizar(1, "Monitor", "Monitor Full HD", -100m, 5);
        }

        [TestMethod]
        [TestCategory("Eliminar")]
        public void Eliminar_ProductoExistente_EliminaCorrectamente()
        {
            // Arrange
            _servicio.Crear("Audífonos", "Audífonos bluetooth", 120000m, 30);
            Assert.AreEqual(1, _servicio.ObtenerTodos().Count);

            // Act
            _servicio.Eliminar(1);

            // Assert
            Assert.AreEqual(0, _servicio.ObtenerTodos().Count);
        }

        [TestMethod]
        [TestCategory("Eliminar")]
        [ExpectedException(typeof(KeyNotFoundException))]
        public void Eliminar_ProductoInexistente_LanzaKeyNotFoundException()
        {
            // Act (debe lanzar excepción)
            _servicio.Eliminar(999);
        }

        [TestMethod]
        [TestCategory("Eliminar")]
        public void Eliminar_UnoDeTres_ListaConDosProdutos()
        {
            // Arrange
            _servicio.Crear("P1", "D1", 10m, 1);
            _servicio.Crear("P2", "D2", 20m, 2);
            _servicio.Crear("P3", "D3", 30m, 3);

            // Act
            _servicio.Eliminar(2);

            // Assert
            var lista = _servicio.ObtenerTodos();
            Assert.AreEqual(2, lista.Count);
            Assert.IsFalse(lista.Any(p => p.Id == 2));
        }

        [TestMethod]
        [TestCategory("Persistencia")]
        public void Persistencia_CrearYRecargar_DatosCoinciden()
        {
            // Arrange: crear producto con el servicio actual
            _servicio.Crear("SSD Samsung", "SSD 1TB NVMe", 450000m, 12);

            // Act: crear un nuevo servicio que lee del mismo archivo
            var servicioNuevo = new ProductoService(_archivoTemporal);
            var lista = servicioNuevo.ObtenerTodos();

            // Assert
            Assert.AreEqual(1, lista.Count);
            Assert.AreEqual("SSD Samsung", lista[0].Nombre);
            Assert.AreEqual(450000m, lista[0].Precio);
        }
    }
}
