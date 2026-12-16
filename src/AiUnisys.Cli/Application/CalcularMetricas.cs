using AiUnisys.Domain;

namespace AiUnisys.Application;

/// <summary>Las métricas de una categoría. La mediana y la media llevan un decimal.</summary>
public sealed record MetricasDeCategoria(string Categoria, int Tareas, decimal Mediana, decimal Media);

/// <summary>Caso de uso: calcula las métricas de cada categoría del histórico, en orden alfabético.</summary>
public sealed class CalcularMetricas(IAlmacenHistorico almacen)
{
    /// <summary>Devuelve una lista vacía si no hay histórico.</summary>
    public IReadOnlyList<MetricasDeCategoria> Ejecutar() =>
        almacen.Cargar()
            .GroupBy(t => t.Categoria, t => t.Duracion, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.InvariantCulture)
            .Select(g => Calcular(g.Key, g.ToList()))
            .ToList();

    private static MetricasDeCategoria Calcular(string categoria, List<int> duraciones) =>
        new(
            categoria,
            duraciones.Count,
            Metricas.Redondear(Metricas.Mediana(duraciones)),
            Metricas.Redondear(Metricas.Media(duraciones)));
}
