using AiUnisys.Application;
using AiUnisys.Domain;

namespace AiUnisys.Tests.Application;

public class EstimarDuracionTests
{
    private static readonly Tarea Login = new("T1", "Endpoint de login", "backend", 6);

    [Fact]
    [Trait("Requisito", "S0004-R1")]
    public void Ejecutar_VariasCategorias_EstimaSoloLaPedida()
    {
        // Arrange
        var almacen = new AlmacenEnMemoria(
            new Tarea("T1", "Endpoint de login", "backend", 9),
            new Tarea("T2", "Pantalla de alta", "frontend", 5),
            new Tarea("T3", "Endpoint de pedidos", "backend", 3),
            new Tarea("T4", "Endpoint de pagos", "backend", 4));
        var calculo = new EstimarDuracion(almacen);

        // Act
        var resultado = calculo.Ejecutar("backend");

        // Assert
        Assert.Equal(new EstimacionDeCategoria("backend", 3, 4), resultado.Estimacion);
    }

    [Fact]
    [Trait("Requisito", "S0004-R2")]
    public void Ejecutar_UnaSolaTarea_EstimaSuDuracion()
    {
        // Arrange
        var calculo = new EstimarDuracion(new AlmacenEnMemoria(new Tarea("T1", "Pruebas del carrito", "pruebas", 3)));

        // Act
        var resultado = calculo.Ejecutar("pruebas");

        // Assert
        Assert.Equal(new EstimacionDeCategoria("pruebas", 1, 3), resultado.Estimacion);
    }

    [Fact]
    [Trait("Requisito", "S0004-R3")]
    public void Ejecutar_MedianaDeSeisYMedia_EstimaSiete()
    {
        // Arrange
        var almacen = new AlmacenEnMemoria(
            new Tarea("T1", "Pantalla de alta", "frontend", 5),
            new Tarea("T2", "Pantalla de pedidos", "frontend", 8));
        var calculo = new EstimarDuracion(almacen);

        // Act
        var resultado = calculo.Ejecutar("frontend");

        // Assert
        Assert.Equal(new EstimacionDeCategoria("frontend", 2, 7), resultado.Estimacion);
    }

    [Theory]
    [Trait("Requisito", "S0004-R4")]
    [InlineData("Backend")]
    [InlineData(" backend ")]
    public void Ejecutar_MayusculasOEspacios_EncuentraLaCategoria(string categoria)
    {
        // Arrange
        var calculo = new EstimarDuracion(new AlmacenEnMemoria(Login));

        // Act
        var resultado = calculo.Ejecutar(categoria);

        // Assert
        Assert.Equal(new EstimacionDeCategoria("backend", 1, 6), resultado.Estimacion);
    }

    [Fact]
    [Trait("Requisito", "S0004-R5")]
    public void Ejecutar_CategoriaSinTareas_NoEstimaYDaLasValidasEnOrden()
    {
        // Arrange
        var almacen = new AlmacenEnMemoria(
            new Tarea("T1", "Pruebas del carrito", "pruebas", 3),
            new Tarea("T2", "Endpoint de login", "backend", 6),
            new Tarea("T3", "Informe", "análisis", 2),
            new Tarea("T4", "Guardia", "área", 1),
            new Tarea("T5", "Endpoint de pagos", "backend", 4));
        var calculo = new EstimarDuracion(almacen);

        // Act
        var resultado = calculo.Ejecutar("movil");

        // Assert
        Assert.Null(resultado.Estimacion);
        Assert.Equal(["análisis", "área", "backend", "pruebas"], resultado.CategoriasValidas);
    }

    [Fact]
    [Trait("Requisito", "S0004-R6")]
    public void Ejecutar_SinHistorico_NoEstimaNiDaCategorias()
    {
        // Arrange
        var calculo = new EstimarDuracion(new AlmacenEnMemoria());

        // Act
        var resultado = calculo.Ejecutar("backend");

        // Assert
        Assert.Null(resultado.Estimacion);
        Assert.Empty(resultado.CategoriasValidas);
    }

    [Fact]
    [Trait("Requisito", "S0004-R9")]
    public void Ejecutar_ConHistorico_NoLoGuarda()
    {
        // Arrange
        var almacen = new AlmacenEnMemoria(Login);
        var calculo = new EstimarDuracion(almacen);

        // Act
        _ = calculo.Ejecutar("backend");

        // Assert
        Assert.Equal(0, almacen.VecesGuardado);
    }
}
