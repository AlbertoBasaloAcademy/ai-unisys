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
    public static bool SonValidas(IReadOnlyList<Tarea> tareas) => MotivoNoValidas(tareas) is null;

    /// <summary>La primera tarea que no cumple las reglas, por su posición desde 1, y el motivo. Null si todas las cumplen.</summary>
    public static string? MotivoNoValidas(IReadOnlyList<Tarea> tareas)
    {
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (indice, tarea) in tareas.Index())
        {
            var motivo = tarea.MotivoNoValida();
            motivo ??= ids.Add(tarea.Id) ? null : $"el id \"{tarea.Id}\" está repetido";
            if (motivo is not null)
            {
                return $"tarea {indice + 1}: {motivo}";
            }
        }

        return null;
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
