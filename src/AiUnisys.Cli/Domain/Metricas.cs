namespace AiUnisys.Domain;

public static class Metricas
{
    private const int DivisorMitad = 2;

    public static double Mediana(IEnumerable<int> duraciones)
    {
        var ordenadas = duraciones.Order().ToList();
        var centralSuperior = ordenadas.Count / DivisorMitad;
        if (int.IsOddInteger(ordenadas.Count))
        {
            return ordenadas[centralSuperior];
        }

        var centralInferior = centralSuperior - 1;
        return (ordenadas[centralInferior] + ordenadas[centralSuperior]) / (double)DivisorMitad;
    }
}
