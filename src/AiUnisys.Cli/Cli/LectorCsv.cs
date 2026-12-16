using System.Text;
using AiUnisys.Application;

namespace AiUnisys.Cli;

/// <summary>Separa el CSV (RFC 4180, UTF-8) en filas de texto. No valida las reglas de negocio.</summary>
public static class LectorCsv
{
    private const char Separador = ',';
    private const char Comilla = '"';
    private const char FinDeLinea = '\n';

    private static readonly string[] Columnas = ["id", "description", "category", "duration"];
    private static readonly UTF8Encoding Utf8Estricto = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    private sealed record Registro(int Linea, List<string> Campos)
    {
        public bool EstaEnBlanco => string.IsNullOrWhiteSpace(string.Concat(Campos)) && Campos.Count == 1;
    }

    public static IReadOnlyList<FilaDeIngesta> Leer(string ruta)
    {
        var registros = Separar(LeerTexto(ruta), ruta).Where(r => !r.EstaEnBlanco).ToList();
        var cabecera = registros.FirstOrDefault()?.Campos.Select(c => c.Trim()).ToList() ?? [];
        ComprobarCabecera(cabecera);

        return registros
            .Skip(1)
            .Select(r => new FilaDeIngesta(r.Linea, Campo(r, "id"), Campo(r, "description"), Campo(r, "category"), Campo(r, "duration")))
            .ToList();

        string Campo(Registro registro, string columna) =>
            registro.Campos.ElementAtOrDefault(cabecera.IndexOf(columna)) ?? "";
    }

    private static string LeerTexto(string ruta)
    {
        if (!File.Exists(ruta))
        {
            throw new ErrorDeComando($"no existe \"{ruta}\"");
        }

        try
        {
            return File.ReadAllText(ruta, Utf8Estricto);
        }
        catch (DecoderFallbackException)
        {
            throw new ErrorDeComando($"\"{ruta}\" no está en UTF-8");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            throw new ErrorDeComando($"no se puede abrir \"{ruta}\"");
        }
    }

    private static void ComprobarCabecera(List<string> cabecera)
    {
        var faltan = Columnas.Except(cabecera).Select(c => $"\"{c}\"").ToList();
        if (faltan.Count == Columnas.Length)
        {
            throw new ErrorDeComando("al CSV le falta la cabecera");
        }

        if (faltan.Count == 1)
        {
            throw new ErrorDeComando($"al CSV le falta la columna {faltan[0]}");
        }

        if (faltan.Count > 1)
        {
            throw new ErrorDeComando($"al CSV le faltan las columnas {string.Join(", ", faltan)}");
        }
    }

    private static List<Registro> Separar(string original, string ruta)
    {
        // Un solo fin de línea: el histórico es igual con un CSV de Windows o de Linux.
        var texto = original.Replace("\r\n", "\n").Replace('\r', FinDeLinea);
        var registros = new List<Registro>();
        var campo = new StringBuilder();
        var linea = 1;
        var lineaDeComilla = 1;
        var entreComillas = false;
        var registro = new Registro(linea, []);

        for (var i = 0; i < texto.Length; i++)
        {
            var caracter = texto[i];
            if (caracter == FinDeLinea)
            {
                linea++;
            }

            if (entreComillas)
            {
                var esComillaDoble = caracter == Comilla && texto.ElementAtOrDefault(i + 1) == Comilla;
                if (esComillaDoble)
                {
                    campo.Append(Comilla);
                    i++;
                }
                else if (caracter == Comilla)
                {
                    entreComillas = false;
                }
                else
                {
                    campo.Append(caracter);
                }

                continue;
            }

            switch (caracter)
            {
                case Comilla when campo.Length == 0:
                    entreComillas = true;
                    lineaDeComilla = linea;
                    break;
                case Separador:
                    CerrarCampo();
                    break;
                case FinDeLinea:
                    CerrarCampo();
                    registros.Add(registro);
                    registro = new Registro(linea, []);
                    break;
                default:
                    campo.Append(caracter);
                    break;
            }
        }

        if (entreComillas)
        {
            throw new ErrorDeComando($"no se puede leer \"{ruta}\": faltan las comillas de cierre del campo que empieza en la línea {lineaDeComilla}");
        }

        CerrarCampo();
        registros.Add(registro);
        return registros;

        void CerrarCampo()
        {
            registro.Campos.Add(campo.ToString());
            campo.Clear();
        }
    }
}
