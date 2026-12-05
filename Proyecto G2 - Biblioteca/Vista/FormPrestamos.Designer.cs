namespace Proyecto_G2___Yandry_Cepeda.Vistas
{
    partial class FormPrestamos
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
            grpDatosPrestamo = new GroupBox();
            lblCedula = new Label();
            txtCedula = new TextBox();
            lblLibro = new Label();
            txtLibro = new TextBox();
            btnPrestar = new Button();
            btnDevolver = new Button();
            btnBorrar = new Button();
            btnHistorial = new Button();
            grpHistorial = new GroupBox();
            dgvHistorial = new DataGridView();
            colCedula = new DataGridViewTextBoxColumn();
            colLibro = new DataGridViewTextBoxColumn();
            colFechaPrestamo = new DataGridViewTextBoxColumn();
            colFechaDevolucion = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            grpDatosPrestamo.SuspendLayout();
            grpHistorial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
            SuspendLayout();
            // 
            // grpDatosPrestamo
            // 
            grpDatosPrestamo.BackColor = Color.White;
            grpDatosPrestamo.Controls.Add(lblCedula);
            grpDatosPrestamo.Controls.Add(txtCedula);
            grpDatosPrestamo.Controls.Add(lblLibro);
            grpDatosPrestamo.Controls.Add(txtLibro);
            grpDatosPrestamo.Controls.Add(btnPrestar);
            grpDatosPrestamo.Controls.Add(btnDevolver);
            grpDatosPrestamo.Controls.Add(btnBorrar);
            grpDatosPrestamo.Controls.Add(btnHistorial);
            grpDatosPrestamo.ForeColor = Color.FromArgb(43, 43, 43);
            grpDatosPrestamo.Location = new Point(20, 20);
            grpDatosPrestamo.Name = "grpDatosPrestamo";
            grpDatosPrestamo.Size = new Size(820, 180);
            grpDatosPrestamo.TabIndex = 0;
            grpDatosPrestamo.TabStop = false;
            grpDatosPrestamo.Text = "Gestión de Préstamos";
            // 
            // lblCedula
            // 
            lblCedula.AutoSize = true;
            lblCedula.ForeColor = Color.FromArgb(43, 43, 43);
            lblCedula.Location = new Point(40, 45);
            lblCedula.Name = "lblCedula";
            lblCedula.Size = new Size(110, 23);
            lblCedula.TabIndex = 0;
            lblCedula.Text = "Cédula / DNI";
            // 
            // txtCedula
            // 
            txtCedula.BackColor = Color.White;
            txtCedula.ForeColor = Color.FromArgb(43, 43, 43);
            txtCedula.Location = new Point(160, 42);
            txtCedula.Name = "txtCedula";
            txtCedula.Size = new Size(250, 30);
            txtCedula.TabIndex = 1;
            // 
            // lblLibro
            // 
            lblLibro.AutoSize = true;
            lblLibro.ForeColor = Color.FromArgb(43, 43, 43);
            lblLibro.Location = new Point(40, 95);
            lblLibro.Name = "lblLibro";
            lblLibro.Size = new Size(120, 23);
            lblLibro.TabIndex = 2;
            lblLibro.Text = "Libro Prestado";
            // 
            // txtLibro
            // 
            txtLibro.BackColor = Color.White;
            txtLibro.ForeColor = Color.FromArgb(43, 43, 43);
            txtLibro.Location = new Point(160, 92);
            txtLibro.Name = "txtLibro";
            txtLibro.Size = new Size(250, 30);
            txtLibro.TabIndex = 3;
            // 
            // btnPrestar
            // 
            btnPrestar.BackColor = Color.FromArgb(31, 58, 95);
            btnPrestar.Cursor = Cursors.Hand;
            btnPrestar.FlatAppearance.BorderSize = 0;
            btnPrestar.FlatStyle = FlatStyle.Flat;
            btnPrestar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPrestar.ForeColor = Color.White;
            btnPrestar.Location = new Point(450, 35);
            btnPrestar.Name = "btnPrestar";
            btnPrestar.Size = new Size(160, 38);
            btnPrestar.TabIndex = 4;
            btnPrestar.Text = "PRESTAR";
            btnPrestar.UseVisualStyleBackColor = false;
            // 
            // btnDevolver
            // 
            btnDevolver.BackColor = Color.FromArgb(184, 137, 59);
            btnDevolver.Cursor = Cursors.Hand;
            btnDevolver.FlatAppearance.BorderSize = 0;
            btnDevolver.FlatStyle = FlatStyle.Flat;
            btnDevolver.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDevolver.ForeColor = Color.White;
            btnDevolver.Location = new Point(620, 35);
            btnDevolver.Name = "btnDevolver";
            btnDevolver.Size = new Size(160, 38);
            btnDevolver.TabIndex = 5;
            btnDevolver.Text = "DEVOLVER";
            btnDevolver.UseVisualStyleBackColor = false;
            // 
            // btnBorrar
            // 
            btnBorrar.BackColor = Color.FromArgb(166, 61, 64);
            btnBorrar.Cursor = Cursors.Hand;
            btnBorrar.FlatAppearance.BorderSize = 0;
            btnBorrar.FlatStyle = FlatStyle.Flat;
            btnBorrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnBorrar.ForeColor = Color.White;
            btnBorrar.Location = new Point(450, 85);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(160, 38);
            btnBorrar.TabIndex = 6;
            btnBorrar.Text = "BORRAR";
            btnBorrar.UseVisualStyleBackColor = false;
            // 
            // btnHistorial
            // 
            btnHistorial.BackColor = Color.FromArgb(107, 114, 128);
            btnHistorial.Cursor = Cursors.Hand;
            btnHistorial.FlatAppearance.BorderSize = 0;
            btnHistorial.FlatStyle = FlatStyle.Flat;
            btnHistorial.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHistorial.ForeColor = Color.White;
            btnHistorial.Location = new Point(620, 85);
            btnHistorial.Name = "btnHistorial";
            btnHistorial.Size = new Size(160, 38);
            btnHistorial.TabIndex = 7;
            btnHistorial.Text = "HISTORIAL";
            btnHistorial.UseVisualStyleBackColor = false;
            // 
            // grpHistorial
            // 
            grpHistorial.BackColor = Color.White;
            grpHistorial.Controls.Add(dgvHistorial);
            grpHistorial.ForeColor = Color.FromArgb(43, 43, 43);
            grpHistorial.Location = new Point(20, 215);
            grpHistorial.Name = "grpHistorial";
            grpHistorial.Padding = new Padding(10);
            grpHistorial.Size = new Size(820, 350);
            grpHistorial.TabIndex = 1;
            grpHistorial.TabStop = false;
            grpHistorial.Text = "Historial de Préstamos";
            // 
            // dgvHistorial
            // 
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistorial.BackgroundColor = Color.FromArgb(246, 241, 231);
            dgvHistorial.BorderStyle = BorderStyle.None;
            dgvHistorial.ColumnHeadersHeight = 32;
            dgvHistorial.Columns.AddRange(new DataGridViewColumn[] { colCedula, colLibro, colFechaPrestamo, colFechaDevolucion, colEstado });
            dgvHistorial.Dock = DockStyle.Fill;
            dgvHistorial.Location = new Point(10, 33);
            dgvHistorial.MultiSelect = false;
            dgvHistorial.Name = "dgvHistorial";
            dgvHistorial.ReadOnly = true;
            dgvHistorial.RowHeadersVisible = false;
            dgvHistorial.RowHeadersWidth = 51;
            dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistorial.Size = new Size(800, 307);
            dgvHistorial.TabIndex = 0;
            // 
            // colCedula
            // 
            colCedula.HeaderText = "Cédula/DNI";
            colCedula.MinimumWidth = 6;
            colCedula.Name = "colCedula";
            colCedula.ReadOnly = true;
            // 
            // colLibro
            // 
            colLibro.HeaderText = "Libro";
            colLibro.MinimumWidth = 6;
            colLibro.Name = "colLibro";
            colLibro.ReadOnly = true;
            // 
            // colFechaPrestamo
            // 
            colFechaPrestamo.HeaderText = "Fecha Préstamo";
            colFechaPrestamo.MinimumWidth = 6;
            colFechaPrestamo.Name = "colFechaPrestamo";
            colFechaPrestamo.ReadOnly = true;
            // 
            // colFechaDevolucion
            // 
            colFechaDevolucion.HeaderText = "Fecha Devolución";
            colFechaDevolucion.MinimumWidth = 6;
            colFechaDevolucion.Name = "colFechaDevolucion";
            colFechaDevolucion.ReadOnly = true;
            // 
            // colEstado
            // 
            colEstado.HeaderText = "Estado";
            colEstado.MinimumWidth = 6;
            colEstado.Name = "colEstado";
            colEstado.ReadOnly = true;
            // 
            // FormPrestamos
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 241, 231);
            ClientSize = new Size(1201, 840);
            Controls.Add(grpHistorial);
            Controls.Add(grpDatosPrestamo);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormPrestamos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Prestamos y Devoluciones";
            Load += FormPrestamos_Load;
            grpDatosPrestamo.ResumeLayout(false);
            grpDatosPrestamo.PerformLayout();
            grpHistorial.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpDatosPrestamo;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.TextBox txtCedula;
        private System.Windows.Forms.Label lblLibro;
        private System.Windows.Forms.TextBox txtLibro;
        private System.Windows.Forms.Button btnPrestar;
        private System.Windows.Forms.Button btnDevolver;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Button btnHistorial;
        private System.Windows.Forms.GroupBox grpHistorial;
        private System.Windows.Forms.DataGridView dgvHistorial;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCedula;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLibro;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFechaPrestamo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFechaDevolucion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
    }
}