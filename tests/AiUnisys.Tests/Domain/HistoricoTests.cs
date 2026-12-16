using AiUnisys.Domain;

namespace AiUnisys.Tests.Domain;

public class HistoricoTests
{
    private static readonly Tarea Login = new("T1", "Endpoint de login", "backend", 6);
    private static readonly Tarea Alta = new("T2", "Pantalla de alta", "frontend", 5);

    [Fact]
    [Trait("Requisito", "S0001-R1")]
    public void Anadir_IdNuevo_PoneLaTareaAlFinal()
    {
        // Arrange
        var historico = new Historico([Alta]);

        // Act
        var resultado = historico.Anadir(Login);

        // Assert
        Assert.Equal(ResultadoDeAnadir.Nueva, resultado);
        Assert.Equal([Alta, Login], historico.Tareas);
    }

    [Fact]
    [Trait("Requisito", "S0001-R2")]
    public void Anadir_IdDelHistorico_ConservaLaTareaAnterior()
    {
        // Arrange
        var historico = new Historico([Login]);
        var cambiada = Login with { Descripcion = "Otra", Duracion = 9 };

        // Act
        var resultado = historico.Anadir(cambiada);

        // Assert
        Assert.Equal(ResultadoDeAnadir.YaExistia, resultado);
        Assert.Equal([Login], historico.Tareas);
    }

    [Fact]
    [Trait("Requisito", "S0001-R2")]
    public void Anadir_IdConOtrasMayusculas_EsUnaTareaNueva()
    {
        // Arrange
        var historico = new Historico([Login]);
        var otra = Alta with { Id = "t1" };

        // Act
        var resultado = historico.Anadir(otra);

        // Assert
        Assert.Equal(ResultadoDeAnadir.Nueva, resultado);
        Assert.Equal([Login, otra], historico.Tareas);
    }

    [Fact]
    [Trait("Requisito", "S0001-R7")]
    public void Anadir_IdNuevoDosVeces_ConservaSoloLaPrimera()
    {
        // Arrange
        var historico = new Historico([]);
        historico.Anadir(Login);
        var repetida = Login with { Duracion = 4 };

        // Act
        var resultado = historico.Anadir(repetida);

        // Assert
        Assert.Equal(ResultadoDeAnadir.Repetida, resultado);
        Assert.Equal([Login], historico.Tareas);
    }

    [Fact]
    public void SonValidas_TareasCorrectas_DaVerdadero()
    {
        // Arrange
        Tarea[] tareas = [Login, Alta];

        // Act
        var sonValidas = Historico.SonValidas(tareas);

        // Assert
        Assert.True(sonValidas);
    }

    [Fact]
    public void SonValidas_UnaTareaNoValida_DaFalso()
    {
        // Arrange
        Tarea[] tareas = [Login, Alta with { Duracion = 0 }];

        // Act
        var sonValidas = Historico.SonValidas(tareas);

        // Assert
        Assert.False(sonValidas);
    }

    [Fact]
    public void SonValidas_IdRepetido_DaFalso()
    {
        // Arrange
        Tarea[] tareas = [Login, Alta with { Id = Login.Id }];

        // Act
        var sonValidas = Historico.SonValidas(tareas);

        // Assert
        Assert.False(sonValidas);
    }

    [Theory]
    [Trait("Requisito", "S0003-R7")]
    [InlineData("T2", "", 6, "tarea 2: falta la categoría")]
    [InlineData("T2", "backend", 0, "tarea 2: la duración no es un entero positivo")]
    [InlineData("T1", "backend", 6, "tarea 2: el id \"T1\" está repetido")]
    public void MotivoNoValidas_SegundaTareaNoValida_DaSuPosicionYElMotivo(string id, string categoria, int duracion, string esperado)
    {
        // Arrange
        Tarea[] tareas = [Login, new(id, "Endpoint de pagos", categoria, duracion)];

        // Act
        var motivo = Historico.MotivoNoValidas(tareas);

        // Assert
        Assert.Equal(esperado, motivo);
    }
}
