using AiUnisys.Domain;

namespace AiUnisys.Tests.Domain;

public class TareaTests
{
    private const string MotivoDuracion = "la duración no es un entero positivo";

    [Fact]
    [Trait("Requisito", "S0001-R4")]
    public void Crear_CamposConEspacios_RecortaYPasaLaCategoriaAMinusculas()
    {
        var (tarea, motivo) = Tarea.Crear(" T1 ", " Endpoint de login ", " Backend ", " 6 ");

        Assert.Null(motivo);
        Assert.Equal(new Tarea("T1", "Endpoint de login", "backend", 6), tarea);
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
        var (tarea, motivo) = Tarea.Crear(id, descripcion, categoria, duracion);

        Assert.Null(tarea);
        Assert.Equal(esperado, motivo);
    }

    [Theory]
    [InlineData(1, null)]
    [InlineData(0, MotivoDuracion)]
    [InlineData(-1, MotivoDuracion)]
    public void MotivoNoValida_DuracionEnElLimite_SoloAdmitePositivas(int duracion, string? esperado)
    {
        var tarea = new Tarea("T1", "Endpoint de login", "backend", duracion);

        var motivo = tarea.MotivoNoValida();

        Assert.Equal(esperado, motivo);
    }
}
