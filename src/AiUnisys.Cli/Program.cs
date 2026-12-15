using AiUnisys.Domain;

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
    .ToDictionary(g => g.Key, g => Metricas.Mediana(g.Select(t => t.Duracion)));
foreach (var (categoria, mediana) in medianas)
{
    Console.WriteLine($"{categoria}: {mediana}");
}

// Estimación: mediana de la categoría pedida, redondeada a horas enteras.
if (args.Length < 2)
{
    Console.Error.WriteLine("Falta la categoría. Uso: <ruta-historico.csv> <categoria>");
    return 1;
}
var categoriaPedida = args[1];
if (!medianas.TryGetValue(categoriaPedida, out var medianaPedida))
{
    Console.Error.WriteLine($"Categoría desconocida: {categoriaPedida}. Válidas: {string.Join(", ", medianas.Keys)}");
    return 1;
}
var estimacion = (int)Math.Round(medianaPedida, MidpointRounding.AwayFromZero);
Console.WriteLine($"Estimación ({categoriaPedida}): {estimacion}");
return 0;
