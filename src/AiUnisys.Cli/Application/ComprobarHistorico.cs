using AiUnisys.Domain;

namespace AiUnisys.Application;

/// <summary>Caso de uso: comprueba las tareas de un histórico guardado antes de usarlas.</summary>
public static class ComprobarHistorico
{
    /// <summary>Por qué el histórico no es válido, o null si lo es.</summary>
    public static string? MotivoNoValido(IReadOnlyList<Tarea> tareas) => Historico.MotivoNoValidas(tareas);
}
