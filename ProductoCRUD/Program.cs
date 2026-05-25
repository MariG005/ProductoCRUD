using ProductoCRUD;

class Program
{
    private static readonly ProductoService servicio = new ProductoService("productos.json");

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        bool continuar = true;

        while (continuar)
        {
            MostrarMenu();
            string opcion = Console.ReadLine()?.Trim() ?? "";

            switch (opcion)
            {
                case "1": CrearProducto(); break;
                case "2": ListarProductos(); break;
                case "3": BuscarProducto(); break;
                case "4": ActualizarProducto(); break;
                case "5": EliminarProducto(); break;
                case "0":
                    continuar = false;
                    Console.WriteLine("\n¡Hasta luego!");
                    break;
                default:
                    Console.WriteLine("\n⚠  Opción no válida. Intente de nuevo.");
                    Pausa();
                    break;
            }
        }
    }

    // ──────────────────────────────────────
    //  MENÚ
    // ──────────────────────────────────────

    static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("╔══════════════════════════════════════╗");
        Console.WriteLine("║     SISTEMA DE GESTIÓN DE PRODUCTOS  ║");
        Console.WriteLine("╠══════════════════════════════════════╣");
        Console.WriteLine("║  1. Crear producto                   ║");
        Console.WriteLine("║  2. Listar todos los productos       ║");
        Console.WriteLine("║  3. Buscar producto por ID           ║");
        Console.WriteLine("║  4. Actualizar producto              ║");
        Console.WriteLine("║  5. Eliminar producto                ║");
        Console.WriteLine("║  0. Salir                            ║");
        Console.WriteLine("╚══════════════════════════════════════╝");
        Console.Write("  Seleccione una opción: ");
    }

    // ──────────────────────────────────────
    //  CREAR
    // ──────────────────────────────────────

    static void CrearProducto()
    {
        Console.Clear();
        Console.WriteLine("═══ CREAR NUEVO PRODUCTO ═══\n");

        string nombre = LeerTexto("Nombre del producto: ");
        string descripcion = LeerTexto("Descripción: ");
        decimal precio = LeerDecimal("Precio: ");
        int cantidad = LeerEntero("Cantidad disponible: ");

        try
        {
            var producto = servicio.Crear(nombre, descripcion, precio, cantidad);
            Console.WriteLine($"\n✔ Producto creado exitosamente.\n{producto}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\n✖ Error: {ex.Message}");
        }

        Pausa();
    }

    // ──────────────────────────────────────
    //  LISTAR
    // ──────────────────────────────────────

    static void ListarProductos()
    {
        Console.Clear();
        Console.WriteLine("═══ LISTA DE PRODUCTOS ═══\n");

        var productos = servicio.ObtenerTodos();
        if (productos.Count == 0)
        {
            Console.WriteLine("No hay productos registrados.");
        }
        else
        {
            foreach (var p in productos)
            {
                Console.WriteLine(p);
                Console.WriteLine(new string('-', 45));
            }
            Console.WriteLine($"\nTotal: {productos.Count} producto(s).");
        }

        Pausa();
    }

    // ──────────────────────────────────────
    //  BUSCAR
    // ──────────────────────────────────────

    static void BuscarProducto()
    {
        Console.Clear();
        Console.WriteLine("═══ BUSCAR PRODUCTO POR ID ═══\n");
        int id = LeerEntero("Ingrese el ID del producto: ");

        try
        {
            var producto = servicio.ObtenerPorId(id);
            Console.WriteLine($"\n✔ Producto encontrado:\n{producto}");
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine($"\n✖ {ex.Message}");
        }

        Pausa();
    }

    // ──────────────────────────────────────
    //  ACTUALIZAR
    // ──────────────────────────────────────

    static void ActualizarProducto()
    {
        Console.Clear();
        Console.WriteLine("═══ ACTUALIZAR PRODUCTO ═══\n");
        int id = LeerEntero("ID del producto a actualizar: ");

        try
        {
            // Mostrar datos actuales
            var actual = servicio.ObtenerPorId(id);
            Console.WriteLine($"\nDatos actuales:\n{actual}\n");
            Console.WriteLine("Ingrese los nuevos datos (deje en blanco para mantener):\n");

            string nombre = LeerTextoOpcional($"Nuevo nombre [{actual.Nombre}]: ", actual.Nombre);
            string descripcion = LeerTextoOpcional($"Nueva descripción [{actual.Descripcion}]: ", actual.Descripcion);
            decimal precio = LeerDecimalOpcional($"Nuevo precio [{actual.Precio:F2}]: ", actual.Precio);
            int cantidad = LeerEnteroOpcional($"Nueva cantidad [{actual.Cantidad}]: ", actual.Cantidad);

            var actualizado = servicio.Actualizar(id, nombre, descripcion, precio, cantidad);
            Console.WriteLine($"\n✔ Producto actualizado:\n{actualizado}");
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine($"\n✖ {ex.Message}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\n✖ Error de validación: {ex.Message}");
        }

        Pausa();
    }

    // ──────────────────────────────────────
    //  ELIMINAR
    // ──────────────────────────────────────

    static void EliminarProducto()
    {
        Console.Clear();
        Console.WriteLine("═══ ELIMINAR PRODUCTO ═══\n");
        int id = LeerEntero("ID del producto a eliminar: ");

        try
        {
            var producto = servicio.ObtenerPorId(id);
            Console.WriteLine($"\nProducto a eliminar:\n{producto}");
            Console.Write("\n¿Confirma la eliminación? (s/n): ");
            string confirmacion = Console.ReadLine()?.Trim().ToLower() ?? "n";

            if (confirmacion == "s")
            {
                servicio.Eliminar(id);
                Console.WriteLine("\n✔ Producto eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("\n⚠  Operación cancelada.");
            }
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine($"\n✖ {ex.Message}");
        }

        Pausa();
    }

    // ──────────────────────────────────────
    //  HELPERS DE ENTRADA
    // ──────────────────────────────────────

    static string LeerTexto(string mensaje)
    {
        Console.Write(mensaje);
        return Console.ReadLine()?.Trim() ?? "";
    }

    static string LeerTextoOpcional(string mensaje, string valorDefault)
    {
        Console.Write(mensaje);
        string entrada = Console.ReadLine()?.Trim() ?? "";
        return string.IsNullOrWhiteSpace(entrada) ? valorDefault : entrada;
    }

    static decimal LeerDecimal(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (decimal.TryParse(Console.ReadLine()?.Trim().Replace(",", "."),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out decimal valor))
                return valor;
            Console.WriteLine("  ⚠  Ingrese un número decimal válido.");
        }
    }

    static decimal LeerDecimalOpcional(string mensaje, decimal valorDefault)
    {
        Console.Write(mensaje);
        string entrada = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(entrada)) return valorDefault;
        return decimal.TryParse(entrada.Replace(",", "."),
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out decimal valor)
            ? valor : valorDefault;
    }

    static int LeerEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine()?.Trim(), out int valor))
                return valor;
            Console.WriteLine("  ⚠  Ingrese un número entero válido.");
        }
    }

    static int LeerEnteroOpcional(string mensaje, int valorDefault)
    {
        Console.Write(mensaje);
        string entrada = Console.ReadLine()?.Trim() ?? "";
        return string.IsNullOrWhiteSpace(entrada)
            ? valorDefault
            : int.TryParse(entrada, out int valor) ? valor : valorDefault;
    }

    static void Pausa()
    {
        Console.WriteLine("\nPresione cualquier tecla para continuar...");
        Console.ReadKey();
    }
}
