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
            dataGridView3 = new DataGridView();
            Column11 = new DataGridViewTextBoxColumn();
            Column12 = new DataGridViewTextBoxColumn();
            Column13 = new DataGridViewTextBoxColumn();
            Column14 = new DataGridViewTextBoxColumn();
            Column15 = new DataGridViewTextBoxColumn();
            Column16 = new DataGridViewTextBoxColumn();
            Column17 = new DataGridViewTextBoxColumn();
            label20 = new Label();
            button4 = new Button();
            textBox7 = new TextBox();
            label19 = new Label();
            comboBox4 = new ComboBox();
            label18 = new Label();
            comboBox3 = new ComboBox();
            label17 = new Label();
            label16 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            SuspendLayout();
            // 
            // dataGridView3
            // 
            dataGridView3.BackgroundColor = SystemColors.Window;
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Columns.AddRange(new DataGridViewColumn[] { Column11, Column12, Column13, Column14, Column15, Column16, Column17 });
            dataGridView3.Location = new Point(47, 244);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowHeadersWidth = 51;
            dataGridView3.Size = new Size(925, 188);
            dataGridView3.TabIndex = 12;
            // 
            // Column11
            // 
            Column11.HeaderText = "ID";
            Column11.MinimumWidth = 6;
            Column11.Name = "Column11";
            Column11.Width = 125;
            // 
            // Column12
            // 
            Column12.HeaderText = "Titulo";
            Column12.MinimumWidth = 6;
            Column12.Name = "Column12";
            Column12.Width = 125;
            // 
            // Column13
            // 
            Column13.HeaderText = "Autor";
            Column13.MinimumWidth = 6;
            Column13.Name = "Column13";
            Column13.Width = 125;
            // 
            // Column14
            // 
            Column14.HeaderText = "Categoria";
            Column14.MinimumWidth = 6;
            Column14.Name = "Column14";
            Column14.Width = 125;
            // 
            // Column15
            // 
            Column15.HeaderText = "Editorial";
            Column15.MinimumWidth = 6;
            Column15.Name = "Column15";
            Column15.Width = 125;
            // 
            // Column16
            // 
            Column16.HeaderText = "Disponibilidad";
            Column16.MinimumWidth = 6;
            Column16.Name = "Column16";
            Column16.Width = 125;
            // 
            // Column17
            // 
            Column17.HeaderText = "Estado";
            Column17.MinimumWidth = 6;
            Column17.Name = "Column17";
            Column17.Width = 125;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(23, 199);
            label20.Name = "label20";
            label20.RightToLeft = RightToLeft.No;
            label20.Size = new Size(143, 20);
            label20.TabIndex = 11;
            label20.Text = "Libros Encontrados";
            // 
            // button4
            // 
            button4.Location = new Point(864, 74);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 9;
            button4.Text = "Buscar";
            button4.UseVisualStyleBackColor = true;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(197, 133);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(260, 27);
            textBox7.TabIndex = 8;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(23, 136);
            label19.Name = "label19";
            label19.RightToLeft = RightToLeft.No;
            label19.Size = new Size(148, 20);
            label19.TabIndex = 7;
            label19.Text = "Buscar Libro por ID:";
            // 
            // comboBox4
            // 
            comboBox4.FormattingEnabled = true;
            comboBox4.Location = new Point(611, 75);
            comboBox4.Name = "comboBox4";
            comboBox4.Size = new Size(151, 28);
            comboBox4.TabIndex = 6;
            comboBox4.Text = "No Sancionado";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(435, 78);
            label18.Name = "label18";
            label18.RightToLeft = RightToLeft.No;
            label18.Size = new Size(144, 20);
            label18.TabIndex = 5;
            label18.Text = "Filtro de Sanciones:";
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(208, 70);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(151, 28);
            comboBox3.TabIndex = 4;
            comboBox3.Text = "Todas";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(23, 73);
            label17.Name = "label17";
            label17.RightToLeft = RightToLeft.No;
            label17.Size = new Size(159, 20);
            label17.TabIndex = 3;
            label17.Text = "Buscar por Categoria:";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(410, 23);
            label16.Name = "label16";
            label16.RightToLeft = RightToLeft.No;
            label16.Size = new Size(233, 20);
            label16.TabIndex = 2;
            label16.Text = "Filtros de Catologos y Busqueda";
            // 
            // FormCatalogo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 550);
            Controls.Add(dataGridView3);
            Controls.Add(label20);
            Controls.Add(button4);
            Controls.Add(textBox7);
            Controls.Add(label19);
            Controls.Add(comboBox4);
            Controls.Add(label18);
            Controls.Add(comboBox3);
            Controls.Add(label17);
            Controls.Add(label16);
            Name = "FormCatalogo";
            Text = "Catálogo";
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView3;
        private DataGridViewTextBoxColumn Column11;
        private DataGridViewTextBoxColumn Column12;
        private DataGridViewTextBoxColumn Column13;
        private DataGridViewTextBoxColumn Column14;
        private DataGridViewTextBoxColumn Column15;
        private DataGridViewTextBoxColumn Column16;
        private DataGridViewTextBoxColumn Column17;
        private Label label20;
        private Button button4;
        private TextBox textBox7;
        private Label label19;
        private ComboBox comboBox4;
        private Label label18;
        private ComboBox comboBox3;
        private Label label17;
        private Label label16;
    }
}