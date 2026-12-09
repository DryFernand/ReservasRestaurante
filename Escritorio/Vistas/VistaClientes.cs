using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReservasRestaurante.Entidades;
using ReservasRestaurante.Escritorio.Servicios;

namespace ReservasRestaurante.Escritorio.Vistas
{
    public partial class VistaClientes : UserControl, IVista
    {
        private readonly ApiCliente api = new ApiCliente();
        private List<Cliente> clientes = new List<Cliente>();
        private List<Cliente> visibles = new List<Cliente>();
        private Cliente seleccionado;

        public VistaClientes()
        {
            InitializeComponent();
            Estilo.Tabla(dgvClientes);
            Estilo.AtenuarAlDesactivar(btnEliminar);
        }

        public string Titulo => "Clientes";

        public async Task AlMostrar()
        {
            await Dialogo.Intentar(this, async () =>
            {
                clientes = await api.ListarClientes();
                Filtrar();
                Limpiar();
            });
        }

        private void Filtrar()
        {
            string texto = txtBuscar.Text.Trim();
            visibles = clientes.Where(c => texto == "" || c.Cedula.Contains(texto) || c.Telefono.Contains(texto) ||
                                           c.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)).ToList();
            dgvClientes.DataSource = visibles
                .Select(c => new { Cédula = c.Cedula, Nombre = c.Nombre, Teléfono = c.Telefono })
                .ToList();
            dgvClientes.ClearSelection();
            lblTotal.Text = $"{visibles.Count} de {clientes.Count} clientes";
        }

        private void Limpiar()
        {
            seleccionado = null;
            txtCedula.ReadOnly = false;
            txtCedula.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            btnEliminar.Enabled = false;
            lblModo.Text = "Nuevo cliente";
            dgvClientes.ClearSelection();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            Filtrar();
        }

        private void SoloDigitos_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= visibles.Count)
                return;

            seleccionado = visibles[e.RowIndex];
            txtCedula.Text = seleccionado.Cedula;
            txtCedula.ReadOnly = true;
            txtNombre.Text = seleccionado.Nombre;
            txtTelefono.Text = seleccionado.Telefono;
            btnEliminar.Enabled = true;
            lblModo.Text = "Editando cliente";
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            bool editando = seleccionado != null;
            bool guardado = await Dialogo.Intentar(this, async () =>
            {
                Cliente cliente = new Cliente(txtCedula.Text.Trim(), txtNombre.Text, txtTelefono.Text.Trim());
                if (editando)
                    await api.ModificarCliente(cliente);
                else
                    await api.AgregarCliente(cliente);
            });

            if (guardado)
            {
                Dialogo.Informar(editando ? "Cliente modificado." : "Cliente agregado.");
                await AlMostrar();
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (seleccionado == null || !Dialogo.Confirmar($"¿Eliminar al cliente {seleccionado.Nombre}?"))
                return;

            if (await Dialogo.Intentar(this, () => api.EliminarCliente(seleccionado.Cedula)))
                await AlMostrar();
        }
    }
}
