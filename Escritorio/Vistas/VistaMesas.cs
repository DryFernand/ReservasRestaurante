using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReservasRestaurante.Entidades;
using ReservasRestaurante.Escritorio.Servicios;

namespace ReservasRestaurante.Escritorio.Vistas
{
    public partial class VistaMesas : UserControl, IVista
    {
        private readonly ApiCliente api = new ApiCliente();
        private List<Mesa> mesas = new List<Mesa>();
        private List<Mesa> visibles = new List<Mesa>();
        private Mesa seleccionada;

        public VistaMesas()
        {
            InitializeComponent();
            Estilo.Tabla(dgvMesas);
            Estilo.AtenuarAlDesactivar(btnEliminar);
        }

        public string Titulo => "Mesas";

        public async Task AlMostrar()
        {
            await Dialogo.Intentar(this, async () =>
            {
                mesas = await api.ListarMesas();
                Filtrar();
                Limpiar();
            });
        }

        private void Filtrar()
        {
            string texto = txtBuscar.Text.Trim();
            visibles = mesas.Where(m => texto == "" || m.Numero.ToString() == texto ||
                                        m.Ubicacion.Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();
            dgvMesas.DataSource = visibles
                .Select(m => new { Número = m.Numero, Capacidad = m.Capacidad, Ubicación = m.Ubicacion })
                .ToList();
            dgvMesas.ClearSelection();
            lblTotal.Text = $"{visibles.Count} de {mesas.Count} mesas";
        }

        private void Limpiar()
        {
            seleccionada = null;
            nudNumero.Enabled = true;
            nudNumero.Value = Math.Min(nudNumero.Maximum, mesas.Count == 0 ? 1 : mesas.Max(m => m.Numero) + 1);
            nudCapacidad.Value = 4;
            cboUbicacion.Text = "";
            btnEliminar.Enabled = false;
            lblModo.Text = "Nueva mesa";
            dgvMesas.ClearSelection();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            Filtrar();
        }

        private void dgvMesas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= visibles.Count)
                return;

            seleccionada = visibles[e.RowIndex];
            nudNumero.Value = seleccionada.Numero;
            nudNumero.Enabled = false;
            nudCapacidad.Value = seleccionada.Capacidad;
            cboUbicacion.Text = seleccionada.Ubicacion;
            btnEliminar.Enabled = true;
            lblModo.Text = $"Editando mesa {seleccionada.Numero}";
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            bool editando = seleccionada != null;
            bool guardado = await Dialogo.Intentar(this, async () =>
            {
                Mesa mesa = new Mesa((int)nudNumero.Value, (int)nudCapacidad.Value, cboUbicacion.Text);
                if (editando)
                    await api.ModificarMesa(mesa);
                else
                    await api.AgregarMesa(mesa);
            });

            if (guardado)
            {
                Dialogo.Informar(editando ? "Mesa modificada." : "Mesa agregada.");
                await AlMostrar();
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (seleccionada == null || !Dialogo.Confirmar($"¿Eliminar la mesa {seleccionada.Numero}?"))
                return;

            if (await Dialogo.Intentar(this, () => api.EliminarMesa(seleccionada.Numero)))
                await AlMostrar();
        }
    }
}
