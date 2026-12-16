using System.CommandLine;
using AiUnisys.Cli;

var raiz = new RootCommand("Estima la duración de una tarea a partir del histórico.")
{
    ComandoIngerir.Crear(),
    ComandoMetricas.Crear(),
};

return raiz.Parse(args).Invoke();
