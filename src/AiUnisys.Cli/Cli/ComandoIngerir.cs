using System.CommandLine;
using AiUnisys.Application;

namespace AiUnisys.Cli;

public static class ComandoIngerir
{
    private const int CodigoCorrecto = 0;
    private const int CodigoError = 1;

    public static Command Crear()
    {
        // La ruta es opcional para la librería: así el comando da su propio error en español.
        var csv = new Argument<string?>("csv")
        {
            Description = "Ruta del CSV del histórico.",
            Arity = ArgumentArity.ZeroOrOne,
        };
        var comando = new Command("ingerir", "Añade al histórico las tareas nuevas de un CSV.") { csv };
        comando.SetAction(resultado => Ejecutar(resultado.GetValue(csv)));
        return comando;
    }

    private static int Ejecutar(string? ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta))
        {
            Console.Error.WriteLine("Error: falta la ruta del CSV. Uso: ingerir <csv>");
            return CodigoError;
        }

        try
        {
            var filas = LectorCsv.Leer(ruta);
            var ingesta = new IngerirHistorico(new AlmacenJson(AlmacenJson.RutaPorDefecto));
            Presentar(ingesta.Ejecutar(filas));
            return CodigoCorrecto;
        }
        catch (ErrorDeComando error)
        {
            Console.Error.WriteLine($"Error: {error.Message}");
            return CodigoError;
        }
    }

    private static void Presentar(ResultadoDeIngesta resultado)
    {
        foreach (var aviso in resultado.Avisos)
        {
            Console.Error.WriteLine($"Aviso, línea {aviso.Linea}: {aviso.Motivo}");
        }

        var nuevas = Contar(resultado.Nuevas, "tarea nueva", "tareas nuevas");
        var yaExistian = Contar(resultado.YaExistian, "ya existía", "ya existían");
        var saltadas = Contar(resultado.Avisos.Count, "fila saltada", "filas saltadas");
        Console.WriteLine($"{nuevas}, {yaExistian}, {saltadas}");
    }

    private static string Contar(int numero, string singular, string plural) =>
        $"{numero} {(numero == 1 ? singular : plural)}";
}
