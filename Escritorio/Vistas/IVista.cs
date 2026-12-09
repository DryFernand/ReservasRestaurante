using System.Threading.Tasks;

namespace ReservasRestaurante.Escritorio.Vistas
{
    // Contrato de cada pantalla que se muestra dentro de la ventana principal.
    public interface IVista
    {
        string Titulo { get; }

        Task AlMostrar();
    }
}
