using System.Globalization;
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
        // Act
        var mediana = Metricas.Mediana(duraciones);

        // Assert
        Assert.Equal(esperada, mediana, Decimales);
    }

    [Fact]
    public void Mediana_DuracionesMaximas_NoDesborda()
    {
        // Arrange
        int[] duraciones = [int.MaxValue, int.MaxValue];

        // Act
        var mediana = Metricas.Mediana(duraciones);

        // Assert
        Assert.Equal(int.MaxValue, mediana);
    }

    [Theory]
    [InlineData(new[] { 3 }, 3)]
    [InlineData(new[] { 2, 4, 5, 11 }, 5.5)]
    [InlineData(new[] { 4, 4, 4, 5 }, 4.25)]
    public void Media_VariasDuraciones_NoRedondea(int[] duraciones, double esperada)
    {
        // Act
        var media = Metricas.Media(duraciones);

        // Assert
        Assert.Equal(esperada, media, Decimales);
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(10, 3.9)]
    [InlineData(50, 6.5)]
    [InlineData(100, 9)]
    public void Percentil_DuracionesDesordenadas_InterpolaEntreLasMasCercanas(double percentil, double esperado)
    {
        // Arrange
        int[] duraciones = [9, 3, 7, 6];

        // Act
        var resultado = Metricas.Percentil(duraciones, percentil);

        // Assert
        Assert.Equal(esperado, resultado, Decimales);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(100.1)]
    [InlineData(double.NaN)]
    public void Percentil_FueraDeRango_LanzaExcepcion(double percentil)
    {
        // Arrange
        int[] duraciones = [3, 6];

        // Act
        var error = Record.Exception(() => Metricas.Percentil(duraciones, percentil));

        // Assert
        var errorDeRango = Assert.IsType<ArgumentOutOfRangeException>(error);
        Assert.Equal("percentil", errorDeRango.ParamName);
    }

    [Fact]
    public void Cuartiles_CuatroDuraciones_DaLosPercentiles25_50Y75()
    {
        // Arrange
        int[] duraciones = [9, 3, 7, 6];

        // Act
        var (primero, segundo, tercero) = Metricas.Cuartiles(duraciones);

        // Assert
        Assert.Equal(5.25, primero, Decimales);
        Assert.Equal(6.5, segundo, Decimales);
        Assert.Equal(7.5, tercero, Decimales);
    }

    [Fact]
    public void Mediana_SinDuraciones_LanzaErrorClaro()
    {
        // Arrange
        int[] duraciones = [];

        // Act
        var error = Record.Exception(() => Metricas.Mediana(duraciones));

        // Assert
        AssertSinDuraciones(error);
    }

    [Fact]
    public void Media_SinDuraciones_LanzaErrorClaro()
    {
        // Arrange
        int[] duraciones = [];

        // Act
        var error = Record.Exception(() => Metricas.Media(duraciones));

        // Assert
        AssertSinDuraciones(error);
    }

    [Fact]
    public void Percentil_SinDuraciones_LanzaErrorClaro()
    {
        // Arrange
        int[] duraciones = [];

        // Act
        var error = Record.Exception(() => Metricas.Percentil(duraciones, 50));

        // Assert
        AssertSinDuraciones(error);
    }

    [Fact]
    public void Cuartiles_SinDuraciones_LanzaErrorClaro()
    {
        // Arrange
        int[] duraciones = [];

        // Act
        var error = Record.Exception(() => Metricas.Cuartiles(duraciones));

        // Assert
        AssertSinDuraciones(error);
    }

    [Theory]
    [Trait("Requisito", "S0003-R5")]
    [InlineData(4.25, "4.3")]
    [InlineData(5.35, "5.4")]
    [InlineData(4.24, "4.2")]
    [InlineData(4, "4")]
    public void Redondear_SegundoDecimal_RedondeaElCincoHaciaArriba(double metrica, string esperada)
    {
        // Arrange
        var esperadaDecimal = decimal.Parse(esperada, CultureInfo.InvariantCulture);

        // Act
        var redondeada = Metricas.Redondear(metrica);

        // Assert
        Assert.Equal(esperadaDecimal, redondeada);
    }

    [Theory]
    [Trait("Requisito", "S0004-R3")]
    [InlineData(new[] { 9, 3, 4 }, 4)]
    [InlineData(new[] { 5, 4 }, 5)]
    [InlineData(new[] { 8, 5 }, 7)]
    [InlineData(new[] { 5, 6 }, 6)]
    [InlineData(new[] { int.MaxValue, int.MaxValue }, int.MaxValue)]
    public void Estimacion_VariasDuraciones_RedondeaLaMedianaHaciaArriba(int[] duraciones, int esperada)
    {
        // Act
        var estimacion = Metricas.Estimacion(duraciones);

        // Assert
        Assert.Equal(esperada, estimacion);
    }

    [Fact]
    public void Estimacion_SinDuraciones_LanzaErrorClaro()
    {
        // Arrange
        int[] duraciones = [];

        // Act
        var error = Record.Exception(() => Metricas.Estimacion(duraciones));

        // Assert
        AssertSinDuraciones(error);
    }

    private static void AssertSinDuraciones(Exception? error)
    {
        var errorDeArgumento = Assert.IsType<ArgumentException>(error);
        Assert.Equal("duraciones", errorDeArgumento.ParamName);
        Assert.StartsWith("No hay duraciones.", errorDeArgumento.Message);
    }
}
