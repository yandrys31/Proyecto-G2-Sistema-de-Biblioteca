namespace Proyecto_G2___Yandry_Cepeda.Vista.ConsultasReportesCatalogo
{
    partial class FrmCatalogos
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
            dgvCatalogo = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colTitulo = new DataGridViewTextBoxColumn();
            colAutor = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colEditorial = new DataGridViewTextBoxColumn();
            colDisponibilidad = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            label20 = new Label();
            btnBuscarLibro = new Button();
            txtBuscarLibroId = new TextBox();
            label19 = new Label();
            cmbFiltroCategoria = new ComboBox();
            label17 = new Label();
            label16 = new Label();
            btnIngresarLibro = new Button();
            btnModificarLibro = new Button();
            btnEliminarLibro = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCatalogo).BeginInit();
            SuspendLayout();
            // 
            // dgvCatalogo
            // 
            dgvCatalogo.AllowUserToAddRows = false;
            dgvCatalogo.BackgroundColor = SystemColors.Window;
            dgvCatalogo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCatalogo.Columns.AddRange(new DataGridViewColumn[] { colId, colTitulo, colAutor, colCategoria, colEditorial, colDisponibilidad, colEstado });
            dgvCatalogo.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvCatalogo.Location = new Point(47, 244);
            dgvCatalogo.Name = "dgvCatalogo";
            dgvCatalogo.RowHeadersWidth = 51;
            dgvCatalogo.Size = new Size(925, 188);
            dgvCatalogo.TabIndex = 12;
            dgvCatalogo.CellValidating += dgvCatalogo_CellValidating;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.Width = 125;
            // 
            // colTitulo
            // 
            colTitulo.HeaderText = "Titulo";
            colTitulo.MinimumWidth = 6;
            colTitulo.Name = "colTitulo";
            colTitulo.Width = 125;
            // 
            // colAutor
            // 
            colAutor.HeaderText = "Autor";
            colAutor.MinimumWidth = 6;
            colAutor.Name = "colAutor";
            colAutor.Width = 125;
            // 
            // colCategoria
            // 
            colCategoria.HeaderText = "Categoria";
            colCategoria.MinimumWidth = 6;
            colCategoria.Name = "colCategoria";
            colCategoria.Width = 125;
            // 
            // colEditorial
            // 
            colEditorial.HeaderText = "Editorial";
            colEditorial.MinimumWidth = 6;
            colEditorial.Name = "colEditorial";
            colEditorial.Width = 125;
            // 
            // colDisponibilidad
            // 
            colDisponibilidad.HeaderText = "Disponibilidad";
            colDisponibilidad.MinimumWidth = 6;
            colDisponibilidad.Name = "colDisponibilidad";
            colDisponibilidad.Width = 125;
            // 
            // colEstado
            // 
            colEstado.HeaderText = "Estado";
            colEstado.MinimumWidth = 6;
            colEstado.Name = "colEstado";
            colEstado.Width = 125;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(23, 199);
            label20.Name = "label20";
            label20.RightToLeft = RightToLeft.No;
            label20.Size = new Size(135, 20);
            label20.TabIndex = 11;
            label20.Text = "Libros Encontrados";
            // 
            // btnBuscarLibro
            // 
            btnBuscarLibro.Location = new Point(995, 37);
            btnBuscarLibro.Name = "btnBuscarLibro";
            btnBuscarLibro.Size = new Size(94, 29);
            btnBuscarLibro.TabIndex = 9;
            btnBuscarLibro.Text = "Buscar";
            btnBuscarLibro.UseVisualStyleBackColor = true;
            btnBuscarLibro.Click += btnBuscarLibro_Click;
            // 
            // txtBuscarLibroId
            // 
            txtBuscarLibroId.Location = new Point(197, 133);
            txtBuscarLibroId.Name = "txtBuscarLibroId";
            txtBuscarLibroId.Size = new Size(260, 27);
            txtBuscarLibroId.TabIndex = 8;
            txtBuscarLibroId.KeyPress += txtBuscarLibroId_KeyPress;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(23, 136);
            label19.Name = "label19";
            label19.RightToLeft = RightToLeft.No;
            label19.Size = new Size(139, 20);
            label19.TabIndex = 7;
            label19.Text = "Buscar Libro por ID:";
            // 
            // cmbFiltroCategoria
            // 
            cmbFiltroCategoria.FormattingEnabled = true;
            cmbFiltroCategoria.Location = new Point(208, 70);
            cmbFiltroCategoria.Name = "cmbFiltroCategoria";
            cmbFiltroCategoria.Size = new Size(151, 28);
            cmbFiltroCategoria.TabIndex = 4;
            cmbFiltroCategoria.SelectedIndexChanged += cmbFiltroCategoria_SelectedIndexChanged;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(23, 73);
            label17.Name = "label17";
            label17.RightToLeft = RightToLeft.No;
            label17.Size = new Size(151, 20);
            label17.TabIndex = 3;
            label17.Text = "Buscar por Categoria:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(410, 23);
            label16.Name = "label16";
            label16.RightToLeft = RightToLeft.No;
            label16.Size = new Size(157, 20);
            label16.TabIndex = 2;
            label16.Text = "Catologos y Busqueda";
            // 
            // btnIngresarLibro
            // 
            btnIngresarLibro.Location = new Point(995, 95);
            btnIngresarLibro.Name = "btnIngresarLibro";
            btnIngresarLibro.Size = new Size(94, 29);
            btnIngresarLibro.TabIndex = 13;
            btnIngresarLibro.Text = "Ingresar";
            btnIngresarLibro.UseVisualStyleBackColor = true;
            btnIngresarLibro.Click += btnIngresarLibro_Click;
            // 
            // btnModificarLibro
            // 
            btnModificarLibro.Location = new Point(995, 159);
            btnModificarLibro.Name = "btnModificarLibro";
            btnModificarLibro.Size = new Size(94, 29);
            btnModificarLibro.TabIndex = 14;
            btnModificarLibro.Text = "Modificar";
            btnModificarLibro.UseVisualStyleBackColor = true;
            btnModificarLibro.Click += btnModificarLibro_Click;
            // 
            // btnEliminarLibro
            // 
            btnEliminarLibro.Location = new Point(995, 219);
            btnEliminarLibro.Name = "btnEliminarLibro";
            btnEliminarLibro.Size = new Size(94, 29);
            btnEliminarLibro.TabIndex = 15;
            btnEliminarLibro.Text = "Eliminar";
            btnEliminarLibro.UseVisualStyleBackColor = true;
            btnEliminarLibro.Click += btnEliminarLibro_Click;
            // 
            // FrmCatalogos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1131, 550);
            Controls.Add(btnEliminarLibro);
            Controls.Add(btnModificarLibro);
            Controls.Add(btnIngresarLibro);
            Controls.Add(dgvCatalogo);
            Controls.Add(label20);
            Controls.Add(btnBuscarLibro);
            Controls.Add(txtBuscarLibroId);
            Controls.Add(label19);
            Controls.Add(cmbFiltroCategoria);
            Controls.Add(label17);
            Controls.Add(label16);
            Name = "FrmCatalogos";
            Text = "Catálogo";
            Load += FrmCatalogos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCatalogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCatalogo;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colTitulo;
        private DataGridViewTextBoxColumn colAutor;
        private DataGridViewTextBoxColumn colCategoria;
        private DataGridViewTextBoxColumn colEditorial;
        private DataGridViewTextBoxColumn colDisponibilidad;
        private DataGridViewTextBoxColumn colEstado;
        private Label label20;
        private Button btnBuscarLibro;
        private TextBox txtBuscarLibroId;
        private Label label19;
        private ComboBox cmbFiltroCategoria;
        private Label label17;
        private Label label16;

        // Controles del CRUD
        private Button btnIngresarLibro;
        private Button btnModificarLibro;
        private Button btnEliminarLibro;
    }
}