namespace ReservasRestaurante.Escritorio.Formularios
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlBarra = new System.Windows.Forms.Panel();
            lblTitulo = new System.Windows.Forms.Label();
            btnAtras = new System.Windows.Forms.Button();
            pnlContenido = new System.Windows.Forms.Panel();
            pnlBarra.SuspendLayout();
            SuspendLayout();
            //
            // pnlBarra
            //
            pnlBarra.BackColor = System.Drawing.Color.FromArgb(24, 24, 27);
            pnlBarra.Controls.Add(lblTitulo);
            pnlBarra.Controls.Add(btnAtras);
            pnlBarra.Dock = System.Windows.Forms.DockStyle.Top;
            pnlBarra.Location = new System.Drawing.Point(0, 0);
            pnlBarra.Name = "pnlBarra";
            pnlBarra.Size = new System.Drawing.Size(1100, 64);
            pnlBarra.TabIndex = 0;
            //
            // btnAtras
            //
            btnAtras.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAtras.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(63, 63, 70);
            btnAtras.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(39, 39, 42);
            btnAtras.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAtras.ForeColor = System.Drawing.Color.White;
            btnAtras.Location = new System.Drawing.Point(24, 14);
            btnAtras.Name = "btnAtras";
            btnAtras.Size = new System.Drawing.Size(100, 36);
            btnAtras.TabIndex = 0;
            btnAtras.Text = "←  Atrás";
            btnAtras.UseVisualStyleBackColor = false;
            btnAtras.Visible = false;
            btnAtras.Click += btnAtras_Click;
            //
            // lblTitulo
            //
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            lblTitulo.ForeColor = System.Drawing.Color.White;
            lblTitulo.Location = new System.Drawing.Point(24, 16);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(70, 32);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Inicio";
            //
            // pnlContenido
            //
            pnlContenido.BackColor = System.Drawing.Color.FromArgb(244, 244, 245);
            pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlContenido.Location = new System.Drawing.Point(0, 64);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new System.Windows.Forms.Padding(24);
            pnlContenido.Size = new System.Drawing.Size(1100, 636);
            pnlContenido.TabIndex = 1;
            //
            // FormPrincipal
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(244, 244, 245);
            ClientSize = new System.Drawing.Size(1100, 700);
            Controls.Add(pnlContenido);
            Controls.Add(pnlBarra);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            MinimumSize = new System.Drawing.Size(1118, 747);
            Name = "FormPrincipal";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "FyTable · Reserva tu mesa en segundos";
            Load += FormPrincipal_Load;
            pnlBarra.ResumeLayout(false);
            pnlBarra.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlBarra;
        private System.Windows.Forms.Button btnAtras;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel pnlContenido;
    }
}
