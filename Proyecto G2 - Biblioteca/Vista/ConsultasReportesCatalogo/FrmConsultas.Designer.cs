namespace Proyecto_G2___Yandry_Cepeda.Vista.ConsultasReportesCatalogo
{
    partial class FrmConsultas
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
            textBox6 = new TextBox();
            label10 = new Label();
            txtEditorial = new TextBox();
            txtAutor = new TextBox();
            label9 = new Label();
            label8 = new Label();
            txtCategoria = new TextBox();
            txtTitulo = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            dgvLibros = new DataGridView();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            Column10 = new DataGridViewTextBoxColumn();
            label4 = new Label();
            btnBuscar = new Button();
            txtBuscarId = new TextBox();
            label3 = new Label();
            cmbBuscarCategoria = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnIngresar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).BeginInit();
            SuspendLayout();
            // 
            // textBox6
            // 
            textBox6.Location = new Point(916, 419);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(125, 27);
            textBox6.TabIndex = 18;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(745, 422);
            label10.Name = "label10";
            label10.Size = new Size(139, 20);
            label10.TabIndex = 17;
            label10.Text = "Copias Disponibles:";
            // 
            // txtEditorial
            // 
            txtEditorial.Location = new Point(533, 472);
            txtEditorial.Name = "txtEditorial";
            txtEditorial.Size = new Size(125, 27);
            txtEditorial.TabIndex = 16;
            // 
            // txtAutor
            // 
            txtAutor.Location = new Point(533, 415);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(125, 27);
            txtAutor.TabIndex = 15;
            txtAutor.KeyPress += txtAutor_KeyPress;
            txtAutor.Validating += txtAutor_Validating;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(432, 479);
            label9.Name = "label9";
            label9.Size = new Size(68, 20);
            label9.TabIndex = 14;
            label9.Text = "Editorial:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(432, 422);
            label8.Name = "label8";
            label8.Size = new Size(49, 20);
            label8.TabIndex = 13;
            label8.Text = "Autor:";
            // 
            // txtCategoria
            // 
            txtCategoria.Location = new Point(188, 476);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(125, 27);
            txtCategoria.TabIndex = 12;
            // 
            // txtTitulo
            // 
            txtTitulo.Location = new Point(188, 422);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(125, 27);
            txtTitulo.TabIndex = 11;
            txtTitulo.KeyPress += txtTitulo_KeyPress;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(41, 479);
            label7.Name = "label7";
            label7.Size = new Size(77, 20);
            label7.TabIndex = 10;
            label7.Text = "Categoria:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(41, 429);
            label6.Name = "label6";
            label6.Size = new Size(50, 20);
            label6.TabIndex = 9;
            label6.Text = "Titulo:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(64, 382);
            label5.Name = "label5";
            label5.Size = new Size(263, 20);
            label5.TabIndex = 8;
            label5.Text = "DETALLES DEL LIBRO SELECCIONADO:";
            // 
            // dgvLibros
            // 
            dgvLibros.BackgroundColor = SystemColors.Window;
            dgvLibros.BorderStyle = BorderStyle.Fixed3D;
            dgvLibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLibros.Columns.AddRange(new DataGridViewColumn[] { Column6, Column7, Column8, Column9, Column10 });
            dgvLibros.Location = new Point(157, 167);
            dgvLibros.Name = "dgvLibros";
            dgvLibros.RowHeadersWidth = 51;
            dgvLibros.Size = new Size(678, 188);
            dgvLibros.TabIndex = 7;
            dgvLibros.CellClick += dgvLibros_CellClick;
            // 
            // Column6
            // 
            Column6.HeaderText = "ID";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.Width = 125;
            // 
            // Column7
            // 
            Column7.HeaderText = "Titulo";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.Width = 125;
            // 
            // Column8
            // 
            Column8.HeaderText = "Categoria";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
            Column8.Width = 125;
            // 
            // Column9
            // 
            Column9.HeaderText = "Autor";
            Column9.MinimumWidth = 6;
            Column9.Name = "Column9";
            Column9.Width = 125;
            // 
            // Column10
            // 
            Column10.HeaderText = "Estado";
            Column10.MinimumWidth = 6;
            Column10.Name = "Column10";
            Column10.Width = 125;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(64, 131);
            label4.Name = "label4";
            label4.Size = new Size(171, 20);
            label4.TabIndex = 6;
            label4.Text = "LIBROS ENCONTRADOS:";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(964, 66);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 5;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtBuscarId
            // 
            txtBuscarId.Location = new Point(607, 66);
            txtBuscarId.Name = "txtBuscarId";
            txtBuscarId.Size = new Size(125, 27);
            txtBuscarId.TabIndex = 4;
            txtBuscarId.KeyPress += txtBuscarId_KeyPress;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(473, 71);
            label3.Name = "label3";
            label3.Size = new Size(95, 20);
            label3.TabIndex = 3;
            label3.Text = "Bucar por ID:";
            // 
            // cmbBuscarCategoria
            // 
            cmbBuscarCategoria.FormattingEnabled = true;
            cmbBuscarCategoria.Location = new Point(219, 63);
            cmbBuscarCategoria.Name = "cmbBuscarCategoria";
            cmbBuscarCategoria.Size = new Size(151, 28);
            cmbBuscarCategoria.TabIndex = 2;
            cmbBuscarCategoria.Text = "Categorias";
            cmbBuscarCategoria.SelectedIndexChanged += cmbBuscarCategoria_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(41, 66);
            label2.Name = "label2";
            label2.Size = new Size(145, 20);
            label2.TabIndex = 1;
            label2.Text = "Bucar por Categoria:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(473, 23);
            label1.Name = "label1";
            label1.Size = new Size(115, 20);
            label1.TabIndex = 0;
            label1.Text = "Consultar Libros";
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(964, 127);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(94, 29);
            btnModificar.TabIndex = 19;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(964, 186);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 20;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnIngresar
            // 
            btnIngresar.Location = new Point(964, 254);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(94, 29);
            btnIngresar.TabIndex = 21;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = true;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // FrmConsultas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1120, 612);
            Controls.Add(btnIngresar);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(textBox6);
            Controls.Add(label10);
            Controls.Add(txtEditorial);
            Controls.Add(txtAutor);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(txtCategoria);
            Controls.Add(txtTitulo);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(dgvLibros);
            Controls.Add(label4);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscarId);
            Controls.Add(label3);
            Controls.Add(cmbBuscarCategoria);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmConsultas";
            Text = "Consultas";
            Load += FrmConsultas_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLibros).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox6;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private DataGridView dgvLibros;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewTextBoxColumn Column10;
        private Label label4;
        private Label label3;
        private ComboBox cmbBuscarCategoria;
        private Label label2;
        private Label label1;
        private Button btnBuscar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnIngresar;
        private TextBox txtBuscarId;
        private TextBox txtTitulo;
        private TextBox txtCategoria;
        private TextBox txtAutor;
        private TextBox txtEditorial;
    }
}