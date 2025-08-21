// Implementaciones/ServicioBase.cs
namespace ESUR.Servicios.Implementaciones
{
    public abstract class ServicioBase<TDatos>
    {
        protected readonly TDatos _datos;
        protected ServicioBase(TDatos datos) { _datos = datos; }
    }
}
