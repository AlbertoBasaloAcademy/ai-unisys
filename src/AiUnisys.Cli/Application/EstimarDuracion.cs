using AiUnisys.Domain;

namespace AiUnisys.Application;

/// <summary>La estimación de una categoría, en horas enteras, y el número de tareas en que se basa.</summary>
public sealed record EstimacionDeCategoria(string Categoria, int Tareas, int Estimacion);

/// <summary>La estimación es null si la categoría no tiene tareas. Sin histórico no hay categorías válidas.</summary>
public sealed record ResultadoDeEstimar(EstimacionDeCategoria? Estimacion, IReadOnlyList<string> CategoriasValidas);

/// <summary>Caso de uso: estima la duración de una tarea nueva con las tareas de su categoría.</summary>
public sealed class EstimarDuracion(IAlmacenHistorico almacen)
{
    public ResultadoDeEstimar Ejecutar(string categoria)
    {
        var tareas = almacen.Cargar();
        var pedida = Tarea.NormalizarCategoria(categoria);
        var duraciones = tareas.Where(t => t.Categoria == pedida).Select(t => t.Duracion).ToList();
        var estimacion = duraciones.Count == 0
            ? null
            : new EstimacionDeCategoria(pedida, duraciones.Count, Metricas.Estimacion(duraciones));

        return new ResultadoDeEstimar(estimacion, CategoriasEnOrden(tareas));
    }

    private static List<string> CategoriasEnOrden(IReadOnlyList<Tarea> tareas) =>
        tareas
            .Select(t => t.Categoria)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.InvariantCulture)
            .ToList();
}
