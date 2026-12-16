using AiUnisys.Domain;

namespace AiUnisys.Tests.Domain;

public class MetricasTests
{
    private const int Decimales = 10;

    [Theory]
    [InlineData(new[] { 3 }, 3)]
    [InlineData(new[] { 9, 3, 4 }, 4)]
    [InlineData(new[] { 5, 8 }, 6.5)]
    [InlineData(new[] { 10, 2, 4, 4 }, 4)]
    public void Mediana_DuracionesDesordenadas_DaElValorCentral(int[] duraciones, double esperada)
    {
        var mediana = Metricas.Mediana(duraciones);

        Assert.Equal(esperada, mediana, Decimales);
    }

    [Fact]
    public void Mediana_DuracionesMaximas_NoDesborda()
    {
        int[] duraciones = [int.MaxValue, int.MaxValue];

        var mediana = Metricas.Mediana(duraciones);

        Assert.Equal(int.MaxValue, mediana);
    }

    [Theory]
    [InlineData(new[] { 3 }, 3)]
    [InlineData(new[] { 2, 4, 5, 11 }, 5.5)]
    [InlineData(new[] { 4, 4, 4, 5 }, 4.25)]
    public void Media_VariasDuraciones_NoRedondea(int[] duraciones, double esperada)
    {
        var media = Metricas.Media(duraciones);

        Assert.Equal(esperada, media, Decimales);
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(10, 3.9)]
    [InlineData(50, 6.5)]
    [InlineData(100, 9)]
    public void Percentil_DuracionesDesordenadas_InterpolaEntreLasMasCercanas(double percentil, double esperado)
    {
        int[] duraciones = [9, 3, 7, 6];

        var resultado = Metricas.Percentil(duraciones, percentil);

        Assert.Equal(esperado, resultado, Decimales);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(100.1)]
    [InlineData(double.NaN)]
    public void Percentil_FueraDeRango_LanzaExcepcion(double percentil)
    {
        int[] duraciones = [3, 6];

        var error = Assert.Throws<ArgumentOutOfRangeException>(() => Metricas.Percentil(duraciones, percentil));

        Assert.Equal("percentil", error.ParamName);
    }

    [Fact]
    public void Cuartiles_CuatroDuraciones_DaLosPercentiles25_50Y75()
    {
        int[] duraciones = [9, 3, 7, 6];

        var (primero, segundo, tercero) = Metricas.Cuartiles(duraciones);

        Assert.Equal(5.25, primero, Decimales);
        Assert.Equal(6.5, segundo, Decimales);
        Assert.Equal(7.5, tercero, Decimales);
    }

    [Fact]
    public void Mediana_SinDuraciones_LanzaErrorClaro() => ComprobarSinDuraciones(() => Metricas.Mediana([]));

    [Fact]
    public void Media_SinDuraciones_LanzaErrorClaro() => ComprobarSinDuraciones(() => Metricas.Media([]));

    [Fact]
    public void Percentil_SinDuraciones_LanzaErrorClaro() => ComprobarSinDuraciones(() => Metricas.Percentil([], 50));

    [Fact]
    public void Cuartiles_SinDuraciones_LanzaErrorClaro() => ComprobarSinDuraciones(() => Metricas.Cuartiles([]));

    private static void ComprobarSinDuraciones(Action calcular)
    {
        var error = Assert.Throws<ArgumentException>(calcular);

        Assert.Equal("duraciones", error.ParamName);
        Assert.StartsWith("No hay duraciones.", error.Message);
    }
}
