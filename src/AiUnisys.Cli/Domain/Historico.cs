namespace AiUnisys.Domain;

public enum ResultadoDeAnadir
{
    Nueva,
    YaExistia,
    Repetida,
}

/// <summary>Las tareas terminadas. Decide si una tarea entra según su id.</summary>
public sealed class Historico
{
    private readonly List<Tarea> _tareas;
    private readonly HashSet<string> _idsPrevios;
    private readonly HashSet<string> _idsNuevos = new(StringComparer.Ordinal);

    public Historico(IEnumerable<Tarea> tareas)
    {
        _tareas = [.. tareas];
        _idsPrevios = _tareas.Select(t => t.Id).ToHashSet(StringComparer.Ordinal);
    }

    public IReadOnlyList<Tarea> Tareas => _tareas;

    /// <summary>Indica si todas las tareas cumplen las reglas de negocio y ningún id se repite.</summary>
    public static bool SonValidas(IReadOnlyList<Tarea> tareas)
    {
        var hayNoValidas = tareas.Any(t => t.MotivoNoValida() is not null);
        var hayIdsRepetidos = tareas.DistinctBy(t => t.Id).Count() != tareas.Count;
        return !hayNoValidas && !hayIdsRepetidos;
    }

    /// <summary>Añade la tarea al final si su id es nuevo. Si no, conserva la que ya está.</summary>
    public ResultadoDeAnadir Anadir(Tarea tarea)
    {
        if (_idsPrevios.Contains(tarea.Id))
        {
            return ResultadoDeAnadir.YaExistia;
        }

        if (!_idsNuevos.Add(tarea.Id))
        {
            return ResultadoDeAnadir.Repetida;
        }

        _tareas.Add(tarea);
        return ResultadoDeAnadir.Nueva;
    }
}
