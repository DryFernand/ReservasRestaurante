using System.Drawing;
using System.Windows.Forms;

namespace ReservasRestaurante.Escritorio.Servicios
{
    public static class Estilo
    {
        public static readonly Color Negro = Color.FromArgb(24, 24, 27);
        public static readonly Color Fondo = Color.FromArgb(244, 244, 245);
        public static readonly Color Borde = Color.FromArgb(228, 228, 231);
        public static readonly Color TextoSecundario = Color.FromArgb(113, 113, 122);
        private static readonly Color Desactivado = Color.FromArgb(228, 228, 231);

        public static void AtenuarAlDesactivar(params Button[] botones)
        {
            foreach (Button boton in botones)
            {
                Color original = boton.BackColor;
                boton.EnabledChanged += (s, e) => boton.BackColor = boton.Enabled ? original : Desactivado;
                boton.BackColor = boton.Enabled ? original : Desactivado;
            }
        }

        public static void Tabla(DataGridView tabla)
        {
            tabla.BorderStyle = BorderStyle.None;
            tabla.BackgroundColor = Color.White;
            tabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tabla.GridColor = Borde;
            tabla.EnableHeadersVisualStyles = false;
            tabla.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tabla.ColumnHeadersHeight = 44;
            tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            tabla.ColumnHeadersDefaultCellStyle.ForeColor = TextoSecundario;
            tabla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.White;
            tabla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabla.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            tabla.DefaultCellStyle.ForeColor = Negro;
            tabla.DefaultCellStyle.SelectionBackColor = Fondo;
            tabla.DefaultCellStyle.SelectionForeColor = Negro;
            tabla.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            tabla.RowTemplate.Height = 40;
            tabla.RowHeadersVisible = false;
            tabla.AllowUserToAddRows = false;
            tabla.AllowUserToDeleteRows = false;
            tabla.AllowUserToResizeRows = false;
            tabla.ReadOnly = true;
            tabla.MultiSelect = false;
            tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
    }
}
