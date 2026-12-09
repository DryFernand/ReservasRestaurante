using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReservasRestaurante.Entidades;
using ReservasRestaurante.Escritorio.Formularios;
using ReservasRestaurante.Escritorio.Servicios;

namespace ReservasRestaurante.Escritorio.Vistas
{
    public partial class VistaInicio : UserControl, IVista
    {
        private readonly ApiCliente api = new ApiCliente();
        private readonly FormPrincipal principal;

        public VistaInicio(FormPrincipal principal)
        {
            InitializeComponent();
            this.principal = principal;
        }

        public string Titulo => "FyTable";

        public async Task AlMostrar()
        {
            await Dialogo.Intentar(this, async () =>
            {
                Resumen resumen = await api.ObtenerResumen();
                lblValorMesas.Text = resumen.Mesas.ToString();
                lblValorClientes.Text = resumen.Clientes.ToString();
                lblValorHoy.Text = resumen.ReservasHoy.ToString();
                lblValorActivas.Text = resumen.ReservasActivas.ToString();
            });
        }

        private async void btnMesas_Click(object sender, EventArgs e)
        {
            await principal.Navegar(new VistaMesas());
        }

        private async void btnClientes_Click(object sender, EventArgs e)
        {
            await principal.Navegar(new VistaClientes());
        }

        private async void btnReservas_Click(object sender, EventArgs e)
        {
            await principal.Navegar(new VistaReservas());
        }

        private async void btnDisponibilidad_Click(object sender, EventArgs e)
        {
            await principal.Navegar(new VistaDisponibilidad(principal));
        }
    }
}
