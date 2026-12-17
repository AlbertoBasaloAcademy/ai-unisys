using AiUnisys.Application;
using AiUnisys.Domain;

namespace AiUnisys.Tests.Application;

/// <summary>Almacén falso: da las tareas indicadas y cuenta las veces que se guarda.</summary>
internal sealed class AlmacenEnMemoria(params Tarea[] tareas) : IAlmacenHistorico
{
    public int VecesGuardado { get; private set; }

    public IReadOnlyList<Tarea> Cargar() => tareas;

    public void Guardar(IReadOnlyList<Tarea> nuevas) => VecesGuardado++;
}
