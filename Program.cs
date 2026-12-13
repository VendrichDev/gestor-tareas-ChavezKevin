class Tarea
{
    public string Nombre { get; set; } = "";
    public int Prioridad { get; set; }
    public bool Hecha { get; set; }
}

class Program
{
    // Las tareas viven en memoria (no hay base de datos)
    static readonly List<Tarea> tareas = new();

    static void Main()
    {
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine();
            Console.WriteLine("=== GestorTareas ===");
            Console.WriteLine("1. Agregar tarea");
            Console.WriteLine("2. Listar tareas");
            Console.WriteLine("3. Marcar como hecha");
            Console.WriteLine("4. Eliminar tarea");
            Console.WriteLine("5. Salir");
            Console.Write("Elija una opcion: ");

            switch (Console.ReadLine())
            {
                case "1": AgregarTarea(); break;
                case "2": ListarTareas(); break;
                case "3": MarcarHecha(); break;
                case "4": EliminarTarea(); break;
                case "5": salir = true; break;
                default: Console.WriteLine("Opcion no valida."); break;
            }
        }

        Console.WriteLine("Hasta luego.");
    }

    // ===== FUNCIONALIDAD 1: AGREGAR TAREA =====
static void AgregarTarea()
    {
        Console.Write("Nombre de la tarea: ");
        string nombre = (Console.ReadLine() ?? "").Trim();
        if (nombre == "")
        {
            Console.WriteLine("El nombre no puede estar vacio.");
            return;
        }

        Console.Write("Prioridad (1 a 3): ");
        if (!int.TryParse(Console.ReadLine(), out int prioridad) || prioridad < 1 || prioridad > 3)
        {
            Console.WriteLine("La prioridad debe ser un numero entre 1 y 3.");
            return;
        }

        tareas.Add(new Tarea { Nombre = nombre, Prioridad = prioridad });
        Console.WriteLine($"Tarea agregada: {nombre} (prioridad {prioridad}).");
    }

    // ===== FUNCIONALIDAD 2: LISTAR TAREAS =====
    static void ListarTareas()
    {
        if (tareas.Count == 0)
        {
            Console.WriteLine("No hay tareas registradas.");
            return;
        }

        var ordenadas = tareas
            .Select((tarea, indice) => (Dato: tarea, Numero: indice + 1))
            .OrderBy(x => x.Dato.Prioridad);

        foreach (var fila in ordenadas)
        {
            string estado = fila.Dato.Hecha ? "[x]" : "[ ]";
            Console.WriteLine($"{fila.Numero}. {estado} (P{fila.Dato.Prioridad}) {fila.Dato.Nombre}");
        }
    }

    // ===== FUNCIONALIDAD 3: MARCAR COMO HECHA =====
    static void MarcarHecha()
    {
        if (tareas.Count == 0)
        {
            Console.WriteLine("No hay tareas para marcar.");
            return;
        }

        Console.Write("Numero de la tarea: ");
        if (!int.TryParse(Console.ReadLine(), out int numero) || numero < 1 || numero > tareas.Count)
        {
            Console.WriteLine("Numero de tarea no valido.");
            return;
        }

        var tarea = tareas[numero - 1];
        if (tarea.Hecha)
        {
            Console.WriteLine("Esa tarea ya estaba marcada como hecha.");
            return;
        }

        tarea.Hecha = true;
        Console.WriteLine($"Tarea marcada como hecha: {tarea.Nombre}");
    }
    // ===== FUNCIONALIDAD 4: ELIMINAR TAREA =====
    static void EliminarTarea()
    {
        if (tareas.Count == 0)
        {
            Console.WriteLine("No hay tareas para eliminar.");
            return;
        }

        Console.Write("Numero de la tarea a eliminar: ");
        if (!int.TryParse(Console.ReadLine(), out int numero) || numero < 1 || numero > tareas.Count)
        {
            Console.WriteLine("Numero de tarea no valido.");
            return;
        }

        var tarea = tareas[numero - 1];
        tareas.RemoveAt(numero - 1);
        Console.WriteLine($"Tarea eliminada: {tarea.Nombre}");
    }
}