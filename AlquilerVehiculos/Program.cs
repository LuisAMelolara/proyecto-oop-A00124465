using System.Globalization;
using System.Text;
using Npgsql;

namespace AlquilerVehiculos;

class Program
{
    // Cadena de conexion. Puede cambiarse con la variable de entorno ALQUILER_DB.
    static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("ALQUILER_DB")
        ?? "Host=localhost;Port=5432;Database=alquiler_vehiculos;Username=postgres;Password=Lara1714@";

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        string opcion;

        do
        {
            MostrarMenu();
            opcion = (Console.ReadLine() ?? "").Trim();

            try
            {
                switch (opcion)
                {
                    case "1": ListarVehiculos(); break;
                    case "2": BuscarVehiculos(); break;
                    case "3": ConsultaJoin(); break;
                    case "4": Estadistica(); break;
                    case "5": AgregarVehiculo(); break;
                    case "6": ActualizarVehiculo(); break;
                    case "7": EliminarVehiculo(); break;
                    case "0": Console.WriteLine("\nHasta luego."); break;
                    default: Console.WriteLine("\nOpcion invalida. Elija un numero del 0 al 7."); break;
                }
            }
            catch (PostgresException ex)
            {
                // Errores de PostgreSQL (duplicados, llaves foraneas, CHECK, etc.)
                Console.WriteLine($"\nError de base de datos: {TraducirError(ex)}");
            }
            catch (NpgsqlException ex)
            {
                // Errores de conexion
                Console.WriteLine($"\nNo se pudo conectar a la base de datos: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError inesperado: {ex.Message}");
            }

            if (opcion != "0")
            {
                Console.Write("\nPresione ENTER para continuar...");
                Console.ReadLine();
            }
        } while (opcion != "0");
    }

    static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("=====================================");
        Console.WriteLine("   SISTEMA DE ALQUILER DE VEHICULOS");
        Console.WriteLine("=====================================");
        Console.WriteLine("1. Listar vehiculos");
        Console.WriteLine("2. Buscar vehiculos (marca o categoria)");
        Console.WriteLine("3. Ver alquileres (JOIN)");
        Console.WriteLine("4. Estadistica de ingresos por sucursal");
        Console.WriteLine("5. Agregar vehiculo");
        Console.WriteLine("6. Actualizar vehiculo");
        Console.WriteLine("7. Eliminar vehiculo");
        Console.WriteLine("0. Salir");
        Console.WriteLine("-------------------------------------");
        Console.Write("Opcion: ");
    }

    // ---------------------------------------------------------------
    // OPCIONES DEL MENU
    // ---------------------------------------------------------------

    // 1. Listar registros de la tabla principal
    static void ListarVehiculos()
    {
        Console.WriteLine("\n--- LISTA DE VEHICULOS ---\n");
        MostrarConsulta(@"
            SELECT v.id_vehiculo AS id, v.placa, v.marca, v.modelo, v.anio,
                   v.categoria, v.precio_dia, v.estado, s.nombre AS sucursal
            FROM vehiculos v
            INNER JOIN sucursales s ON s.id_sucursal = v.id_sucursal
            ORDER BY v.id_vehiculo");
    }

    // 2. Buscar con un parametro
    static void BuscarVehiculos()
    {
        Console.WriteLine("\n--- BUSCAR VEHICULOS ---\n");
        string texto = LeerTexto("Marca o categoria a buscar: ", 30);

        MostrarConsulta(@"
            SELECT id_vehiculo AS id, placa, marca, modelo, categoria, precio_dia, estado
            FROM vehiculos
            WHERE marca ILIKE @texto OR categoria ILIKE @texto
            ORDER BY marca, modelo",
            ("texto", "%" + texto + "%"));
    }

    // 3. Consulta con JOIN
    static void ConsultaJoin()
    {
        Console.WriteLine("\n--- ALQUILERES (cliente, vehiculo y sucursal) ---\n");
        MostrarConsulta(@"
            SELECT a.id_alquiler AS id,
                   c.nombre || ' ' || c.apellido AS cliente,
                   v.marca || ' ' || v.modelo AS vehiculo,
                   s.nombre AS sucursal,
                   a.fecha_inicio, a.fecha_fin, a.total, a.estado
            FROM alquileres a
            INNER JOIN clientes c   ON c.id_cliente  = a.id_cliente
            INNER JOIN vehiculos v  ON v.id_vehiculo = a.id_vehiculo
            INNER JOIN sucursales s ON s.id_sucursal = a.id_sucursal
            ORDER BY a.fecha_inicio");
    }

    // 4. Estadistica con COUNT, SUM y AVG + GROUP BY
    static void Estadistica()
    {
        Console.WriteLine("\n--- INGRESOS POR SUCURSAL (sin alquileres cancelados) ---\n");
        MostrarConsulta(@"
            SELECT s.nombre AS sucursal,
                   COUNT(a.id_alquiler) AS alquileres,
                   COALESCE(SUM(a.total), 0) AS ingresos,
                   COALESCE(ROUND(AVG(a.total), 2), 0) AS promedio
            FROM sucursales s
            LEFT JOIN alquileres a
                   ON a.id_sucursal = s.id_sucursal AND a.estado <> 'Cancelado'
            GROUP BY s.nombre
            ORDER BY ingresos DESC");
    }

    // 5. Agregar registro (INSERT)
    static void AgregarVehiculo()
    {
        Console.WriteLine("\n--- AGREGAR VEHICULO ---\n");

        string placa = LeerTexto("Placa: ", 10).ToUpper();
        string marca = LeerTexto("Marca: ", 30);
        string modelo = LeerTexto("Modelo: ", 30);
        int anio = LeerEntero("Anio (2000-2030): ", 2000, 2030);
        string categoria = ElegirCategoria();
        decimal precio = LeerDecimal("Precio por dia: ");

        Console.WriteLine("\nSucursales disponibles:\n");
        MostrarConsulta("SELECT id_sucursal AS id, nombre, ciudad FROM sucursales ORDER BY id_sucursal");
        int idSucursal = LeerEntero("\nID de la sucursal: ", 1, int.MaxValue);

        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(@"
            INSERT INTO vehiculos (placa, marca, modelo, anio, categoria, precio_dia, estado, id_sucursal)
            VALUES (@placa, @marca, @modelo, @anio, @categoria, @precio, 'Disponible', @sucursal)", conn);
        cmd.Parameters.AddWithValue("placa", placa);
        cmd.Parameters.AddWithValue("marca", marca);
        cmd.Parameters.AddWithValue("modelo", modelo);
        cmd.Parameters.AddWithValue("anio", anio);
        cmd.Parameters.AddWithValue("categoria", categoria);
        cmd.Parameters.AddWithValue("precio", precio);
        cmd.Parameters.AddWithValue("sucursal", idSucursal);
        cmd.ExecuteNonQuery();

        Console.WriteLine("\nVehiculo agregado correctamente.");
    }

    // 6. Actualizar registro (UPDATE)
    static void ActualizarVehiculo()
    {
        Console.WriteLine("\n--- ACTUALIZAR VEHICULO ---\n");
        MostrarConsulta("SELECT id_vehiculo AS id, placa, marca, modelo, precio_dia, estado FROM vehiculos ORDER BY id_vehiculo");

        int id = LeerEntero("\nID del vehiculo a actualizar: ", 1, int.MaxValue);
        decimal precio = LeerDecimal("Nuevo precio por dia: ");
        string estado = ElegirEstado();

        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(
            "UPDATE vehiculos SET precio_dia = @precio, estado = @estado WHERE id_vehiculo = @id", conn);
        cmd.Parameters.AddWithValue("precio", precio);
        cmd.Parameters.AddWithValue("estado", estado);
        cmd.Parameters.AddWithValue("id", id);

        int filas = cmd.ExecuteNonQuery();
        Console.WriteLine(filas > 0
            ? "\nVehiculo actualizado correctamente."
            : "\nNo existe un vehiculo con ese ID.");
    }

    // 7. Eliminar registro con confirmacion (DELETE)
    static void EliminarVehiculo()
    {
        Console.WriteLine("\n--- ELIMINAR VEHICULO ---\n");
        MostrarConsulta("SELECT id_vehiculo AS id, placa, marca, modelo, estado FROM vehiculos ORDER BY id_vehiculo");

        int id = LeerEntero("\nID del vehiculo a eliminar: ", 1, int.MaxValue);

        // Verificar que existe antes de pedir confirmacion
        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();

        using (var buscar = new NpgsqlCommand(
            "SELECT marca || ' ' || modelo || ' (' || placa || ')' FROM vehiculos WHERE id_vehiculo = @id", conn))
        {
            buscar.Parameters.AddWithValue("id", id);
            object? nombre = buscar.ExecuteScalar();
            if (nombre == null)
            {
                Console.WriteLine("\nNo existe un vehiculo con ese ID.");
                return;
            }
            Console.Write($"\nSeguro que desea eliminar {nombre}? (S/N): ");
        }

        string respuesta = (Console.ReadLine() ?? "").Trim().ToUpper();
        if (respuesta != "S")
        {
            Console.WriteLine("\nOperacion cancelada.");
            return;
        }

        using var cmd = new NpgsqlCommand("DELETE FROM vehiculos WHERE id_vehiculo = @id", conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.ExecuteNonQuery();
        Console.WriteLine("\nVehiculo eliminado correctamente.");
    }

    // ---------------------------------------------------------------
    // VALIDACION DE ENTRADA
    // ---------------------------------------------------------------

    static string LeerTexto(string mensaje, int maxLargo)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = (Console.ReadLine() ?? "").Trim();

            if (texto.Length == 0)
                Console.WriteLine("  El campo no puede estar vacio.");
            else if (texto.Length > maxLargo)
                Console.WriteLine($"  Maximo {maxLargo} caracteres.");
            else
                return texto;
        }
    }

    static int LeerEntero(string mensaje, int min, int max)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = (Console.ReadLine() ?? "").Trim();

            if (!int.TryParse(texto, out int valor))
                Console.WriteLine("  Debe ingresar un numero entero valido.");
            else if (valor < min || valor > max)
                Console.WriteLine($"  El valor debe estar entre {min} y {max}.");
            else
                return valor;
        }
    }

    static decimal LeerDecimal(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string texto = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

            if (!decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valor))
                Console.WriteLine("  Debe ingresar un numero valido (ej. 45.50).");
            else if (valor <= 0)
                Console.WriteLine("  El valor debe ser mayor que cero.");
            else
                return valor;
        }
    }

    static string ElegirCategoria()
    {
        Console.WriteLine("Categoria: 1) Economico  2) Sedan  3) SUV  4) Camioneta");
        int op = LeerEntero("Elija una categoria (1-4): ", 1, 4);
        return op switch { 1 => "Economico", 2 => "Sedan", 3 => "SUV", _ => "Camioneta" };
    }

    static string ElegirEstado()
    {
        Console.WriteLine("Estado: 1) Disponible  2) Alquilado  3) Mantenimiento");
        int op = LeerEntero("Elija un estado (1-3): ", 1, 3);
        return op switch { 1 => "Disponible", 2 => "Alquilado", _ => "Mantenimiento" };
    }

    // ---------------------------------------------------------------
    // UTILIDADES
    // ---------------------------------------------------------------

    // Ejecuta un SELECT con parametros (@nombre) y lo muestra como tabla
    static void MostrarConsulta(string sql, params (string nombre, object valor)[] parametros)
    {
        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        foreach (var (nombre, valor) in parametros)
            cmd.Parameters.AddWithValue(nombre, valor);

        using var reader = cmd.ExecuteReader();

        var columnas = new List<string>();
        for (int i = 0; i < reader.FieldCount; i++)
            columnas.Add(reader.GetName(i));

        var filas = new List<string[]>();
        while (reader.Read())
        {
            var fila = new string[reader.FieldCount];
            for (int i = 0; i < reader.FieldCount; i++)
                fila[i] = reader.IsDBNull(i) ? "-" : Formatear(reader.GetValue(i));
            filas.Add(fila);
        }

        if (filas.Count == 0)
        {
            Console.WriteLine("Sin resultados.");
            return;
        }

        // Ancho de cada columna
        var anchos = columnas.Select(c => c.Length).ToArray();
        foreach (var fila in filas)
            for (int i = 0; i < fila.Length; i++)
                anchos[i] = Math.Max(anchos[i], fila[i].Length);

        Console.WriteLine(string.Join(" | ", columnas.Select((c, i) => c.PadRight(anchos[i]))));
        Console.WriteLine(new string('-', anchos.Sum() + 3 * (anchos.Length - 1)));
        foreach (var fila in filas)
            Console.WriteLine(string.Join(" | ", fila.Select((v, i) => v.PadRight(anchos[i]))));

        Console.WriteLine($"\n{filas.Count} registro(s).");
    }

    static string Formatear(object valor) => valor switch
    {
        DateTime d => d.ToString("yyyy-MM-dd"),
        DateOnly d => d.ToString("yyyy-MM-dd"),
        decimal m => m.ToString("F2", CultureInfo.InvariantCulture),
        _ => Convert.ToString(valor, CultureInfo.InvariantCulture) ?? ""
    };

    // Mensajes amigables para los errores mas comunes de PostgreSQL
    static string TraducirError(PostgresException ex) => ex.SqlState switch
    {
        "23505" => "Ya existe un registro con ese valor unico (por ejemplo, la placa).",
        "23503" => "Operacion no permitida: el registro esta relacionado con otros datos (por ejemplo, tiene alquileres) o la sucursal no existe.",
        "23514" => "Un valor no cumple las reglas de la tabla (CHECK).",
        "23502" => "Falta un campo obligatorio.",
        "3D000" => "La base de datos no existe. Ejecute primero el script .sql.",
        "42P01" => "Las tablas no existen. Ejecute primero el script .sql.",
        _ => ex.MessageText
    };
}
