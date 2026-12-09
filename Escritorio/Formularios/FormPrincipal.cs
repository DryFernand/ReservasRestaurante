using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReservasRestaurante.Escritorio.Vistas;

namespace ReservasRestaurante.Escritorio.Formularios
{
    public partial class FormPrincipal : Form
    {
        private readonly Stack<IVista> historial = new Stack<IVista>();
        private IVista actual;

        public FormPrincipal()
        {
            InitializeComponent();
        }

        private async void FormPrincipal_Load(object sender, EventArgs e)
        {
            await Mostrar(new VistaInicio(this));
        }

        public async Task Navegar(IVista vista)
        {
            historial.Push(actual);
            await Mostrar(vista);
        }

        public async Task Atras()
        {
            if (historial.Count == 0)
                return;

            Control saliente = (Control)actual;
            await Mostrar(historial.Pop());
            saliente.Dispose();
        }

        private async Task Mostrar(IVista vista)
        {
            Control control = (Control)vista;
            control.Dock = DockStyle.Fill;
            pnlContenido.Controls.Clear();
            pnlContenido.Controls.Add(control);

            actual = vista;
            lblTitulo.Text = vista.Titulo;
            btnAtras.Visible = historial.Count > 0;
            lblTitulo.Left = btnAtras.Visible ? btnAtras.Right + 16 : btnAtras.Left;

            await vista.AlMostrar();
        }

        private async void btnAtras_Click(object sender, EventArgs e)
        {
            await Atras();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Alt | Keys.Left))
            {
                _ = Atras();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
