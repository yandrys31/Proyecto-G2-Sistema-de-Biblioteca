namespace Proyecto_G2___Yandry_Cepeda.Vista
{
    partial class FrmReportes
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
            button3 = new Button();
            button2 = new Button();
            dataGridView2 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            COLUM = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            label15 = new Label();
            dateTimePicker2 = new DateTimePicker();
            label14 = new Label();
            dateTimePicker1 = new DateTimePicker();
            label13 = new Label();
            comboBox2 = new ComboBox();
            label12 = new Label();
            label11 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // button3
            // 
            button3.Location = new Point(894, 156);
            button3.Name = "button3";
            button3.Size = new Size(147, 55);
            button3.TabIndex = 11;
            button3.Text = "Exportar PDF";
            button3.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(894, 63);
            button2.Name = "button2";
            button2.Size = new Size(147, 55);
            button2.TabIndex = 10;
            button2.Text = "Generar Reporte";
            button2.UseVisualStyleBackColor = true;
            // 
            // dataGridView2
            // 
            dataGridView2.BackgroundColor = SystemColors.Window;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { Column1, COLUM, Column2, Column3, Column4, Column5 });
            dataGridView2.Location = new Point(132, 233);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(806, 218);
            dataGridView2.TabIndex = 9;
            // 
            // Column1
            // 
            Column1.HeaderText = "ID";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.Width = 125;
            // 
            // COLUM
            // 
            COLUM.HeaderText = "LECTOR";
            COLUM.MinimumWidth = 6;
            COLUM.Name = "COLUM";
            COLUM.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "LIBRO";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "FechPrestamo";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "FecheEntrega";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.Width = 125;
            // 
            // Column5
            // 
            Column5.HeaderText = "Estado";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.Width = 125;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(43, 173);
            label15.Name = "label15";
            label15.RightToLeft = RightToLeft.No;
            label15.Size = new Size(208, 20);
            label15.TabIndex = 8;
            label15.Text = "VISTA PREVIA DEL REPORTE";
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.Location = new Point(699, 80);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(137, 27);
            dateTimePicker2.TabIndex = 7;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(627, 80);
            label14.Name = "label14";
            label14.Size = new Size(53, 20);
            label14.TabIndex = 6;
            label14.Text = "Hasta:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(448, 75);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(137, 27);
            dateTimePicker1.TabIndex = 5;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(387, 80);
            label13.Name = "label13";
            label13.Size = new Size(56, 20);
            label13.TabIndex = 4;
            label13.Text = "Desde:";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(202, 77);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(151, 28);
            comboBox2.TabIndex = 3;
            comboBox2.Text = "Prestamos Activos";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(43, 80);
            label12.Name = "label12";
            label12.Size = new Size(136, 20);
            label12.TabIndex = 2;
            label12.Text = "Tipo de Reportes: ";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(453, 22);
            label11.Name = "label11";
            label11.RightToLeft = RightToLeft.No;
            label11.Size = new Size(132, 20);
            label11.TabIndex = 1;
            label11.Text = "Generar Reportes";
            // 
            // FormReportes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 550);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(dataGridView2);
            Controls.Add(label15);
            Controls.Add(dateTimePicker2);
            Controls.Add(label14);
            Controls.Add(dateTimePicker1);
            Controls.Add(label13);
            Controls.Add(comboBox2);
            Controls.Add(label12);
            Controls.Add(label11);
            Name = "FormReportes";
            Text = "Reportes";
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button3;
        private Button button2;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn COLUM;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private Label label15;
        private DateTimePicker dateTimePicker2;
        private Label label14;
        private DateTimePicker dateTimePicker1;
        private Label label13;
        private ComboBox comboBox2;
        private Label label12;
        private Label label11;
    }
    }