namespace Proyecto_G2___Yandry_Cepeda.Vistas
{
    partial class FormLibros
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            grpDatosLibro = new GroupBox();
            lblIsbn = new Label();
            txtIsbn = new TextBox();
            lblTitulo = new Label();
            txtTitulo = new TextBox();
            lblAutor = new Label();
            cboAutor = new ComboBox();
            lblCategoria = new Label();
            cboCategoria = new ComboBox();
            lblEditorial = new Label();
            cboEditorial = new ComboBox();
            lblFechaPublicacion = new Label();
            dtpFechaPublicacion = new DateTimePicker();
            lblEjemplares = new Label();
            nudEjemplares = new NumericUpDown();
            chkDisponible = new CheckBox();
            btnCrear = new Button();
            btnConsultar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            grpListado = new GroupBox();
            dgvLibros = new DataGridView();
            colIsbn = new DataGridViewTextBoxColumn();
            colTitulo = new DataGridViewTextBoxColumn();
            colAutor = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colEditorial = new DataGridViewTextBoxColumn();
            colEjemplares = new DataGridViewTextBoxColumn();
            button1 = new Button();
            grpDatosLibro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEjemplares).BeginInit();
            grpListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).BeginInit();
            SuspendLayout();
            // 
            // grpDatosLibro
            // 
            grpDatosLibro.Controls.Add(lblIsbn);
            grpDatosLibro.Controls.Add(txtIsbn);
            grpDatosLibro.Controls.Add(lblTitulo);
            grpDatosLibro.Controls.Add(txtTitulo);
            grpDatosLibro.Controls.Add(lblAutor);
            grpDatosLibro.Controls.Add(cboAutor);
            grpDatosLibro.Controls.Add(lblCategoria);
            grpDatosLibro.Controls.Add(cboCategoria);
            grpDatosLibro.Controls.Add(lblEditorial);
            grpDatosLibro.Controls.Add(cboEditorial);
            grpDatosLibro.Controls.Add(lblFechaPublicacion);
            grpDatosLibro.Controls.Add(dtpFechaPublicacion);
            grpDatosLibro.Controls.Add(lblEjemplares);
            grpDatosLibro.Controls.Add(nudEjemplares);
            grpDatosLibro.Controls.Add(chkDisponible);
            grpDatosLibro.Location = new Point(20, 20);
            grpDatosLibro.Name = "grpDatosLibro";
            grpDatosLibro.Size = new Size(820, 215);
            grpDatosLibro.TabIndex = 0;
            grpDatosLibro.TabStop = false;
            grpDatosLibro.Text = "Datos del libro";
            // 
            // lblIsbn
            // 
            lblIsbn.AutoSize = true;
            lblIsbn.Location = new Point(40, 43);
            lblIsbn.Name = "lblIsbn";
            lblIsbn.Size = new Size(47, 23);
            lblIsbn.TabIndex = 0;
            lblIsbn.Text = "ISBN";
            // 
            // txtIsbn
            // 
            txtIsbn.Location = new Point(160, 40);
            txtIsbn.MaxLength = 17;
            txtIsbn.Name = "txtIsbn";
            txtIsbn.Size = new Size(220, 30);
            txtIsbn.TabIndex = 1;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(40, 88);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(53, 23);
            lblTitulo.TabIndex = 2;
            lblTitulo.Text = "Título";
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(160, 85);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(220, 30);
            txtTitulo.TabIndex = 3;
            // 
            // lblAutor
            // 
            lblAutor.AutoSize = true;
            lblAutor.Location = new Point(40, 133);
            lblAutor.Name = "lblAutor";
            lblAutor.Size = new Size(53, 23);
            lblAutor.TabIndex = 4;
            lblAutor.Text = "Autor";
            // 
            // cboAutor
            // 
            cboAutor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAutor.FormattingEnabled = true;
            cboAutor.Location = new Point(160, 130);
            cboAutor.Name = "cboAutor";
            cboAutor.Size = new Size(220, 31);
            cboAutor.TabIndex = 5;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(40, 178);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(84, 23);
            lblCategoria.TabIndex = 6;
            lblCategoria.Text = "Categoría";
            // 
            // cboCategoria
            // 
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(160, 175);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(220, 31);
            cboCategoria.TabIndex = 7;
            // 
            // lblEditorial
            // 
            lblEditorial.AutoSize = true;
            lblEditorial.Location = new Point(430, 43);
            lblEditorial.Name = "lblEditorial";
            lblEditorial.Size = new Size(72, 23);
            lblEditorial.TabIndex = 8;
            lblEditorial.Text = "Editorial";
            // 
            // cboEditorial
            // 
            cboEditorial.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEditorial.FormattingEnabled = true;
            cboEditorial.Location = new Point(560, 40);
            cboEditorial.Name = "cboEditorial";
            cboEditorial.Size = new Size(220, 31);
            cboEditorial.TabIndex = 9;
            // 
            // lblFechaPublicacion
            // 
            lblFechaPublicacion.AutoSize = true;
            lblFechaPublicacion.Location = new Point(430, 88);
            lblFechaPublicacion.Name = "lblFechaPublicacion";
            lblFechaPublicacion.Size = new Size(146, 23);
            lblFechaPublicacion.TabIndex = 10;
            lblFechaPublicacion.Text = "Fecha publicación";
            // 
            // dtpFechaPublicacion
            // 
            dtpFechaPublicacion.Format = DateTimePickerFormat.Short;
            dtpFechaPublicacion.Location = new Point(560, 85);
            dtpFechaPublicacion.Name = "dtpFechaPublicacion";
            dtpFechaPublicacion.Size = new Size(220, 30);
            dtpFechaPublicacion.TabIndex = 11;
            // 
            // lblEjemplares
            // 
            lblEjemplares.AutoSize = true;
            lblEjemplares.Location = new Point(430, 133);
            lblEjemplares.Name = "lblEjemplares";
            lblEjemplares.Size = new Size(92, 23);
            lblEjemplares.TabIndex = 12;
            lblEjemplares.Text = "Ejemplares";
            // 
            // nudEjemplares
            // 
            nudEjemplares.Location = new Point(560, 130);
            nudEjemplares.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            nudEjemplares.Name = "nudEjemplares";
            nudEjemplares.Size = new Size(220, 30);
            nudEjemplares.TabIndex = 13;
            // 
            // chkDisponible
            // 
            chkDisponible.AutoSize = true;
            chkDisponible.Location = new Point(560, 177);
            chkDisponible.Name = "chkDisponible";
            chkDisponible.Size = new Size(112, 27);
            chkDisponible.TabIndex = 14;
            chkDisponible.Text = "Disponible";
            chkDisponible.UseVisualStyleBackColor = true;
            // 
            // btnCrear
            // 
            btnCrear.BackColor = Color.SteelBlue;
            btnCrear.Cursor = Cursors.Hand;
            btnCrear.FlatAppearance.BorderSize = 0;
            btnCrear.FlatStyle = FlatStyle.Flat;
            btnCrear.ForeColor = Color.White;
            btnCrear.Location = new Point(74, 275);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(125, 38);
            btnCrear.TabIndex = 1;
            btnCrear.Text = "Crear";
            btnCrear.UseVisualStyleBackColor = false;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.SteelBlue;
            btnConsultar.Cursor = Cursors.Hand;
            btnConsultar.FlatAppearance.BorderSize = 0;
            btnConsultar.FlatStyle = FlatStyle.Flat;
            btnConsultar.ForeColor = Color.White;
            btnConsultar.Location = new Point(213, 275);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(125, 38);
            btnConsultar.TabIndex = 2;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = false;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.SteelBlue;
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(352, 275);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(125, 38);
            btnActualizar.TabIndex = 3;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.SteelBlue;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(491, 275);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(125, 38);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // grpListado
            // 
            grpListado.Controls.Add(dgvLibros);
            grpListado.Location = new Point(21, 319);
            grpListado.Name = "grpListado";
            grpListado.Padding = new Padding(10);
            grpListado.Size = new Size(820, 295);
            grpListado.TabIndex = 7;
            grpListado.TabStop = false;
            grpListado.Text = "Listado de libros";
            // 
            // dgvLibros
            // 
            dgvLibros.AllowUserToAddRows = false;
            dgvLibros.AllowUserToDeleteRows = false;
            dgvLibros.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dgvLibros.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLibros.BackgroundColor = SystemColors.Window;
            dgvLibros.BorderStyle = BorderStyle.None;
            dgvLibros.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.LightSteelBlue;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvLibros.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLibros.ColumnHeadersHeight = 32;
            dgvLibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLibros.Columns.AddRange(new DataGridViewColumn[] { colIsbn, colTitulo, colAutor, colCategoria, colEditorial, colEjemplares });
            dgvLibros.Dock = DockStyle.Fill;
            dgvLibros.EnableHeadersVisualStyles = false;
            dgvLibros.Location = new Point(10, 33);
            dgvLibros.MultiSelect = false;
            dgvLibros.Name = "dgvLibros";
            dgvLibros.ReadOnly = true;
            dgvLibros.RowHeadersVisible = false;
            dgvLibros.RowHeadersWidth = 51;
            dgvLibros.RowTemplate.Height = 28;
            dgvLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLibros.Size = new Size(800, 252);
            dgvLibros.TabIndex = 0;
            // 
            // colIsbn
            // 
            colIsbn.FillWeight = 20F;
            colIsbn.HeaderText = "ISBN";
            colIsbn.MinimumWidth = 6;
            colIsbn.Name = "colIsbn";
            colIsbn.ReadOnly = true;
            // 
            // colTitulo
            // 
            colTitulo.FillWeight = 30F;
            colTitulo.HeaderText = "Título";
            colTitulo.MinimumWidth = 6;
            colTitulo.Name = "colTitulo";
            colTitulo.ReadOnly = true;
            // 
            // colAutor
            // 
            colAutor.FillWeight = 25F;
            colAutor.HeaderText = "Autor";
            colAutor.MinimumWidth = 6;
            colAutor.Name = "colAutor";
            colAutor.ReadOnly = true;
            // 
            // colCategoria
            // 
            colCategoria.FillWeight = 15F;
            colCategoria.HeaderText = "Categoría";
            colCategoria.MinimumWidth = 6;
            colCategoria.Name = "colCategoria";
            colCategoria.ReadOnly = true;
            // 
            // colEditorial
            // 
            colEditorial.FillWeight = 15F;
            colEditorial.HeaderText = "Editorial";
            colEditorial.MinimumWidth = 6;
            colEditorial.Name = "colEditorial";
            colEditorial.ReadOnly = true;
            // 
            // colEjemplares
            // 
            colEjemplares.FillWeight = 12F;
            colEjemplares.HeaderText = "Ejemplares";
            colEjemplares.MinimumWidth = 6;
            colEjemplares.Name = "colEjemplares";
            colEjemplares.ReadOnly = true;
            // 
            // button1
            // 
            button1.BackColor = Color.SteelBlue;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.White;
            button1.Location = new Point(634, 275);
            button1.Name = "button1";
            button1.Size = new Size(125, 38);
            button1.TabIndex = 8;
            button1.Text = "Limpiar";
            button1.UseVisualStyleBackColor = false;
            // 
            // FormLibros
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1201, 840);
            Controls.Add(button1);
            Controls.Add(grpListado);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnConsultar);
            Controls.Add(btnCrear);
            Controls.Add(grpDatosLibro);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLibros";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestión de Libros (CRUD)";
            Load += FormLibros_Load;
            grpDatosLibro.ResumeLayout(false);
            grpDatosLibro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEjemplares).EndInit();
            grpListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLibros).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.GroupBox grpDatosLibro;
        private System.Windows.Forms.Label lblIsbn;
        private System.Windows.Forms.TextBox txtIsbn;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.ComboBox cboAutor;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.Label lblEditorial;
        private System.Windows.Forms.ComboBox cboEditorial;
        private System.Windows.Forms.Label lblFechaPublicacion;
        private System.Windows.Forms.DateTimePicker dtpFechaPublicacion;
        private System.Windows.Forms.Label lblEjemplares;
        private System.Windows.Forms.NumericUpDown nudEjemplares;
        private System.Windows.Forms.CheckBox chkDisponible;
        private System.Windows.Forms.Button btnCrear;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.GroupBox grpListado;
        private System.Windows.Forms.DataGridView dgvLibros;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIsbn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTitulo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAutor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoria;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEditorial;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEjemplares;
        private Button button1;
    }
}
