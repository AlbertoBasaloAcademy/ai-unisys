using System.Globalization;

namespace AiUnisys.Domain;

/// <summary>Una tarea terminada del histórico, con su duración en horas enteras.</summary>
public sealed record Tarea(string Id, string Descripcion, string Categoria, int Duracion)
{
    private const string MotivoDuracion = "la duración no es un entero positivo";

    /// <summary>Crea la tarea con los campos recortados y la categoría en minúsculas. Si no es válida, devuelve el motivo.</summary>
    public static (Tarea? Tarea, string? Motivo) Crear(string id, string descripcion, string categoria, string duracion)
    {
        var esEntero = int.TryParse(duracion.Trim(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var horas);
        var tarea = new Tarea(id.Trim(), descripcion.Trim(), NormalizarCategoria(categoria), horas);

        var motivo = tarea.MotivoCampoVacio();
        motivo ??= string.IsNullOrWhiteSpace(duracion) ? "falta la duración" : null;
        motivo ??= esEntero ? tarea.MotivoNoValida() : MotivoDuracion;

        return motivo is null ? (tarea, null) : (null, motivo);
    }

    /// <summary>La categoría recortada y en minúsculas, como se guarda en el histórico.</summary>
    public static string NormalizarCategoria(string categoria) => categoria.Trim().ToLowerInvariant();

    /// <summary>Por qué la tarea no cumple las reglas de negocio, o null si es válida.</summary>
    public string? MotivoNoValida() => MotivoCampoVacio() ?? (Duracion <= 0 ? MotivoDuracion : null);

    private string? MotivoCampoVacio()
    {
        if (string.IsNullOrWhiteSpace(Id))
        {
            return "falta el id";
        }

        if (string.IsNullOrWhiteSpace(Descripcion))
        {
            return "falta la descripción";
        }

        return string.IsNullOrWhiteSpace(Categoria) ? "falta la categoría" : null;
    }
}
