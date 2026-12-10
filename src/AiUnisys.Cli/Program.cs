// Ingesta: lee tarea, categoria y duracion del CSV.
var lineas = File.ReadAllLines(args[0]);
var cabecera = lineas[0].Split(',');
var columnaTarea = Array.IndexOf(cabecera, "tarea");
var columnaCategoria = Array.IndexOf(cabecera, "categoria");
var columnaDuracion = Array.IndexOf(cabecera, "duracion");
var tareas = lineas
    .Skip(1)
    .Select(linea => linea.Split(','))
    .Select(campos => (Tarea: campos[columnaTarea], Categoria: campos[columnaCategoria], Duracion: int.Parse(campos[columnaDuracion])))
    .ToList();

// Métricas: mediana de la duración por categoría.
var medianas = tareas
    .GroupBy(t => t.Categoria)
    .ToDictionary(g => g.Key, g => Mediana(g.Select(t => t.Duracion)));
foreach (var (categoria, mediana) in medianas)
{
    Console.WriteLine($"{categoria}: {mediana}");
}

// Estimación: mediana de la categoría pedida, redondeada a horas enteras.
var estimacion = (int)Math.Round(medianas[args[1]], MidpointRounding.AwayFromZero);
Console.WriteLine($"Estimación ({args[1]}): {estimacion}");

static double Mediana(IEnumerable<int> duraciones)
{
    var ordenadas = duraciones.Order().ToList();
    var mitad = ordenadas.Count / 2;
    return ordenadas.Count % 2 == 1 ? ordenadas[mitad] : (ordenadas[mitad - 1] + ordenadas[mitad]) / 2.0;
}
