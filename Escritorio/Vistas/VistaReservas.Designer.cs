namespace ReservasRestaurante.Escritorio.Vistas
{
    partial class VistaReservas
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
            btnCancelarReserva = new System.Windows.Forms.Button();
            btnNuevo = new System.Windows.Forms.Button();
            btnGuardar = new System.Windows.Forms.Button();
            nudPersonas = new System.Windows.Forms.NumericUpDown();
            lblPersonas = new System.Windows.Forms.Label();
            dtpFecha = new System.Windows.Forms.DateTimePicker();
            lblFecha = new System.Windows.Forms.Label();
            cboMesa = new System.Windows.Forms.ComboBox();
            lblMesa = new System.Windows.Forms.Label();
            cboCliente = new System.Windows.Forms.ComboBox();
            lblCliente = new System.Windows.Forms.Label();
            lblModo = new System.Windows.Forms.Label();
            cboEstado = new System.Windows.Forms.ComboBox();
            chkDia = new System.Windows.Forms.CheckBox();
            dtpDia = new System.Windows.Forms.DateTimePicker();
            txtBuscar = new System.Windows.Forms.TextBox();
            dgvReservas = new System.Windows.Forms.DataGridView();
            lblTotal = new System.Windows.Forms.Label();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPersonas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            SuspendLayout();
            //
            // pnlFormulario
            //
            pnlFormulario.BackColor = System.Drawing.Color.White;
            pnlFormulario.Controls.Add(btnEliminar);
            pnlFormulario.Controls.Add(btnCancelarReserva);
            pnlFormulario.Controls.Add(btnNuevo);
            pnlFormulario.Controls.Add(btnGuardar);
            pnlFormulario.Controls.Add(nudPersonas);
            pnlFormulario.Controls.Add(lblPersonas);
            pnlFormulario.Controls.Add(dtpFecha);
            pnlFormulario.Controls.Add(lblFecha);
            pnlFormulario.Controls.Add(cboMesa);
            pnlFormulario.Controls.Add(lblMesa);
            pnlFormulario.Controls.Add(cboCliente);
            pnlFormulario.Controls.Add(lblCliente);
            pnlFormulario.Controls.Add(lblModo);
            pnlFormulario.Location = new System.Drawing.Point(0, 0);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Size = new System.Drawing.Size(300, 446);
            pnlFormulario.TabIndex = 0;
            //
            // lblModo
            //
            lblModo.AutoSize = true;
            lblModo.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            lblModo.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            lblModo.Location = new System.Drawing.Point(20, 20);
            lblModo.Name = "lblModo";
            lblModo.Size = new System.Drawing.Size(130, 28);
            lblModo.TabIndex = 0;
            lblModo.Text = "Nueva reserva";
            //
            // lblCliente
            //
            lblCliente.AutoSize = true;
            lblCliente.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblCliente.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            lblCliente.Location = new System.Drawing.Point(20, 64);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new System.Drawing.Size(55, 20);
            lblCliente.TabIndex = 1;
            lblCliente.Text = "Cliente";
            //
            // cboCliente
            //
            cboCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cboCliente.FormattingEnabled = true;
            cboCliente.Location = new System.Drawing.Point(20, 88);
            cboCliente.Name = "cboCliente";
            cboCliente.Size = new System.Drawing.Size(260, 31);
            cboCliente.TabIndex = 2;
            //
            // lblMesa
            //
            lblMesa.AutoSize = true;
            lblMesa.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblMesa.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            lblMesa.Location = new System.Drawing.Point(20, 130);
            lblMesa.Name = "lblMesa";
            lblMesa.Size = new System.Drawing.Size(42, 20);
            lblMesa.TabIndex = 3;
            lblMesa.Text = "Mesa";
            //
            // cboMesa
            //
            cboMesa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboMesa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cboMesa.FormattingEnabled = true;
            cboMesa.Location = new System.Drawing.Point(20, 154);
            cboMesa.Name = "cboMesa";
            cboMesa.Size = new System.Drawing.Size(260, 31);
            cboMesa.TabIndex = 4;
            //
            // lblFecha
            //
            lblFecha.AutoSize = true;
            lblFecha.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblFecha.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            lblFecha.Location = new System.Drawing.Point(20, 196);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new System.Drawing.Size(92, 20);
            lblFecha.TabIndex = 5;
            lblFecha.Text = "Fecha y hora";
            //
            // dtpFecha
            //
            dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            dtpFecha.Location = new System.Drawing.Point(20, 220);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new System.Drawing.Size(260, 30);
            dtpFecha.TabIndex = 6;
            //
            // lblPersonas
            //
            lblPersonas.AutoSize = true;
            lblPersonas.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblPersonas.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            lblPersonas.Location = new System.Drawing.Point(20, 262);
            lblPersonas.Name = "lblPersonas";
            lblPersonas.Size = new System.Drawing.Size(68, 20);
            lblPersonas.TabIndex = 7;
            lblPersonas.Text = "Personas";
            //
            // nudPersonas
            //
            nudPersonas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            nudPersonas.Location = new System.Drawing.Point(20, 286);
            nudPersonas.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudPersonas.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPersonas.Name = "nudPersonas";
            nudPersonas.Size = new System.Drawing.Size(260, 30);
            nudPersonas.TabIndex = 8;
            nudPersonas.Value = new decimal(new int[] { 2, 0, 0, 0 });
            //
            // btnGuardar
            //
            btnGuardar.BackColor = System.Drawing.Color.FromArgb(24, 24, 27);
            btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(39, 39, 42);
            btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGuardar.ForeColor = System.Drawing.Color.White;
            btnGuardar.Location = new System.Drawing.Point(20, 336);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new System.Drawing.Size(125, 40);
            btnGuardar.TabIndex = 9;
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
            btnNuevo.Location = new System.Drawing.Point(155, 336);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new System.Drawing.Size(125, 40);
            btnNuevo.TabIndex = 10;
            btnNuevo.Text = "Nueva";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            //
            // btnCancelarReserva
            //
            btnCancelarReserva.BackColor = System.Drawing.Color.White;
            btnCancelarReserva.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCancelarReserva.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(212, 212, 216);
            btnCancelarReserva.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(244, 244, 245);
            btnCancelarReserva.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancelarReserva.ForeColor = System.Drawing.Color.FromArgb(24, 24, 27);
            btnCancelarReserva.Location = new System.Drawing.Point(20, 386);
            btnCancelarReserva.Name = "btnCancelarReserva";
            btnCancelarReserva.Size = new System.Drawing.Size(125, 40);
            btnCancelarReserva.TabIndex = 11;
            btnCancelarReserva.Text = "Cancelar";
            btnCancelarReserva.UseVisualStyleBackColor = false;
            btnCancelarReserva.Click += btnCancelarReserva_Click;
            //
            // btnEliminar
            //
            btnEliminar.BackColor = System.Drawing.Color.White;
            btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            btnEliminar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(252, 165, 165);
            btnEliminar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnEliminar.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
            btnEliminar.Location = new System.Drawing.Point(155, 386);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new System.Drawing.Size(125, 40);
            btnEliminar.TabIndex = 12;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            //
            // cboEstado
            //
            cboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboEstado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            cboEstado.FormattingEnabled = true;
            cboEstado.Items.AddRange(new object[] { "Todas las reservas", "Activas", "Canceladas" });
            cboEstado.Location = new System.Drawing.Point(324, 0);
            cboEstado.Name = "cboEstado";
            cboEstado.Size = new System.Drawing.Size(170, 31);
            cboEstado.TabIndex = 1;
            cboEstado.SelectedIndexChanged += Filtro_Changed;
            //
            // chkDia
            //
            chkDia.AutoSize = true;
            chkDia.Location = new System.Drawing.Point(512, 3);
            chkDia.Name = "chkDia";
            chkDia.Size = new System.Drawing.Size(106, 27);
            chkDia.TabIndex = 2;
            chkDia.Text = "Solo el día";
            chkDia.UseVisualStyleBackColor = true;
            chkDia.CheckedChanged += Filtro_Changed;
            //
            // dtpDia
            //
            dtpDia.Enabled = false;
            dtpDia.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpDia.Location = new System.Drawing.Point(625, 0);
            dtpDia.Name = "dtpDia";
            dtpDia.Size = new System.Drawing.Size(150, 30);
            dtpDia.TabIndex = 3;
            dtpDia.ValueChanged += Filtro_Changed;
            //
            // txtBuscar
            //
            txtBuscar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtBuscar.Location = new System.Drawing.Point(791, 0);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar cliente o cédula";
            txtBuscar.Size = new System.Drawing.Size(261, 30);
            txtBuscar.TabIndex = 4;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            //
            // dgvReservas
            //
            dgvReservas.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvReservas.Location = new System.Drawing.Point(324, 44);
            dgvReservas.Name = "dgvReservas";
            dgvReservas.Size = new System.Drawing.Size(728, 512);
            dgvReservas.TabIndex = 5;
            dgvReservas.CellClick += dgvReservas_CellClick;
            dgvReservas.DataBindingComplete += dgvReservas_DataBindingComplete;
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
            lblTotal.TabIndex = 6;
            //
            // VistaReservas
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(244, 244, 245);
            Controls.Add(lblTotal);
            Controls.Add(dgvReservas);
            Controls.Add(txtBuscar);
            Controls.Add(dtpDia);
            Controls.Add(chkDia);
            Controls.Add(cboEstado);
            Controls.Add(pnlFormulario);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "VistaReservas";
            Size = new System.Drawing.Size(1052, 588);
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPersonas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.ComboBox cboCliente;
        private System.Windows.Forms.Label lblMesa;
        private System.Windows.Forms.ComboBox cboMesa;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblPersonas;
        private System.Windows.Forms.NumericUpDown nudPersonas;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnCancelarReserva;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.ComboBox cboEstado;
        private System.Windows.Forms.CheckBox chkDia;
        private System.Windows.Forms.DateTimePicker dtpDia;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvReservas;
        private System.Windows.Forms.Label lblTotal;
    }
}
