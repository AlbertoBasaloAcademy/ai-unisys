using AiUnisys.Domain;

namespace AiUnisys.Tests.Domain;

public class TareaTests
{
    private const string MotivoDuracion = "la duración no es un entero positivo";

    [Fact]
    [Trait("Requisito", "S0001-R4")]
    public void Crear_CamposConEspacios_RecortaYPasaLaCategoriaAMinusculas()
    {
        // Arrange
        const string id = " T1 ";
        const string descripcion = " Endpoint de login ";
        const string categoria = " Backend ";
        const string duracion = " 6 ";
        var esperada = new Tarea("T1", "Endpoint de login", "backend", 6);

        // Act
        var (tarea, motivo) = Tarea.Crear(id, descripcion, categoria, duracion);

        // Assert
        Assert.Null(motivo);
        Assert.Equal(esperada, tarea);
    }

    [Theory]
    [Trait("Requisito", "S0001-R6")]
    [InlineData("", "Endpoint de login", "backend", "6", "falta el id")]
    [InlineData("T1", " ", "backend", "6", "falta la descripción")]
    [InlineData("T1", "Endpoint de login", "", "6", "falta la categoría")]
    [InlineData("T1", "Endpoint de login", "backend", " ", "falta la duración")]
    [InlineData("T1", "Endpoint de login", "backend", "0", MotivoDuracion)]
    [InlineData("T1", "Endpoint de login", "backend", "-2", MotivoDuracion)]
    [InlineData("T1", "Endpoint de login", "backend", "4.5", MotivoDuracion)]
    [InlineData("T1", "Endpoint de login", "backend", "dos", MotivoDuracion)]
    public void Crear_FilaNoValida_DaElMotivo(string id, string descripcion, string categoria, string duracion, string esperado)
    {
        // Act
        var (tarea, motivo) = Tarea.Crear(id, descripcion, categoria, duracion);

        // Assert
        Assert.Null(tarea);
        Assert.Equal(esperado, motivo);
    }

    [Theory]
    [InlineData(1, null)]
    [InlineData(0, MotivoDuracion)]
    [InlineData(-1, MotivoDuracion)]
    public void MotivoNoValida_DuracionEnElLimite_SoloAdmitePositivas(int duracion, string? esperado)
    {
        // Arrange
        var tarea = new Tarea("T1", "Endpoint de login", "backend", duracion);

        // Act
        var motivo = tarea.MotivoNoValida();

        // Assert
        Assert.Equal(esperado, motivo);
    }
}
