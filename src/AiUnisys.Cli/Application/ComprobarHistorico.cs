using AiUnisys.Domain;

namespace AiUnisys.Application;

/// <summary>Caso de uso: comprueba las tareas de un histórico guardado antes de usarlas.</summary>
public static class ComprobarHistorico
{
    public static bool EsValido(IReadOnlyList<Tarea> tareas) => Historico.SonValidas(tareas);
}
