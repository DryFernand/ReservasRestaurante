using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReservasRestaurante.Entidades;
using ReservasRestaurante.Escritorio.Formularios;
using ReservasRestaurante.Escritorio.Servicios;

namespace ReservasRestaurante.Escritorio.Vistas
{
    public partial class VistaDisponibilidad : UserControl, IVista
    {
        private readonly ApiCliente api = new ApiCliente();
        private readonly FormPrincipal principal;
        private List<Mesa> libres = new List<Mesa>();
        private bool consultado;

        public VistaDisponibilidad(FormPrincipal principal)
        {
            InitializeComponent();
            this.principal = principal;
            Estilo.Tabla(dgvMesas);
            Estilo.AtenuarAlDesactivar(btnReservar);
            dtpFecha.Value = DateTime.Today.AddDays(1).AddHours(20);
        }

        public string Titulo => "Disponibilidad";

        public async Task AlMostrar()
        {
            if (consultado)
                await Consultar();
        }

        private DateTime Fecha
        {
            get
            {
                DateTime f = dtpFecha.Value;
                return new DateTime(f.Year, f.Month, f.Day, f.Hour, f.Minute, 0);
            }
        }

        private async void btnConsultar_Click(object sender, EventArgs e)
        {
            await Consultar();
        }

        private async Task Consultar()
        {
            int personas = (int)nudPersonas.Value;
            await Dialogo.Intentar(this, async () =>
            {
                libres = await api.MesasDisponibles(Fecha, personas);
                dgvMesas.DataSource = libres
                    .Select(m => new { Mesa = m.Numero, Capacidad = m.Capacidad, Ubicación = m.Ubicacion })
                    .ToList();
                lblResultado.Text = $"{libres.Count} mesas libres para {personas} personas el {Fecha.ToString(Reserva.FormatoFecha)}";
                btnReservar.Enabled = libres.Count > 0;
                consultado = true;
            });
        }

        private async void btnReservar_Click(object sender, EventArgs e)
        {
            if (dgvMesas.CurrentRow == null || dgvMesas.CurrentRow.Index >= libres.Count)
            {
                Dialogo.Error("Seleccione una mesa.");
                return;
            }

            Mesa mesa = libres[dgvMesas.CurrentRow.Index];
            await principal.Navegar(new VistaReservas(mesa, Fecha, (int)nudPersonas.Value));
        }
    }
}
