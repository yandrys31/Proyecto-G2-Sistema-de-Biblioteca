namespace Proyecto_G2___Yandry_Cepeda.Vista.ConsultasReportesCatalogo
{
    partial class FrmConsultasCatalogo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmConsultasCatalogo));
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
            btnBuscar = new Button();
            txtBuscarId = new TextBox();
            cmbBuscarCategoria = new ComboBox();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnIngresar = new Button();
            panel1 = new Panel();
            dgvLibros = new DataGridView();
            colIsbn = new DataGridViewTextBoxColumn();
            colTitulo = new DataGridViewTextBoxColumn();
            colAutor = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colEditorial = new DataGridViewTextBoxColumn();
            colEjemplares = new DataGridViewTextBoxColumn();
            panel2 = new Panel();
            pictureBox2 = new PictureBox();
            panel4 = new Panel();
            panel5 = new Panel();
            label14 = new Label();
            btnConsultar = new Button();
            lblCategoria = new Label();
            lblCriterio = new Label();
            panel3 = new Panel();
            label11 = new Label();
            label12 = new Label();
            panel6 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            SuspendLayout();
            // 
            // textBox6
            // 
            textBox6.BackColor = SystemColors.InactiveCaption;
            textBox6.BorderStyle = BorderStyle.None;
            textBox6.Location = new Point(628, 609);
            textBox6.Margin = new Padding(3, 2, 3, 2);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(271, 16);
            textBox6.TabIndex = 18;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            label10.Location = new Point(599, 38);
            label10.Name = "label10";
            label10.Size = new Size(138, 18);
            label10.TabIndex = 17;
            label10.Text = "Copias Disponibles:";
            // 
            // txtEditorial
            // 
            txtEditorial.BackColor = SystemColors.InactiveCaption;
            txtEditorial.BorderStyle = BorderStyle.None;
            txtEditorial.Location = new Point(336, 652);
            txtEditorial.Margin = new Padding(3, 2, 3, 2);
            txtEditorial.Name = "txtEditorial";
            txtEditorial.Size = new Size(271, 16);
            txtEditorial.TabIndex = 16;
            // 
            // txtAutor
            // 
            txtAutor.BackColor = SystemColors.InactiveCaption;
            txtAutor.BorderStyle = BorderStyle.None;
            txtAutor.Location = new Point(336, 609);
            txtAutor.Margin = new Padding(3, 2, 3, 2);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(271, 16);
            txtAutor.TabIndex = 15;
            txtAutor.KeyPress += txtAutor_KeyPress;
            txtAutor.Validating += txtAutor_Validating;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            label9.Location = new Point(307, 81);
            label9.Name = "label9";
            label9.Size = new Size(68, 18);
            label9.TabIndex = 14;
            label9.Text = "Editorial:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            label8.Location = new Point(307, 38);
            label8.Name = "label8";
            label8.Size = new Size(50, 18);
            label8.TabIndex = 13;
            label8.Text = "Autor:";
            // 
            // txtCategoria
            // 
            txtCategoria.BackColor = SystemColors.InactiveCaption;
            txtCategoria.BorderStyle = BorderStyle.None;
            txtCategoria.Location = new Point(39, 652);
            txtCategoria.Margin = new Padding(3, 2, 3, 2);
            txtCategoria.Name = "txtCategoria";
            txtCategoria.Size = new Size(271, 16);
            txtCategoria.TabIndex = 12;
            // 
            // txtTitulo
            // 
            txtTitulo.BackColor = SystemColors.InactiveCaption;
            txtTitulo.BorderStyle = BorderStyle.None;
            txtTitulo.Location = new Point(39, 609);
            txtTitulo.Margin = new Padding(3, 2, 3, 2);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(271, 16);
            txtTitulo.TabIndex = 11;
            txtTitulo.KeyPress += txtTitulo_KeyPress;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            label7.Location = new Point(10, 81);
            label7.Name = "label7";
            label7.Size = new Size(78, 18);
            label7.TabIndex = 10;
            label7.Text = "Categoria:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            label6.Location = new Point(10, 38);
            label6.Name = "label6";
            label6.Size = new Size(50, 18);
            label6.TabIndex = 9;
            label6.Text = "Titulo:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(31, 58, 95);
            label5.Location = new Point(10, 8);
            label5.Name = "label5";
            label5.Size = new Size(294, 21);
            label5.TabIndex = 8;
            label5.Text = "DETALLES DEL LIBRO SELECCIONADO:";
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.FromArgb(31, 58, 95);
            btnBuscar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(786, 65);
            btnBuscar.Margin = new Padding(3, 2, 3, 2);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(153, 34);
            btnBuscar.TabIndex = 5;
            btnBuscar.Text = "   Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtBuscarId
            // 
            txtBuscarId.BackColor = Color.FromArgb(203, 213, 225);
            txtBuscarId.BorderStyle = BorderStyle.None;
            txtBuscarId.Location = new Point(3, 11);
            txtBuscarId.Margin = new Padding(3, 2, 3, 2);
            txtBuscarId.Name = "txtBuscarId";
            txtBuscarId.Size = new Size(303, 16);
            txtBuscarId.TabIndex = 4;
            txtBuscarId.KeyPress += txtBuscarId_KeyPress;
            // 
            // cmbBuscarCategoria
            // 
            cmbBuscarCategoria.BackColor = Color.FromArgb(203, 213, 225);
            cmbBuscarCategoria.FlatStyle = FlatStyle.Popup;
            cmbBuscarCategoria.FormattingEnabled = true;
            cmbBuscarCategoria.Location = new Point(7, 7);
            cmbBuscarCategoria.Margin = new Padding(3, 2, 3, 2);
            cmbBuscarCategoria.Name = "cmbBuscarCategoria";
            cmbBuscarCategoria.Size = new Size(292, 23);
            cmbBuscarCategoria.TabIndex = 2;
            cmbBuscarCategoria.Text = "Categorias";
            cmbBuscarCategoria.SelectedIndexChanged += cmbBuscarCategoria_SelectedIndexChanged;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.White;
            btnModificar.FlatStyle = FlatStyle.Popup;
            btnModificar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnModificar.ForeColor = Color.FromArgb(31, 58, 95);
            btnModificar.Location = new Point(1066, 429);
            btnModificar.Margin = new Padding(3, 2, 3, 2);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(105, 29);
            btnModificar.TabIndex = 19;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Brown;
            btnEliminar.FlatStyle = FlatStyle.Popup;
            btnEliminar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(1066, 370);
            btnEliminar.Margin = new Padding(3, 2, 3, 2);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(105, 29);
            btnEliminar.TabIndex = 20;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.FromArgb(31, 58, 95);
            btnIngresar.FlatStyle = FlatStyle.Popup;
            btnIngresar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Location = new Point(1066, 303);
            btnIngresar.Margin = new Padding(3, 2, 3, 2);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(105, 29);
            btnIngresar.TabIndex = 21;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = false;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(246, 241, 231);
            panel1.Controls.Add(dgvLibros);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(btnIngresar);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(btnEliminar);
            panel1.Controls.Add(textBox6);
            panel1.Controls.Add(btnModificar);
            panel1.Controls.Add(txtEditorial);
            panel1.Controls.Add(txtAutor);
            panel1.Controls.Add(txtCategoria);
            panel1.Controls.Add(txtTitulo);
            panel1.Controls.Add(panel6);
            panel1.Location = new Point(-4, -2);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1195, 797);
            panel1.TabIndex = 22;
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
            dgvLibros.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.LightSteelBlue;
            dataGridViewCellStyle2.Font = new Font("Mongolian Baiti", 10.8F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvLibros.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLibros.ColumnHeadersHeight = 32;
            dgvLibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLibros.Columns.AddRange(new DataGridViewColumn[] { colIsbn, colTitulo, colAutor, colCategoria, colEditorial, colEjemplares });
            dgvLibros.EnableHeadersVisualStyles = false;
            dgvLibros.GridColor = SystemColors.ButtonHighlight;
            dgvLibros.Location = new Point(31, 277);
            dgvLibros.Margin = new Padding(3, 2, 3, 2);
            dgvLibros.MultiSelect = false;
            dgvLibros.Name = "dgvLibros";
            dgvLibros.ReadOnly = true;
            dgvLibros.RowHeadersVisible = false;
            dgvLibros.RowHeadersWidth = 51;
            dgvLibros.RowTemplate.Height = 28;
            dgvLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLibros.Size = new Size(1012, 241);
            dgvLibros.TabIndex = 73;
            // 
            // colIsbn
            // 
            colIsbn.FillWeight = 20F;
            colIsbn.HeaderText = "ID";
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
            colEditorial.HeaderText = "Disponibilidad";
            colEditorial.MinimumWidth = 6;
            colEditorial.Name = "colEditorial";
            colEditorial.ReadOnly = true;
            // 
            // colEjemplares
            // 
            colEjemplares.FillWeight = 12F;
            colEjemplares.HeaderText = "Estado";
            colEjemplares.MinimumWidth = 6;
            colEjemplares.Name = "colEjemplares";
            colEjemplares.ReadOnly = true;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(label14);
            panel2.Controls.Add(btnConsultar);
            panel2.Controls.Add(lblCategoria);
            panel2.Controls.Add(lblCriterio);
            panel2.Controls.Add(btnBuscar);
            panel2.Location = new Point(31, 114);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(1140, 129);
            panel2.TabIndex = 72;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(31, 58, 95);
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(818, 76);
            pictureBox2.Margin = new Padding(3, 2, 3, 2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(18, 16);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 47;
            pictureBox2.TabStop = false;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(203, 213, 225);
            panel4.Controls.Add(txtBuscarId);
            panel4.Location = new Point(414, 64);
            panel4.Margin = new Padding(3, 2, 3, 2);
            panel4.Name = "panel4";
            panel4.Size = new Size(308, 36);
            panel4.TabIndex = 45;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(203, 213, 225);
            panel5.Controls.Add(cmbBuscarCategoria);
            panel5.Location = new Point(59, 64);
            panel5.Margin = new Padding(3, 2, 3, 2);
            panel5.Name = "panel5";
            panel5.Size = new Size(308, 36);
            panel5.TabIndex = 44;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.FromArgb(31, 58, 95);
            label14.Location = new Point(9, 7);
            label14.Name = "label14";
            label14.Size = new Size(133, 21);
            label14.TabIndex = 43;
            label14.Text = "Consultar Libros";
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(0, 0);
            btnConsultar.Margin = new Padding(3, 2, 3, 2);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(66, 17);
            btnConsultar.TabIndex = 46;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            lblCategoria.Location = new Point(59, 44);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(150, 18);
            lblCategoria.TabIndex = 33;
            lblCategoria.Text = "Buscar por Categoria";
            // 
            // lblCriterio
            // 
            lblCriterio.AutoSize = true;
            lblCriterio.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            lblCriterio.Location = new Point(414, 44);
            lblCriterio.Name = "lblCriterio";
            lblCriterio.Size = new Size(98, 18);
            lblCriterio.TabIndex = 35;
            lblCriterio.Text = "Buscar por ID";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(31, 58, 95);
            panel3.Controls.Add(label11);
            panel3.Controls.Add(label12);
            panel3.Location = new Point(-55, 0);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(1247, 92);
            panel3.TabIndex = 71;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.CausesValidation = false;
            label11.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            label11.ForeColor = SystemColors.ButtonHighlight;
            label11.Location = new Point(89, 32);
            label11.Name = "label11";
            label11.Size = new Size(277, 36);
            label11.TabIndex = 2;
            label11.Text = "Consultas - Catalogo";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Palatino Linotype", 7F, FontStyle.Bold);
            label12.ForeColor = SystemColors.ButtonHighlight;
            label12.Location = new Point(94, 20);
            label12.Name = "label12";
            label12.Size = new Size(213, 15);
            label12.TabIndex = 1;
            label12.Text = "BIBLIOTECA / CONSULTAS - CATALOGO";
            // 
            // panel6
            // 
            panel6.BackColor = Color.White;
            panel6.Controls.Add(label5);
            panel6.Controls.Add(label6);
            panel6.Controls.Add(label7);
            panel6.Controls.Add(label8);
            panel6.Controls.Add(label9);
            panel6.Controls.Add(label10);
            panel6.Location = new Point(31, 551);
            panel6.Margin = new Padding(3, 2, 3, 2);
            panel6.Name = "panel6";
            panel6.Size = new Size(1140, 129);
            panel6.TabIndex = 74;
            // 
            // FrmConsultasCatalogo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1179, 758);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmConsultasCatalogo";
            Text = "Consultas";
            Load += FrmConsultas_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBox6;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private ComboBox cmbBuscarCategoria;
        private Button btnBuscar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnIngresar;
        private TextBox txtBuscarId;
        private TextBox txtTitulo;
        private TextBox txtCategoria;
        private TextBox txtAutor;
        private TextBox txtEditorial;
        private Panel panel1;
        private Panel panel3;
        private Label label11;
        private Label label12;
        private Panel panel2;
        private Panel panel4;
        private Panel panel5;
        private Label label14;
        private Button btnConsultar;
        private Label lblCategoria;
        private Label lblCriterio;
        private DataGridView dgvLibros;
        private DataGridViewTextBoxColumn colIsbn;
        private DataGridViewTextBoxColumn colTitulo;
        private DataGridViewTextBoxColumn colAutor;
        private DataGridViewTextBoxColumn colCategoria;
        private DataGridViewTextBoxColumn colEditorial;
        private DataGridViewTextBoxColumn colEjemplares;
        private Panel panel6;
        private PictureBox pictureBox2;
    }
}