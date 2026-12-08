namespace Proyecto_G2___Yandry_Cepeda.Vista.ConsultasReportesCatalogo
{
    partial class FrmCatalogos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCatalogos));
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panel1 = new Panel();
            panel3 = new Panel();
            label4 = new Label();
            label3 = new Label();
            panel2 = new Panel();
            label5 = new Label();
            panel6 = new Panel();
            comboBox1 = new ComboBox();
            panel4 = new Panel();
            txtIsbn = new TextBox();
            panel5 = new Panel();
            cboAutor = new ComboBox();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            pictureBox5 = new PictureBox();
            btnConsultar = new Button();
            btnLimpiar = new Button();
            lblCategoria = new Label();
            lblCriterio = new Label();
            panel11 = new Panel();
            dgvResultados = new DataGridView();
            colIsbn = new DataGridViewTextBoxColumn();
            colTitulo = new DataGridViewTextBoxColumn();
            colAutor = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colEditorial = new DataGridViewTextBoxColumn();
            colEjemplares = new DataGridViewTextBoxColumn();
            label2 = new Label();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            panel11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(246, 241, 231);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel11);
            panel1.Location = new Point(-4, -2);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1195, 797);
            panel1.TabIndex = 4;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(31, 58, 95);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(-59, 0);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(1251, 92);
            panel3.TabIndex = 70;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(89, 32);
            label4.Name = "label4";
            label4.Size = new Size(129, 36);
            label4.TabIndex = 2;
            label4.Text = "Catalogo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Palatino Linotype", 7F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(94, 20);
            label3.Name = "label3";
            label3.Size = new Size(141, 15);
            label3.TabIndex = 1;
            label3.Text = "BIBLIOTECA / CATÁLOGO";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(panel6);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(pictureBox5);
            panel2.Controls.Add(btnConsultar);
            panel2.Controls.Add(btnLimpiar);
            panel2.Controls.Add(lblCategoria);
            panel2.Controls.Add(lblCriterio);
            panel2.Location = new Point(26, 131);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(1129, 161);
            panel2.TabIndex = 19;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            label5.Location = new Point(666, 44);
            label5.Name = "label5";
            label5.Size = new Size(132, 18);
            label5.TabIndex = 47;
            label5.Text = "Filtro de sanciones";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(203, 213, 225);
            panel6.Controls.Add(comboBox1);
            panel6.Location = new Point(666, 64);
            panel6.Margin = new Padding(3, 2, 3, 2);
            panel6.Name = "panel6";
            panel6.Size = new Size(308, 36);
            panel6.TabIndex = 46;
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.FromArgb(203, 213, 225);
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FlatStyle = FlatStyle.Popup;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(11, 8);
            comboBox1.Margin = new Padding(3, 2, 3, 2);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(284, 23);
            comboBox1.TabIndex = 5;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(203, 213, 225);
            panel4.Controls.Add(txtIsbn);
            panel4.Location = new Point(346, 64);
            panel4.Margin = new Padding(3, 2, 3, 2);
            panel4.Name = "panel4";
            panel4.Size = new Size(308, 36);
            panel4.TabIndex = 45;
            // 
            // txtIsbn
            // 
            txtIsbn.BackColor = Color.FromArgb(203, 213, 225);
            txtIsbn.BorderStyle = BorderStyle.None;
            txtIsbn.Location = new Point(12, 8);
            txtIsbn.Margin = new Padding(3, 2, 3, 2);
            txtIsbn.MaxLength = 17;
            txtIsbn.Name = "txtIsbn";
            txtIsbn.Size = new Size(293, 16);
            txtIsbn.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(203, 213, 225);
            panel5.Controls.Add(cboAutor);
            panel5.Location = new Point(24, 64);
            panel5.Margin = new Padding(3, 2, 3, 2);
            panel5.Name = "panel5";
            panel5.Size = new Size(308, 36);
            panel5.TabIndex = 44;
            // 
            // cboAutor
            // 
            cboAutor.BackColor = Color.FromArgb(203, 213, 225);
            cboAutor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAutor.FlatStyle = FlatStyle.Popup;
            cboAutor.FormattingEnabled = true;
            cboAutor.Location = new Point(11, 8);
            cboAutor.Margin = new Padding(3, 2, 3, 2);
            cboAutor.Name = "cboAutor";
            cboAutor.Size = new Size(284, 23);
            cboAutor.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(31, 58, 95);
            label1.Location = new Point(9, 7);
            label1.Name = "label1";
            label1.Size = new Size(245, 21);
            label1.TabIndex = 43;
            label1.Text = "Filtros de Catalogo y busqueda";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(47, 93, 140);
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(860, 121);
            pictureBox2.Margin = new Padding(3, 2, 3, 2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(18, 16);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 40;
            pictureBox2.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.DimGray;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(704, 121);
            pictureBox5.Margin = new Padding(3, 2, 3, 2);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(18, 16);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 42;
            pictureBox5.TabStop = false;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.FromArgb(47, 93, 140);
            btnConsultar.Cursor = Cursors.Hand;
            btnConsultar.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
            btnConsultar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultar.ForeColor = Color.White;
            btnConsultar.Location = new Point(835, 115);
            btnConsultar.Margin = new Padding(3, 2, 3, 2);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(139, 28);
            btnConsultar.TabIndex = 39;
            btnConsultar.Text = "     Buscar";
            btnConsultar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.DimGray;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(690, 115);
            btnLimpiar.Margin = new Padding(3, 2, 3, 2);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(139, 28);
            btnLimpiar.TabIndex = 41;
            btnLimpiar.Text = "   Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            lblCategoria.Location = new Point(24, 44);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(74, 18);
            lblCategoria.TabIndex = 33;
            lblCategoria.Text = "Categoría";
            // 
            // lblCriterio
            // 
            lblCriterio.AutoSize = true;
            lblCriterio.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            lblCriterio.Location = new Point(346, 44);
            lblCriterio.Name = "lblCriterio";
            lblCriterio.Size = new Size(43, 18);
            lblCriterio.TabIndex = 35;
            lblCriterio.Text = "Libro";
            lblCriterio.Click += lblCriterio_Click;
            // 
            // panel11
            // 
            panel11.BackColor = Color.White;
            panel11.Controls.Add(dgvResultados);
            panel11.Controls.Add(label2);
            panel11.Location = new Point(26, 338);
            panel11.Margin = new Padding(3, 2, 3, 2);
            panel11.Name = "panel11";
            panel11.Size = new Size(1129, 310);
            panel11.TabIndex = 18;
            // 
            // dgvResultados
            // 
            dgvResultados.AllowUserToAddRows = false;
            dgvResultados.AllowUserToDeleteRows = false;
            dgvResultados.AllowUserToResizeRows = false;
            dataGridViewCellStyle3.BackColor = Color.WhiteSmoke;
            dgvResultados.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResultados.BackgroundColor = SystemColors.Window;
            dgvResultados.BorderStyle = BorderStyle.None;
            dgvResultados.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvResultados.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.LightSteelBlue;
            dataGridViewCellStyle4.Font = new Font("Mongolian Baiti", 10.8F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvResultados.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvResultados.ColumnHeadersHeight = 32;
            dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvResultados.Columns.AddRange(new DataGridViewColumn[] { colIsbn, colTitulo, colAutor, colCategoria, colEditorial, colEjemplares });
            dgvResultados.EnableHeadersVisualStyles = false;
            dgvResultados.GridColor = SystemColors.ButtonHighlight;
            dgvResultados.Location = new Point(12, 32);
            dgvResultados.Margin = new Padding(3, 2, 3, 2);
            dgvResultados.MultiSelect = false;
            dgvResultados.Name = "dgvResultados";
            dgvResultados.ReadOnly = true;
            dgvResultados.RowHeadersVisible = false;
            dgvResultados.RowHeadersWidth = 51;
            dgvResultados.RowTemplate.Height = 28;
            dgvResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultados.Size = new Size(1092, 266);
            dgvResultados.TabIndex = 17;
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
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(31, 58, 95);
            label2.Location = new Point(9, 9);
            label2.Name = "label2";
            label2.Size = new Size(155, 21);
            label2.TabIndex = 16;
            label2.Text = "Libros encontrados";
            // 
            // FrmCatalogos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1179, 758);
            Controls.Add(panel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmCatalogos";
            Text = "Catálogo";
            Load += FrmCatalogos_Load;
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel6.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel3;
        private Label label4;
        private Label label3;
        private Panel panel2;
        private Panel panel4;
        private TextBox txtIsbn;
        private Panel panel5;
        private ComboBox cboAutor;
        private Label label1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox5;
        private Button btnConsultar;
        private Button btnLimpiar;
        private Label lblCategoria;
        private Label lblCriterio;
        private Panel panel11;
        private DataGridView dgvResultados;
        private Label label2;
        private Panel panel6;
        private ComboBox comboBox1;
        private Label label5;
        private DataGridViewTextBoxColumn colIsbn;
        private DataGridViewTextBoxColumn colTitulo;
        private DataGridViewTextBoxColumn colAutor;
        private DataGridViewTextBoxColumn colCategoria;
        private DataGridViewTextBoxColumn colEditorial;
        private DataGridViewTextBoxColumn colEjemplares;
    }
}