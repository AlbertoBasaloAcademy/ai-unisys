using AiUnisys.Domain;

namespace AiUnisys.Application;

public interface IAlmacenHistorico
{
    /// <summary>Devuelve las tareas guardadas, o ninguna si aún no hay histórico.</summary>
    IReadOnlyList<Tarea> Cargar();

    void Guardar(IReadOnlyList<Tarea> tareas);
}
