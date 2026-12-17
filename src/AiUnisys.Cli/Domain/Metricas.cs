namespace AiUnisys.Domain;

public static class Metricas
{
    private const int DivisorMitad = 2;
    private const double PrimerCuartil = 25;
    private const double SegundoCuartil = 50;
    private const double TercerCuartil = 75;
    private const double PercentilMaximo = 100;
    private const int DecimalesDeMetrica = 1;

    public static double Mediana(IEnumerable<int> duraciones)
    {
        var ordenadas = Ordenar(duraciones);
        var centralSuperior = ordenadas.Count / DivisorMitad;
        if (int.IsOddInteger(ordenadas.Count))
        {
            return ordenadas[centralSuperior];
        }

        var centralInferior = centralSuperior - 1;
        return ((double)ordenadas[centralInferior] + ordenadas[centralSuperior]) / DivisorMitad;
    }

    /// <summary>La mediana redondeada a horas enteras. Si acaba en ,5 redondea hacia arriba.</summary>
    public static int Estimacion(IEnumerable<int> duraciones) =>
        (int)Math.Round(Mediana(duraciones), MidpointRounding.AwayFromZero);

    public static double Media(IEnumerable<int> duraciones) => Ordenar(duraciones).Average();

    /// <summary>Redondea una métrica a un decimal. Un 5 en el segundo decimal redondea hacia arriba.</summary>
    /// <remarks>Usa decimal porque double no guarda exactos valores como 5,35.</remarks>
    public static decimal Redondear(double metrica) =>
        Math.Round((decimal)metrica, DecimalesDeMetrica, MidpointRounding.AwayFromZero);

    /// <summary>Percentil de 0 a 100, con interpolación lineal entre las dos duraciones más cercanas.</summary>
    public static double Percentil(IEnumerable<int> duraciones, double percentil)
    {
        var estaEnRango = percentil is >= 0 and <= PercentilMaximo;
        if (!estaEnRango)
        {
            throw new ArgumentOutOfRangeException(nameof(percentil), percentil, "El percentil debe estar entre 0 y 100.");
        }

        var ordenadas = Ordenar(duraciones);
        var (inferior, superior, fraccion) = CalcularPosicion(ordenadas.Count, percentil);
        return ordenadas[inferior] + (fraccion * (ordenadas[superior] - ordenadas[inferior]));
    }

    public static (double Primero, double Segundo, double Tercero) Cuartiles(IEnumerable<int> duraciones)
    {
        var lista = duraciones.ToList();
        return (Percentil(lista, PrimerCuartil), Percentil(lista, SegundoCuartil), Percentil(lista, TercerCuartil));
    }

    /// <summary>Duraciones de menor a mayor. Sin duraciones no hay métrica: lanza una excepción.</summary>
    private static List<int> Ordenar(IEnumerable<int> duraciones)
    {
        var ordenadas = duraciones.Order().ToList();
        if (ordenadas.Count == 0)
        {
            throw new ArgumentException("No hay duraciones.", nameof(duraciones));
        }

        return ordenadas;
    }

    /// <summary>Índices vecinos a la posición del percentil y distancia de esa posición al inferior.</summary>
    private static (int Inferior, int Superior, double Fraccion) CalcularPosicion(int cantidad, double percentil)
    {
        var ultima = cantidad - 1;
        var posicion = percentil * ultima / PercentilMaximo;
        var inferior = (int)Math.Floor(posicion);
        var superior = (int)Math.Ceiling(posicion);
        return (inferior, superior, posicion - inferior);
    }
}
