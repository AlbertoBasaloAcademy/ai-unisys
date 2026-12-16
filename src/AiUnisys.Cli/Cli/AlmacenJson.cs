using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using AiUnisys.Application;
using AiUnisys.Domain;

namespace AiUnisys.Cli;

/// <summary>Guarda el histórico en un fichero JSON. Es el único componente que lo lee y lo escribe.</summary>
public sealed class AlmacenJson(string ruta) : IAlmacenHistorico
{
    /// <summary>Ruta relativa a la raíz del repo, desde donde se ejecuta la CLI.</summary>
    public const string RutaPorDefecto = "data/historico.json";

    private static readonly JsonSerializerOptions Opciones = new()
    {
        WriteIndented = true,
        NewLine = "\n",
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // Las tildes se leen tal cual.
        RespectNullableAnnotations = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    };

    private const string NoEsLista = "el JSON no es una lista de tareas";

    private sealed record TareaJson
    {
        [JsonPropertyName("id")] public required string Id { get; init; }
        [JsonPropertyName("description")] public required string Descripcion { get; init; }
        [JsonPropertyName("category")] public required string Categoria { get; init; }
        [JsonPropertyName("duration")] public required int Duracion { get; init; }
    }

    /// <summary>Una tarea leída. Admite campos sin valor para que las reglas den el motivo exacto.</summary>
    private sealed record TareaLeida
    {
        [JsonPropertyName("id")] public string? Id { get; init; }
        [JsonPropertyName("description")] public string? Descripcion { get; init; }
        [JsonPropertyName("category")] public string? Categoria { get; init; }
        [JsonPropertyName("duration")] public JsonElement Duracion { get; init; }

        public Tarea ATarea() => new(Id ?? "", Descripcion ?? "", Categoria ?? "", LeerDuracion());

        /// <summary>Da 0, que no es una duración válida, si falta o no es un entero.</summary>
        private int LeerDuracion()
        {
            var esNumero = Duracion.ValueKind == JsonValueKind.Number;
            return esNumero && Duracion.TryGetInt32(out var horas) ? horas : 0;
        }
    }

    public IReadOnlyList<Tarea> Cargar()
    {
        var texto = LeerTexto();
        if (texto is null)
        {
            return [];
        }

        var tareas = Deserializar(texto);
        var motivo = ComprobarHistorico.MotivoNoValido(tareas);
        return motivo is null ? tareas : throw Danado(motivo);
    }

    public void Guardar(IReadOnlyList<Tarea> tareas)
    {
        var filas = tareas.Select(t => new TareaJson { Id = t.Id, Descripcion = t.Descripcion, Categoria = t.Categoria, Duracion = t.Duracion });
        var texto = JsonSerializer.Serialize(filas, Opciones) + "\n";
        var temporal = ruta + ".tmp";

        // Se escribe aparte y después sustituye al anterior: un fallo no deja el histórico a medias.
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ruta))!);
            File.WriteAllText(temporal, texto);
            File.Move(temporal, ruta, overwrite: true);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            BorrarTemporal(temporal);
            throw new ErrorDeComando($"no se puede guardar \"{ruta}\"");
        }
    }

    private string? LeerTexto()
    {
        try
        {
            return File.ReadAllText(ruta);
        }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            throw new ErrorDeComando($"no se puede leer \"{ruta}\"");
        }
    }

    private List<Tarea> Deserializar(string texto)
    {
        try
        {
            var filas = JsonSerializer.Deserialize<List<TareaLeida?>>(texto, Opciones) ?? throw Danado(NoEsLista);
            return filas
                .Select(f => f ?? throw Danado(NoEsLista))
                .Select(f => f.ATarea())
                .ToList();
        }
        catch (JsonException)
        {
            throw Danado(NoEsLista);
        }
    }

    private ErrorDeComando Danado(string motivo) => new($"\"{ruta}\" está dañado: {motivo}");

    private static void BorrarTemporal(string temporal)
    {
        try
        {
            File.Delete(temporal);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            // El motivo que importa es que no se pudo guardar.
        }
    }
}
