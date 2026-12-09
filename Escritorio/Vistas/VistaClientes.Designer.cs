namespace ReservasRestaurante.Escritorio.Vistas
{
    partial class VistaClientes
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
            txtTelefono = new System.Windows.Forms.TextBox();
            lblTelefono = new System.Windows.Forms.Label();
            txtNombre = new System.Windows.Forms.TextBox();
            lblNombre = new System.Windows.Forms.Label();
            txtCedula = new System.Windows.Forms.TextBox();
            lblCedula = new System.Windows.Forms.Label();
            lblModo = new System.Windows.Forms.Label();
            txtBuscar = new System.Windows.Forms.TextBox();
            dgvClientes = new System.Windows.Forms.DataGridView();
            lblTotal = new System.Windows.Forms.Label();
            pnlFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            SuspendLayout();
            //
            // pnlFormulario
            //
            pnlFormulario.BackColor = System.Drawing.Color.White;
            pnlFormulario.Controls.Add(btnEliminar);
            pnlFormulario.Controls.Add(btnNuevo);
            pnlFormulario.Controls.Add(btnGuardar);
            pnlFormulario.Controls.Add(txtTelefono);
            pnlFormulario.Controls.Add(lblTelefono);
            pnlFormulario.Controls.Add(txtNombre);
            pnlFormulario.Controls.Add(lblNombre);
            pnlFormulario.Controls.Add(txtCedula);
            pnlFormulario.Controls.Add(lblCedula);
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
            lblModo.Size = new System.Drawing.Size(126, 28);
            lblModo.TabIndex = 0;
            lblModo.Text = "Nuevo cliente";
            //
            // lblCedula
            //
            lblCedula.AutoSize = true;
            lblCedula.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblCedula.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            lblCedula.Location = new System.Drawing.Point(20, 64);
            lblCedula.Name = "lblCedula";
            lblCedula.Size = new System.Drawing.Size(135, 20);
            lblCedula.TabIndex = 1;
            lblCedula.Text = "Cédula (11 dígitos)";
            //
            // txtCedula
            //
            txtCedula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtCedula.Location = new System.Drawing.Point(20, 88);
            txtCedula.MaxLength = 11;
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new System.Drawing.Size(260, 30);
            txtCedula.TabIndex = 2;
            txtCedula.KeyPress += SoloDigitos_KeyPress;
            //
            // lblNombre
            //
            lblNombre.AutoSize = true;
            lblNombre.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblNombre.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            lblNombre.Location = new System.Drawing.Point(20, 130);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new System.Drawing.Size(64, 20);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre";
            //
            // txtNombre
            //
            txtNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtNombre.Location = new System.Drawing.Point(20, 154);
            txtNombre.MaxLength = 100;
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new System.Drawing.Size(260, 30);
            txtNombre.TabIndex = 4;
            //
            // lblTelefono
            //
            lblTelefono.AutoSize = true;
            lblTelefono.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblTelefono.ForeColor = System.Drawing.Color.FromArgb(113, 113, 122);
            lblTelefono.Location = new System.Drawing.Point(20, 196);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new System.Drawing.Size(145, 20);
            lblTelefono.TabIndex = 5;
            lblTelefono.Text = "Teléfono (10 dígitos)";
            //
            // txtTelefono
            //
            txtTelefono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtTelefono.Location = new System.Drawing.Point(20, 220);
            txtTelefono.MaxLength = 10;
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new System.Drawing.Size(260, 30);
            txtTelefono.TabIndex = 6;
            txtTelefono.KeyPress += SoloDigitos_KeyPress;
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
            btnNuevo.Text = "Nuevo cliente";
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
            txtBuscar.PlaceholderText = "Buscar por cédula, nombre o teléfono";
            txtBuscar.Size = new System.Drawing.Size(728, 30);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            //
            // dgvClientes
            //
            dgvClientes.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            dgvClientes.Location = new System.Drawing.Point(324, 44);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.Size = new System.Drawing.Size(728, 512);
            dgvClientes.TabIndex = 2;
            dgvClientes.CellClick += dgvClientes_CellClick;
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
            // VistaClientes
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.FromArgb(244, 244, 245);
            Controls.Add(lblTotal);
            Controls.Add(dgvClientes);
            Controls.Add(txtBuscar);
            Controls.Add(pnlFormulario);
            Font = new System.Drawing.Font("Segoe UI", 10F);
            Name = "VistaClientes";
            Size = new System.Drawing.Size(1052, 588);
            pnlFormulario.ResumeLayout(false);
            pnlFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlFormulario;
        private System.Windows.Forms.Label lblModo;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.TextBox txtCedula;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.DataGridView dgvClientes;
        private System.Windows.Forms.Label lblTotal;
    }
}
