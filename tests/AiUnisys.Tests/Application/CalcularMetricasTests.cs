using AiUnisys.Application;
using AiUnisys.Domain;

namespace AiUnisys.Tests.Application;

public class CalcularMetricasTests
{
    [Fact]
    [Trait("Requisito", "S0003-R1")]
    [Trait("Requisito", "S0002-R1")]
    public void Ejecutar_VariasCategorias_DaTareasMedianaYMediaDeCadaUna()
    {
        // Arrange
        var almacen = new AlmacenEnMemoria(
            new Tarea("T1", "Endpoint de login", "backend", 9),
            new Tarea("T2", "Pantalla de alta", "frontend", 5),
            new Tarea("T3", "Endpoint de pedidos", "backend", 3),
            new Tarea("T4", "Endpoint de pagos", "backend", 4),
            new Tarea("T5", "Pantalla de pedidos", "frontend", 8));
        var calculo = new CalcularMetricas(almacen);

        // Act
        var metricas = calculo.Ejecutar();

        // Assert
        MetricasDeCategoria[] esperadas = [new("backend", 3, 4.0m, 5.3m), new("frontend", 2, 6.5m, 6.5m)];
        Assert.Equal(esperadas, metricas);
    }

    [Fact]
    [Trait("Requisito", "S0003-R3")]
    [Trait("Requisito", "S0002-R3")]
    public void Ejecutar_CategoriasDesordenadas_LasOrdenaPorNombre()
    {
        // Arrange
        var almacen = new AlmacenEnMemoria(
            new Tarea("T1", "Pruebas del carrito", "pruebas", 3),
            new Tarea("T2", "Pantalla de alta", "frontend", 5),
            new Tarea("T3", "Informe", "análisis", 2),
            new Tarea("T4", "Endpoint de login", "backend", 6),
            new Tarea("T5", "Guardia", "área", 1));
        var calculo = new CalcularMetricas(almacen);

        // Act
        var metricas = calculo.Ejecutar();

        // Assert
        Assert.Equal(["análisis", "área", "backend", "frontend", "pruebas"], metricas.Select(m => m.Categoria));
    }

    [Fact]
    [Trait("Requisito", "S0003-R6")]
    [Trait("Requisito", "S0002-R5")]
    public void Ejecutar_SinHistorico_DaUnaListaVacia()
    {
        // Arrange
        var calculo = new CalcularMetricas(new AlmacenEnMemoria());

        // Act
        var metricas = calculo.Ejecutar();

        // Assert
        Assert.Empty(metricas);
    }

    [Fact]
    [Trait("Requisito", "S0003-R8")]
    [Trait("Requisito", "S0002-R7")]
    public void Ejecutar_ConHistorico_NoLoGuarda()
    {
        // Arrange
        var almacen = new AlmacenEnMemoria(new Tarea("T1", "Endpoint de login", "backend", 6));
        var calculo = new CalcularMetricas(almacen);

        // Act
        _ = calculo.Ejecutar();

        // Assert
        Assert.Equal(0, almacen.VecesGuardado);
    }

    [Fact]
    [Trait("Requisito", "S0002-R2")]
    public void Ejecutar_UnaSolaTarea_CuentaUnaYSuDuracionEsLaMediana()
    {
        // Arrange
        var almacen = new AlmacenEnMemoria(new Tarea("T1", "Pruebas del carrito", "pruebas", 3));
        var calculo = new CalcularMetricas(almacen);

        // Act
        var metricas = calculo.Ejecutar();

        // Assert
        var pruebas = Assert.Single(metricas);
        Assert.Equal(1, pruebas.Tareas);
        Assert.Equal(3.0m, pruebas.Mediana);
    }

    [Fact]
    [Trait("Requisito", "S0002-R1")]
    public void Ejecutar_CategoriasQueCambianEnMayusculas_NoLasUne()
    {
        // Arrange
        var almacen = new AlmacenEnMemoria(
            new Tarea("T1", "Endpoint de login", "backend", 6),
            new Tarea("T2", "Endpoint de pagos", "Backend", 4));
        var calculo = new CalcularMetricas(almacen);

        // Act
        var metricas = calculo.Ejecutar();

        // Assert
        Assert.Equal(2, metricas.Count);
        Assert.Contains(metricas, m => m.Categoria == "backend" && m.Mediana == 6.0m);
        Assert.Contains(metricas, m => m.Categoria == "Backend" && m.Mediana == 4.0m);
    }
}
