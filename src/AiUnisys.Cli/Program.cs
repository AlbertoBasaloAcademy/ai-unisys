using System.CommandLine;
using System.Text;
using AiUnisys.Cli;

// Las tildes salen bien también si otro programa lee la salida.
Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

var raiz = new RootCommand("Estima la duración de una tarea a partir del histórico.")
{
    ComandoIngerir.Crear(),
    ComandoCategorias.Crear(),
    ComandoMetricas.Crear(),
    ComandoEstimar.Crear(),
};

return raiz.Parse(args).Invoke();
