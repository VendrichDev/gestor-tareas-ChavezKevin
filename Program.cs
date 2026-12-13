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
        Console.WriteLine("Pendiente de implementar.");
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
        Console.WriteLine("Pendiente de implementar.");
    }

    // ===== FUNCIONALIDAD 4: ELIMINAR TAREA =====
    static void EliminarTarea()
    {
        Console.WriteLine("Pendiente de implementar.");
    }
}