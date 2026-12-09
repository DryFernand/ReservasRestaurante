using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReservasRestaurante.Entidades;
using ReservasRestaurante.Escritorio.Servicios;

namespace ReservasRestaurante.Escritorio.Vistas
{
    public partial class VistaReservas : UserControl, IVista
    {
        private readonly ApiCliente api = new ApiCliente();
        private List<Reserva> reservas = new List<Reserva>();
        private List<Reserva> visibles = new List<Reserva>();
        private List<Cliente> clientes = new List<Cliente>();
        private List<Mesa> mesas = new List<Mesa>();
        private Reserva seleccionada;
        private bool listo;

        private readonly int? mesaInicial;
        private readonly DateTime? fechaInicial;
        private readonly int personasIniciales;

        public VistaReservas()
        {
            InitializeComponent();
            Estilo.Tabla(dgvReservas);
            Estilo.AtenuarAlDesactivar(btnGuardar, btnCancelarReserva, btnEliminar);
        }

        public VistaReservas(Mesa mesa, DateTime fecha, int personas) : this()
        {
            mesaInicial = mesa.Numero;
            fechaInicial = fecha;
            personasIniciales = personas;
        }

        public string Titulo => mesaInicial.HasValue ? $"Nueva reserva · Mesa {mesaInicial}" : "Reservas";

        public async Task AlMostrar()
        {
            listo = false;
            if (cboEstado.SelectedIndex < 0)
            {
                cboEstado.SelectedIndex = 0;
                dtpDia.Value = DateTime.Today;
            }

            await Dialogo.Intentar(this, async () =>
            {
                clientes = await api.ListarClientes();
                mesas = await api.ListarMesas();
                cboCliente.DataSource = clientes;
                cboMesa.DataSource = mesas;
                await ConsultarReservas();
            });

            Limpiar();
            if (mesaInicial.HasValue)
            {
                cboMesa.SelectedItem = mesas.FirstOrDefault(m => m.Numero == mesaInicial.Value);
                dtpFecha.Value = fechaInicial.Value;
                nudPersonas.Value = personasIniciales;
                cboCliente.Focus();
            }
            listo = true;
        }

        private async Task ConsultarReservas()
        {
            DateTime? dia = chkDia.Checked ? dtpDia.Value.Date : null;
            EstadoReserva? estado = cboEstado.SelectedIndex switch
            {
                1 => EstadoReserva.Activa,
                2 => EstadoReserva.Cancelada,
                _ => null
            };
            reservas = await api.ListarReservas(dia, estado);
            Filtrar();
        }

        private async Task Recargar()
        {
            await Dialogo.Intentar(this, ConsultarReservas);
            Limpiar();
        }

        private void Filtrar()
        {
            string texto = txtBuscar.Text.Trim();
            visibles = reservas.Where(r => texto == "" || r.Cliente.Cedula.Contains(texto) ||
                                           r.Cliente.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();
            dgvReservas.DataSource = visibles.Select(r => new
            {
                Id = r.Id,
                Fecha = r.Fecha.ToString(Reserva.FormatoFecha),
                Mesa = r.Mesa.Numero,
                Personas = r.Personas,
                Cliente = r.Cliente.Nombre,
                Cédula = r.Cliente.Cedula,
                Estado = r.Estado.ToString()
            }).ToList();
            dgvReservas.ClearSelection();
            lblTotal.Text = $"{visibles.Count} reservas";
        }

        private void dgvReservas_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvReservas.Columns.Count > 0)
            {
                dgvReservas.Columns["Id"].FillWeight = 40;
                dgvReservas.Columns["Fecha"].FillWeight = 170;
                dgvReservas.Columns["Mesa"].FillWeight = 55;
                dgvReservas.Columns["Personas"].FillWeight = 80;
                dgvReservas.Columns["Cliente"].FillWeight = 150;
                dgvReservas.Columns["Cédula"].FillWeight = 125;
            }
            for (int i = 0; i < dgvReservas.Rows.Count && i < visibles.Count; i++)
                if (!visibles[i].EstaActiva)
                    dgvReservas.Rows[i].DefaultCellStyle.ForeColor = Estilo.TextoSecundario;
        }

        private void Limpiar()
        {
            seleccionada = null;
            cboCliente.Enabled = true;
            cboCliente.SelectedIndex = -1;
            cboMesa.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today.AddDays(1).AddHours(20);
            nudPersonas.Value = 2;
            btnGuardar.Enabled = true;
            btnCancelarReserva.Enabled = false;
            btnEliminar.Enabled = false;
            lblModo.Text = "Nueva reserva";
            dgvReservas.ClearSelection();
        }

        private async void Filtro_Changed(object sender, EventArgs e)
        {
            dtpDia.Enabled = chkDia.Checked;
            if (listo)
                await Recargar();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            Filtrar();
        }

        private void dgvReservas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= visibles.Count)
                return;

            seleccionada = visibles[e.RowIndex];
            cboCliente.SelectedItem = clientes.FirstOrDefault(c => c.Cedula == seleccionada.Cliente.Cedula);
            cboCliente.Enabled = false;
            cboMesa.SelectedItem = mesas.FirstOrDefault(m => m.Numero == seleccionada.Mesa.Numero);
            dtpFecha.Value = seleccionada.Fecha;
            nudPersonas.Value = Math.Min(nudPersonas.Maximum, seleccionada.Personas);

            bool activa = seleccionada.EstaActiva;
            btnGuardar.Enabled = activa;
            btnCancelarReserva.Enabled = activa;
            btnEliminar.Enabled = true;
            lblModo.Text = activa ? $"Editando reserva #{seleccionada.Id}" : $"Reserva #{seleccionada.Id} (cancelada)";
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            Reserva editada = seleccionada;
            bool guardado = await Dialogo.Intentar(this, async () =>
            {
                Cliente cliente = cboCliente.SelectedItem as Cliente ?? throw new ArgumentException("Seleccione un cliente.");
                Mesa mesa = cboMesa.SelectedItem as Mesa ?? throw new ArgumentException("Seleccione una mesa.");
                DateTime f = dtpFecha.Value;
                DateTime fecha = new DateTime(f.Year, f.Month, f.Day, f.Hour, f.Minute, 0);
                int personas = (int)nudPersonas.Value;

                _ = new Reserva(cliente, mesa, fecha, personas);
                SolicitudReserva solicitud = new SolicitudReserva(cliente.Cedula, mesa.Numero, fecha, personas);

                if (editada != null)
                    await api.ModificarReserva(editada.Id, solicitud);
                else
                    await api.CrearReserva(solicitud);
            });

            if (guardado)
            {
                Dialogo.Informar(editada != null ? "Reserva modificada." : "Reserva creada.");
                await Recargar();
            }
        }

        private async void btnCancelarReserva_Click(object sender, EventArgs e)
        {
            if (seleccionada == null || !Dialogo.Confirmar($"¿Cancelar la reserva #{seleccionada.Id}?"))
                return;

            if (await Dialogo.Intentar(this, () => api.CancelarReserva(seleccionada.Id)))
                await Recargar();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (seleccionada == null || !Dialogo.Confirmar($"¿Eliminar definitivamente la reserva #{seleccionada.Id}?"))
                return;

            if (await Dialogo.Intentar(this, () => api.EliminarReserva(seleccionada.Id)))
                await Recargar();
        }
    }
}
