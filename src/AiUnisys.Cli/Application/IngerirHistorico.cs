using AiUnisys.Domain;

namespace AiUnisys.Application;

/// <summary>Una fila del histórico de entrada, con sus campos sin validar.</summary>
public sealed record FilaDeIngesta(int Linea, string Id, string Descripcion, string Categoria, string Duracion);

public sealed record Aviso(int Linea, string Motivo);

public sealed record ResultadoDeIngesta(int Nuevas, int YaExistian, IReadOnlyList<Aviso> Avisos);

/// <summary>Caso de uso: une las tareas nuevas al histórico y lo guarda.</summary>
public sealed class IngerirHistorico(IAlmacenHistorico almacen)
{
    public ResultadoDeIngesta Ejecutar(IEnumerable<FilaDeIngesta> filas)
    {
        var historico = new Historico(almacen.Cargar());
        var avisos = new List<Aviso>();
        var nuevas = 0;
        var yaExistian = 0;

        foreach (var fila in filas)
        {
            var (tarea, motivo) = Tarea.Crear(fila.Id, fila.Descripcion, fila.Categoria, fila.Duracion);
            if (tarea is null)
            {
                avisos.Add(new Aviso(fila.Linea, motivo!));
                continue;
            }

            switch (historico.Anadir(tarea))
            {
                case ResultadoDeAnadir.Nueva:
                    nuevas++;
                    break;
                case ResultadoDeAnadir.YaExistia:
                    yaExistian++;
                    break;
                case ResultadoDeAnadir.Repetida:
                    avisos.Add(new Aviso(fila.Linea, $"el id \"{tarea.Id}\" está repetido en el CSV"));
                    break;
            }
        }

        almacen.Guardar(historico.Tareas);
        return new ResultadoDeIngesta(nuevas, yaExistian, avisos);
    }
}
