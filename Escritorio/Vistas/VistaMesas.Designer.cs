namespace ReservasRestaurante.Escritorio.Vistas
{
    partial class VistaMesas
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
            pnlFormulario = new System.Windows.Forms.Panel();
            btnEliminar = new System.Windows.Forms.Button();
            btnNuevo = new System.Windows.Forms.Button();
            btnGuardar = new System.Windows.Forms.Button();
            cboUbicacion = new System.Windows.Forms.ComboBox();
            lblUbicacion = new System.Windows.Forms.Label();
            nudCapacidad = new System.Windows.Forms.NumericUpDown();
            lblCapacidad = new System.Windows.Forms.Label();
            nudNumero = new System.Windows.Forms.NumericUpDown();
            lblNumero = new System.Windows.Forms.Label();
            lblModo = new System.Windows.Forms.Label();
            txtBuscar = new System.Windows.Forms.TextBox();
            dgvMesas = new System.Windows.Forms.DataGridView();
            lblTotal = new System.Windows.Forms.Label();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCapacidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNumero).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMesas).BeginInit();
            SuspendLayout();
            //
            // pnlFormulario
            //
            pnlFormulario.BackColor = System.Drawing.Color.White;
            pnlFormulario.Controls.Add(btnEliminar);
            pnlFormulario.Controls.Add(btnNuevo);
            pnlFormulario.Controls.Add(btnGuardar);
            pnlFormulario.Controls.Add(cboUbicacion);
            pnlFormulario.Controls.Add(lblUbicacion);
            pnlFormulario.Controls.Add(nudCapacidad);
            pnlFormulario.Controls.Add(lblCapacidad);
            pnlFormulario.Controls.Add(nudNumero);
            pnlFormulario.Controls.Add(lblNumero);
            pnlFormulario.Controls.Add(lblModo);
            pnlFormulario.Location = new System.Drawing.Point(0, 0);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Size = new System.Drawing.Size(300, 436);
            pnlFormulario.TabIndex = 0;
            //
            // lblModo
            //
            lblModo.AutoSize = true;
            lblModo.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            lblModo.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            lblModo.Location = new System.Drawing.Point(20, 20);
            lblModo.Name = "lblModo";
            lblModo.Size = new System.Drawing.Size(110, 28);
            lblModo.TabIndex = 0;
            lblModo.Text = "Nueva mesa";
            //
            // lblNumero
            //
            lblNumero.AutoSize = true;
            lblNumero.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblNumero.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            lblNumero.Location = new System.Drawing.Point(20, 64);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new System.Drawing.Size(61, 20);
            lblNumero.TabIndex = 1;
            lblNumero.Text = "Número";
            //
            // nudNumero
            //
            nudNumero.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            nudNumero.Location = new System.Drawing.Point(20, 88);
            nudNumero.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            nudNumero.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudNumero.Name = "nudNumero";
            nudNumero.Size = new System.Drawing.Size(260, 30);
            nudNumero.TabIndex = 2;
            nudNumero.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblCapacidad
            //
            lblCapacidad.AutoSize = true;
            lblCapacidad.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblCapacidad.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            lblCapacidad.Location = new System.Drawing.Point(20, 130);
            lblCapacidad.Name = "lblCapacidad";
            lblCapacidad.Size = new System.Drawing.Size(76, 20);
            lblCapacidad.TabIndex = 3;
            lblCapacidad.Text = "Capacidad";
            //
            // nudCapacidad
            //
            nudCapacidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            nudCapacidad.Location = new System.Drawing.Point(20, 154);
            nudCapacidad.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudCapacidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCapacidad.Name = "nudCapacidad";
            nudCapacidad.Size = new System.Drawing.Size(260, 30);
            nudCapacidad.TabIndex = 4;
            nudCapacidad.Value = new decimal(new int[] { 4, 0, 0, 0 });
            //
            // lblUbicacion
            //
            lblUbicacion.AutoSize = true;
            lblUbicacion.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblUbicacion.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            lblUbicacion.Location = new System.Drawing.Point(20, 196);
            lblUbicacion.Name = "lblUbicacion";
            lblUbicacion.Size = new System.Drawing.Size(74, 20);
            lblUbicacion.TabIndex = 5;
            lblUbicacion.Text = "Ubicación";
            //
            // cboUbicacion
            //
            cboUbicacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cboUbicacion.FormattingEnabled = true;
            cboUbicacion.Items.AddRange(new object[] { "Terraza", "Salón", "Privado", "Barra" });
            cboUbicacion.Location = new System.Drawing.Point(20, 220);
            cboUbicacion.Name = "cboUbicacion";
            cboUbicacion.Size = new System.Drawing.Size(260, 31);
            cboUbicacion.TabIndex = 6;
            //
            // btnGuardar
            //
            btnGuardar.BackColor = System.Drawing.Color.FromArgb(24, 24, 27);
            btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(39, 39, 42);
            btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGuardar.ForeColor = System.Drawing.Color.White;
            btnGuardar.Location = new System.Drawing.Point(20, 280);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new System.Drawing.Size(260, 40);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            //
            // btnNuevo
            //
            btnNuevo.BackColor = System.Drawing.Color.White;
            btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;
            btnNuevo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(212, 212, 216);
            btnNuevo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 244, 245);
            btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnNuevo.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            btnNuevo.Location = new System.Drawing.Point(20, 328);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new System.Drawing.Size(260, 40);
            btnNuevo.TabIndex = 8;
            btnNuevo.Text = "Nueva mesa";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            //
            // btnEliminar
            //
            btnEliminar.BackColor = System.Drawing.Color.White;
            btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEliminar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(252, 165, 165);
            btnEliminar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminar.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnEliminar.Location = new System.Drawing.Point(20, 376);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new System.Drawing.Size(260, 40);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            //
            // txtBuscar
            //
            txtBuscar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtBuscar.Location = new System.Drawing.Point(324, 0);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar por número o ubicación";
            txtBuscar.Size = new System.Drawing.Size(728, 30);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            //
            // dgvMesas
            //
            dgvMesas.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvMesas.Location = new System.Drawing.Point(324, 44);
            dgvMesas.Name = "dgvMesas";
            dgvMesas.Size = new System.Drawing.Size(728, 512);
            dgvMesas.TabIndex = 2;
            dgvMesas.CellClick += dgvMesas_CellClick;
            //
            // lblTotal
            //
            lblTotal.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            lblTotal.AutoSize = true;
            lblTotal.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblTotal.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            lblTotal.Location = new System.Drawing.Point(324, 566);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new System.Drawing.Size(0, 20);
            lblTotal.TabIndex = 3;
            //
            // VistaMesas
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(244, 244, 245);
            Controls.Add(lblTotal);
            Controls.Add(dgvMesas);
            Controls.Add(txtBuscar);
            Controls.Add(pnlFormulario);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "VistaMesas";
            Size = new System.Drawing.Size(1052, 588);
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudCapacidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNumero).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMesas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.NumericUpDown nudNumero;
        private System.Windows.Forms.Label lblCapacidad;
        private System.Windows.Forms.NumericUpDown nudCapacidad;
        private System.Windows.Forms.Label lblUbicacion;
        private System.Windows.Forms.ComboBox cboUbicacion;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvMesas;
        private System.Windows.Forms.Label lblTotal;
    }
}
