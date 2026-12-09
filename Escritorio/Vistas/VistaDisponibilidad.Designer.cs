namespace ReservasRestaurante.Escritorio.Vistas
{
    partial class VistaDisponibilidad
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            lblFecha = new System.Windows.Forms.Label();
            dtpFecha = new System.Windows.Forms.DateTimePicker();
            lblPersonas = new System.Windows.Forms.Label();
            nudPersonas = new System.Windows.Forms.NumericUpDown();
            btnConsultar = new System.Windows.Forms.Button();
            dgvMesas = new System.Windows.Forms.DataGridView();
            lblResultado = new System.Windows.Forms.Label();
            btnReservar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)nudPersonas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMesas).BeginInit();
            SuspendLayout();
            //
            // lblFecha
            //
            lblFecha.AutoSize = true;
            lblFecha.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblFecha.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            lblFecha.Location = new System.Drawing.Point(0, 0);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new System.Drawing.Size(92, 20);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha y hora";
            //
            // dtpFecha
            //
            dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpFecha.Location = new System.Drawing.Point(0, 24);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new System.Drawing.Size(220, 30);
            dtpFecha.TabIndex = 1;
            //
            // lblPersonas
            //
            lblPersonas.AutoSize = true;
            lblPersonas.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblPersonas.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            lblPersonas.Location = new System.Drawing.Point(236, 0);
            lblPersonas.Name = "lblPersonas";
            lblPersonas.Size = new System.Drawing.Size(68, 20);
            lblPersonas.TabIndex = 2;
            lblPersonas.Text = "Personas";
            //
            // nudPersonas
            //
            nudPersonas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            nudPersonas.Location = new System.Drawing.Point(236, 24);
            nudPersonas.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudPersonas.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPersonas.Name = "nudPersonas";
            nudPersonas.Size = new System.Drawing.Size(100, 30);
            nudPersonas.TabIndex = 3;
            nudPersonas.Value = new decimal(new int[] { 2, 0, 0, 0 });
            //
            // btnConsultar
            //
            btnConsultar.BackColor = System.Drawing.Color.FromArgb(24, 24, 27);
            btnConsultar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnConsultar.FlatAppearance.BorderSize = 0;
            btnConsultar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(39, 39, 42);
            btnConsultar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnConsultar.ForeColor = System.Drawing.Color.White;
            btnConsultar.Location = new System.Drawing.Point(352, 22);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new System.Drawing.Size(160, 34);
            btnConsultar.TabIndex = 4;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            //
            // dgvMesas
            //
            dgvMesas.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvMesas.Location = new System.Drawing.Point(0, 72);
            dgvMesas.Name = "dgvMesas";
            dgvMesas.Size = new System.Drawing.Size(1052, 444);
            dgvMesas.TabIndex = 5;
            //
            // lblResultado
            //
            lblResultado.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblResultado.AutoSize = true;
            lblResultado.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblResultado.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            lblResultado.Location = new System.Drawing.Point(0, 538);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new System.Drawing.Size(305, 20);
            lblResultado.TabIndex = 6;
            lblResultado.Text = "Elija fecha, hora y personas, y pulse Consultar.";
            //
            // btnReservar
            //
            btnReservar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            btnReservar.BackColor = System.Drawing.Color.FromArgb(24, 24, 27);
            btnReservar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnReservar.Enabled = false;
            btnReservar.FlatAppearance.BorderSize = 0;
            btnReservar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(39, 39, 42);
            btnReservar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnReservar.ForeColor = System.Drawing.Color.White;
            btnReservar.Location = new System.Drawing.Point(852, 528);
            btnReservar.Name = "btnReservar";
            btnReservar.Size = new System.Drawing.Size(200, 40);
            btnReservar.TabIndex = 7;
            btnReservar.Text = "Reservar mesa  →";
            btnReservar.UseVisualStyleBackColor = false;
            btnReservar.Click += btnReservar_Click;
            //
            // VistaDisponibilidad
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(244, 244, 245);
            Controls.Add(btnReservar);
            Controls.Add(lblResultado);
            Controls.Add(dgvMesas);
            Controls.Add(btnConsultar);
            Controls.Add(nudPersonas);
            Controls.Add(lblPersonas);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "VistaDisponibilidad";
            Size = new System.Drawing.Size(1052, 588);
            ((System.ComponentModel.ISupportInitialize)nudPersonas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMesas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblPersonas;
        private System.Windows.Forms.NumericUpDown nudPersonas;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.DataGridView dgvMesas;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Button btnReservar;
    }
}
