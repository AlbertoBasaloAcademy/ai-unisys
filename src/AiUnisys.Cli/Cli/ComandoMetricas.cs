using System.CommandLine;
using System.Globalization;
using AiUnisys.Application;

namespace AiUnisys.Cli;

public static class ComandoMetricas
{
    private const int CodigoCorrecto = 0;
    private const int CodigoError = 1;
    private const string UnDecimal = "0.0";

    public static Command Crear()
    {
        var comando = new Command("metricas", "Da la mediana y la media de la duración de cada categoría.");
        comando.SetAction(_ => Ejecutar());
        return comando;
    }

    private static int Ejecutar()
    {
        try
        {
            var calculo = new CalcularMetricas(new AlmacenJson(AlmacenJson.RutaPorDefecto));
            Presentar(calculo.Ejecutar());
            return CodigoCorrecto;
        }
        catch (ErrorDeComando error)
        {
            Console.Error.WriteLine($"Error: {error.Message}");
            return CodigoError;
        }
    }

    private static void Presentar(IReadOnlyList<MetricasDeCategoria> categorias)
    {
        if (categorias.Count == 0)
        {
            Console.Error.WriteLine("El histórico está vacío.");
            return;
        }

        foreach (var categoria in categorias)
        {
            Console.WriteLine(Linea(categoria));
        }
    }

    private static string Linea(MetricasDeCategoria metricas)
    {
        var tareas = metricas.Tareas == 1 ? "tarea" : "tareas";
        return $"{metricas.Categoria}: {metricas.Tareas} {tareas}, mediana {FormatearConUnDecimal(metricas.Mediana)}, media {FormatearConUnDecimal(metricas.Media)}";
    }

    /// <summary>Un decimal y con punto, igual en cualquier máquina.</summary>
    private static string FormatearConUnDecimal(decimal metrica) => metrica.ToString(UnDecimal, CultureInfo.InvariantCulture);
}
