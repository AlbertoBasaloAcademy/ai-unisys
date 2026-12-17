using System.CommandLine;
using AiUnisys.Application;

namespace AiUnisys.Cli;

public static class ComandoEstimar
{
    private const int CodigoCorrecto = 0;
    private const int CodigoError = 1;

    public static Command Crear()
    {
        // La categoría es opcional para la librería: así el comando da su propio error en español.
        var categoria = new Option<string?>("--categoria")
        {
            Description = "Categoría de la tarea nueva.",
            Arity = ArgumentArity.ZeroOrOne,
        };
        var comando = new Command("estimar", "Estima la duración de una tarea nueva a partir de su categoría.") { categoria };
        comando.SetAction(resultado => Ejecutar(resultado.GetValue(categoria)));
        return comando;
    }

    private static int Ejecutar(string? categoria)
    {
        try
        {
            Console.WriteLine(Linea(Estimar(categoria)));
            return CodigoCorrecto;
        }
        catch (ErrorDeComando error)
        {
            Console.Error.WriteLine($"Error: {error.Message}");
            return CodigoError;
        }
    }

    private static EstimacionDeCategoria Estimar(string? categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria))
        {
            throw new ErrorDeComando("falta la categoría. Uso: estimar --categoria <c>");
        }

        var calculo = new EstimarDuracion(new AlmacenJson(AlmacenJson.RutaPorDefecto));
        var resultado = calculo.Ejecutar(categoria);
        return resultado.Estimacion ?? throw SinEstimacion(categoria.Trim(), resultado.CategoriasValidas);
    }

    private static ErrorDeComando SinEstimacion(string categoria, IReadOnlyList<string> validas)
    {
        var motivo = validas.Count == 0
            ? "el histórico está vacío. Haz antes la ingesta: ingerir <csv>"
            : $"la categoría \"{categoria}\" no tiene tareas en el histórico. Categorías válidas: {string.Join(", ", validas)}";
        return new ErrorDeComando(motivo);
    }

    private static string Linea(EstimacionDeCategoria estimacion)
    {
        var tareas = estimacion.Tareas == 1 ? "tarea" : "tareas";
        return $"{estimacion.Categoria}: {estimacion.Tareas} {tareas}, estimación {estimacion.Estimacion}";
    }
}
