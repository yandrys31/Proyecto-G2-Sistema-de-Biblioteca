namespace Proyecto_G2___Yandry_Cepeda.Vistas
{
    partial class FormBusquedaLibros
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormBusquedaLibros));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblTotalResultados = new Label();
            panel1 = new Panel();
            panel3 = new Panel();
            label4 = new Label();
            label3 = new Label();
            panel2 = new Panel();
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
            chkSoloDisponibles = new CheckBox();
            grpBuscarPor = new GroupBox();
            rdoPorTitulo = new RadioButton();
            rdoPorAutor = new RadioButton();
            rdoPorIsbn = new RadioButton();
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
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            grpBuscarPor.SuspendLayout();
            panel11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            SuspendLayout();
            // 
            // lblTotalResultados
            // 
            lblTotalResultados.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalResultados.AutoSize = true;
            lblTotalResultados.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblTotalResultados.Location = new Point(15, 807);
            lblTotalResultados.Name = "lblTotalResultados";
            lblTotalResultados.Size = new Size(122, 16);
            lblTotalResultados.TabIndex = 2;
            lblTotalResultados.Text = "Total resultados: 0";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(246, 241, 231);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel11);
            panel1.Location = new Point(-5, -3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1211, 844);
            panel1.TabIndex = 3;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(31, 58, 95);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(-67, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1268, 123);
            panel3.TabIndex = 70;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(102, 43);
            label4.Name = "label4";
            label4.Size = new Size(320, 46);
            label4.TabIndex = 2;
            label4.Text = "Búsqueda de libros";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Palatino Linotype", 7F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(107, 26);
            label3.Name = "label3";
            label3.Size = new Size(169, 17);
            label3.TabIndex = 1;
            label3.Text = "BIBLIOTECA / CATÁLOGO";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(pictureBox5);
            panel2.Controls.Add(btnConsultar);
            panel2.Controls.Add(btnLimpiar);
            panel2.Controls.Add(lblCategoria);
            panel2.Controls.Add(lblCriterio);
            panel2.Controls.Add(chkSoloDisponibles);
            panel2.Controls.Add(grpBuscarPor);
            panel2.Location = new Point(30, 142);
            panel2.Name = "panel2";
            panel2.Size = new Size(1130, 215);
            panel2.TabIndex = 19;
            panel2.Paint += panel2_Paint;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(203, 213, 225);
            panel4.Controls.Add(txtIsbn);
            panel4.Location = new Point(395, 85);
            panel4.Name = "panel4";
            panel4.Size = new Size(352, 48);
            panel4.TabIndex = 45;
            // 
            // txtIsbn
            // 
            txtIsbn.BackColor = Color.FromArgb(203, 213, 225);
            txtIsbn.BorderStyle = BorderStyle.None;
            txtIsbn.Location = new Point(14, 11);
            txtIsbn.MaxLength = 17;
            txtIsbn.Name = "txtIsbn";
            txtIsbn.Size = new Size(335, 23);
            txtIsbn.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(203, 213, 225);
            panel5.Controls.Add(cboAutor);
            panel5.Location = new Point(28, 85);
            panel5.Name = "panel5";
            panel5.Size = new Size(352, 48);
            panel5.TabIndex = 44;
            // 
            // cboAutor
            // 
            cboAutor.BackColor = Color.FromArgb(203, 213, 225);
            cboAutor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAutor.FlatStyle = FlatStyle.Popup;
            cboAutor.FormattingEnabled = true;
            cboAutor.Location = new Point(13, 10);
            cboAutor.Name = "cboAutor";
            cboAutor.Size = new Size(324, 31);
            cboAutor.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(31, 58, 95);
            label1.Location = new Point(10, 9);
            label1.Name = "label1";
            label1.Size = new Size(209, 28);
            label1.TabIndex = 43;
            label1.Text = "Filtros de busquedad";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(47, 93, 140);
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(983, 161);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(20, 21);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 40;
            pictureBox2.TabStop = false;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.DimGray;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(805, 161);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(20, 21);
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
            btnConsultar.Location = new Point(954, 153);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(159, 38);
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
            btnLimpiar.Location = new Point(788, 153);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(159, 38);
            btnLimpiar.TabIndex = 41;
            btnLimpiar.Text = "   Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            lblCategoria.Location = new Point(28, 59);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(88, 22);
            lblCategoria.TabIndex = 33;
            lblCategoria.Text = "Categoría";
            // 
            // lblCriterio
            // 
            lblCriterio.AutoSize = true;
            lblCriterio.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            lblCriterio.Location = new Point(395, 59);
            lblCriterio.Name = "lblCriterio";
            lblCriterio.Size = new Size(71, 22);
            lblCriterio.TabIndex = 35;
            lblCriterio.Text = "Criterio";
            // 
            // chkSoloDisponibles
            // 
            chkSoloDisponibles.AutoSize = true;
            chkSoloDisponibles.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            chkSoloDisponibles.Location = new Point(28, 160);
            chkSoloDisponibles.Name = "chkSoloDisponibles";
            chkSoloDisponibles.Size = new Size(163, 26);
            chkSoloDisponibles.TabIndex = 37;
            chkSoloDisponibles.Text = "Solo disponibles";
            chkSoloDisponibles.UseVisualStyleBackColor = true;
            // 
            // grpBuscarPor
            // 
            grpBuscarPor.Controls.Add(rdoPorTitulo);
            grpBuscarPor.Controls.Add(rdoPorAutor);
            grpBuscarPor.Controls.Add(rdoPorIsbn);
            grpBuscarPor.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            grpBuscarPor.Location = new Point(762, 59);
            grpBuscarPor.Name = "grpBuscarPor";
            grpBuscarPor.Size = new Size(340, 74);
            grpBuscarPor.TabIndex = 38;
            grpBuscarPor.TabStop = false;
            grpBuscarPor.Text = "Buscar por";
            // 
            // rdoPorTitulo
            // 
            rdoPorTitulo.AutoSize = true;
            rdoPorTitulo.Checked = true;
            rdoPorTitulo.Location = new Point(15, 30);
            rdoPorTitulo.Name = "rdoPorTitulo";
            rdoPorTitulo.Size = new Size(78, 26);
            rdoPorTitulo.TabIndex = 0;
            rdoPorTitulo.TabStop = true;
            rdoPorTitulo.Text = "Título";
            rdoPorTitulo.UseVisualStyleBackColor = true;
            // 
            // rdoPorAutor
            // 
            rdoPorAutor.AutoSize = true;
            rdoPorAutor.Location = new Point(125, 30);
            rdoPorAutor.Name = "rdoPorAutor";
            rdoPorAutor.Size = new Size(77, 26);
            rdoPorAutor.TabIndex = 1;
            rdoPorAutor.Text = "Autor";
            rdoPorAutor.UseVisualStyleBackColor = true;
            // 
            // rdoPorIsbn
            // 
            rdoPorIsbn.AutoSize = true;
            rdoPorIsbn.Location = new Point(235, 30);
            rdoPorIsbn.Name = "rdoPorIsbn";
            rdoPorIsbn.Size = new Size(70, 26);
            rdoPorIsbn.TabIndex = 2;
            rdoPorIsbn.Text = "ISBN";
            rdoPorIsbn.UseVisualStyleBackColor = true;
            // 
            // panel11
            // 
            panel11.BackColor = Color.White;
            panel11.Controls.Add(dgvResultados);
            panel11.Controls.Add(label2);
            panel11.Location = new Point(30, 374);
            panel11.Name = "panel11";
            panel11.Size = new Size(1130, 414);
            panel11.TabIndex = 18;
            panel11.Paint += panel11_Paint;
            // 
            // dgvResultados
            // 
            dgvResultados.AllowUserToAddRows = false;
            dgvResultados.AllowUserToDeleteRows = false;
            dgvResultados.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dgvResultados.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResultados.BackgroundColor = SystemColors.Window;
            dgvResultados.BorderStyle = BorderStyle.None;
            dgvResultados.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvResultados.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.LightSteelBlue;
            dataGridViewCellStyle2.Font = new Font("Mongolian Baiti", 10.8F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvResultados.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvResultados.ColumnHeadersHeight = 32;
            dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvResultados.Columns.AddRange(new DataGridViewColumn[] { colIsbn, colTitulo, colAutor, colCategoria, colEditorial, colEjemplares });
            dgvResultados.EnableHeadersVisualStyles = false;
            dgvResultados.GridColor = SystemColors.ButtonHighlight;
            dgvResultados.Location = new Point(14, 43);
            dgvResultados.MultiSelect = false;
            dgvResultados.Name = "dgvResultados";
            dgvResultados.ReadOnly = true;
            dgvResultados.RowHeadersVisible = false;
            dgvResultados.RowHeadersWidth = 51;
            dgvResultados.RowTemplate.Height = 28;
            dgvResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultados.Size = new Size(1103, 355);
            dgvResultados.TabIndex = 17;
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
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(31, 58, 95);
            label2.Location = new Point(10, 12);
            label2.Name = "label2";
            label2.Size = new Size(115, 28);
            label2.TabIndex = 16;
            label2.Text = "Resultados";
            // 
            // FormBusquedaLibros
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1201, 840);
            Controls.Add(lblTotalResultados);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormBusquedaLibros";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Búsqueda de Libros";
            Load += FormBusquedaLibros_Load_1;
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            grpBuscarPor.ResumeLayout(false);
            grpBuscarPor.PerformLayout();
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblTotalResultados;
        private Panel panel1;
        private Panel panel11;
        private Label label2;
        private Panel panel2;
        private PictureBox pictureBox2;
        private PictureBox pictureBox5;
        private Button btnConsultar;
        private Button btnLimpiar;
        private Label lblCategoria;
        private Label lblCriterio;
        private CheckBox chkSoloDisponibles;
        private GroupBox grpBuscarPor;
        private RadioButton rdoPorTitulo;
        private RadioButton rdoPorAutor;
        private RadioButton rdoPorIsbn;
        private Panel panel3;
        private Label label4;
        private Label label3;
        private Label label1;
        private Panel panel5;
        private ComboBox cboAutor;
        private Panel panel4;
        private TextBox txtIsbn;
        private DataGridView dgvResultados;
        private DataGridViewTextBoxColumn colIsbn;
        private DataGridViewTextBoxColumn colTitulo;
        private DataGridViewTextBoxColumn colAutor;
        private DataGridViewTextBoxColumn colCategoria;
        private DataGridViewTextBoxColumn colEditorial;
        private DataGridViewTextBoxColumn colEjemplares;
    }
}