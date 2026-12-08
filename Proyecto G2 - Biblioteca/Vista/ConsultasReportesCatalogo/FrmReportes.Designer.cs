namespace Proyecto_G2___Yandry_Cepeda.Vista
{
    partial class FrmReportes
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
            btnExportarPdf = new Button();
            btnGenerarReporte = new Button();
            dgvReportes = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            COLUM = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            label15 = new Label();
            dtpHasta = new DateTimePicker();
            label14 = new Label();
            dtpDesde = new DateTimePicker();
            label13 = new Label();
            cmbTipoReporte = new ComboBox();
            label12 = new Label();
            label11 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).BeginInit();
            SuspendLayout();
            // 
            // btnExportarPdf
            // 
            btnExportarPdf.Location = new Point(894, 156);
            btnExportarPdf.Name = "btnExportarPdf";
            btnExportarPdf.Size = new Size(147, 55);
            btnExportarPdf.TabIndex = 11;
            btnExportarPdf.Text = "Exportar PDF";
            btnExportarPdf.UseVisualStyleBackColor = true;
            // 
            // btnGenerarReporte
            // 
            btnGenerarReporte.Location = new Point(894, 63);
            btnGenerarReporte.Name = "btnGenerarReporte";
            btnGenerarReporte.Size = new Size(147, 55);
            btnGenerarReporte.TabIndex = 10;
            btnGenerarReporte.Text = "Generar Reporte";
            btnGenerarReporte.UseVisualStyleBackColor = true;
            btnGenerarReporte.Click += btnGenerarReporte_Click;
            // 
            // dgvReportes
            // 
            dgvReportes.BackgroundColor = SystemColors.Window;
            dgvReportes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReportes.Columns.AddRange(new DataGridViewColumn[] { Column1, COLUM, Column2, Column3, Column4, Column5 });
            dgvReportes.Location = new Point(132, 233);
            dgvReportes.Name = "dgvReportes";
            dgvReportes.RowHeadersWidth = 51;
            dgvReportes.Size = new Size(806, 218);
            dgvReportes.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Palatino Linotype", 7F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(94, 20);
            label3.Name = "label3";
            label3.Size = new Size(146, 15);
            label3.TabIndex = 1;
            label3.Text = "BIBLIOTECA / PRESTAMOS";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(panel14);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(pictureBox5);
            panel2.Controls.Add(btnConsultar);
            panel2.Controls.Add(btnLimpiar);
            panel2.Controls.Add(lblCategoria);
            panel2.Controls.Add(lblCriterio);
            panel2.Location = new Point(26, 121);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(1134, 130);
            panel2.TabIndex = 19;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(203, 213, 225);
            panel4.Controls.Add(dateTimePicker1);
            panel4.Location = new Point(553, 64);
            panel4.Margin = new Padding(3, 2, 3, 2);
            panel4.Name = "panel4";
            panel4.Size = new Size(193, 36);
            panel4.TabIndex = 76;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarTitleForeColor = SystemColors.ActiveCaption;
            dateTimePicker1.CalendarTrailingForeColor = Color.FromArgb(203, 213, 225);
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(12, 8);
            dateTimePicker1.Margin = new Padding(3, 2, 3, 2);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(171, 23);
            dateTimePicker1.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            label5.Location = new Point(553, 44);
            label5.Name = "label5";
            label5.Size = new Size(46, 18);
            label5.TabIndex = 75;
            label5.Text = "Hasta";
            // 
            // panel14
            // 
            panel14.BackColor = Color.FromArgb(203, 213, 225);
            panel14.Controls.Add(dtpFechaPublicacion);
            panel14.Location = new Point(346, 64);
            panel14.Margin = new Padding(3, 2, 3, 2);
            panel14.Name = "panel14";
            panel14.Size = new Size(193, 36);
            panel14.TabIndex = 74;
            // 
            // dtpFechaPublicacion
            // 
            dtpFechaPublicacion.CalendarTitleForeColor = SystemColors.ActiveCaption;
            dtpFechaPublicacion.CalendarTrailingForeColor = Color.FromArgb(203, 213, 225);
            dtpFechaPublicacion.Format = DateTimePickerFormat.Short;
            dtpFechaPublicacion.Location = new Point(12, 8);
            dtpFechaPublicacion.Margin = new Padding(3, 2, 3, 2);
            dtpFechaPublicacion.Name = "dtpFechaPublicacion";
            dtpFechaPublicacion.Size = new Size(171, 23);
            dtpFechaPublicacion.TabIndex = 12;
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
            label1.Size = new Size(141, 21);
            label1.TabIndex = 43;
            label1.Text = "Generar Reportes";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(31, 58, 95);
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(844, 50);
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
            pictureBox5.Location = new Point(844, 84);
            pictureBox5.Margin = new Padding(3, 2, 3, 2);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(18, 16);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 42;
            pictureBox5.TabStop = false;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.FromArgb(31, 58, 95);
            btnConsultar.Cursor = Cursors.Hand;
            btnConsultar.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
            btnConsultar.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultar.ForeColor = Color.White;
            btnConsultar.Location = new Point(819, 44);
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
            btnLimpiar.Location = new Point(819, 80);
            btnLimpiar.Margin = new Padding(3, 2, 3, 2);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(139, 28);
            btnLimpiar.TabIndex = 41;
            btnLimpiar.Text = "     Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            lblCategoria.Location = new Point(24, 44);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(129, 18);
            lblCategoria.TabIndex = 33;
            lblCategoria.Text = "Tipos de Reportes";
            // 
            // lblCriterio
            // 
            lblCriterio.AutoSize = true;
            lblCriterio.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            lblCriterio.Location = new Point(346, 44);
            lblCriterio.Name = "lblCriterio";
            lblCriterio.Size = new Size(49, 18);
            lblCriterio.TabIndex = 35;
            lblCriterio.Text = "Desde";
            // 
            // panel11
            // 
            panel11.BackColor = Color.White;
            panel11.Controls.Add(pictureBox1);
            panel11.Controls.Add(button1);
            panel11.Controls.Add(dgvResultados);
            panel11.Controls.Add(label2);
            panel11.Location = new Point(26, 284);
            panel11.Margin = new Padding(3, 2, 3, 2);
            panel11.Name = "panel11";
            panel11.Size = new Size(1134, 310);
            panel11.TabIndex = 18;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(985, 18);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(18, 16);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 43;
            pictureBox1.TabStop = false;
            // 
            // button1
            // 
            button1.BackColor = Color.White;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(47, 93, 140);
            button1.Location = new Point(974, 12);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(139, 28);
            button1.TabIndex = 40;
            button1.Text = "     Exportar PDF";
            button1.UseVisualStyleBackColor = false;
            // 
            // dgvResultados
            // 
            label15.AutoSize = true;
            label15.Location = new Point(43, 173);
            label15.Name = "label15";
            label15.RightToLeft = RightToLeft.No;
            label15.Size = new Size(193, 20);
            label15.TabIndex = 8;
            label15.Text = "VISTA PREVIA DEL REPORTE";
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Custom;
            dtpHasta.Location = new Point(699, 80);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(137, 27);
            dtpHasta.TabIndex = 7;
            // 
            // colTitulo
            // 
            label14.AutoSize = true;
            label14.Location = new Point(627, 80);
            label14.Name = "label14";
            label14.Size = new Size(50, 20);
            label14.TabIndex = 6;
            label14.Text = "Hasta:";
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Custom;
            dtpDesde.Location = new Point(448, 75);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(137, 27);
            dtpDesde.TabIndex = 5;
            dtpDesde.ValueChanged += dtpDesde_ValueChanged;
            // 
            // colCategoria
            // 
            label13.AutoSize = true;
            label13.Location = new Point(387, 80);
            label13.Name = "label13";
            label13.Size = new Size(54, 20);
            label13.TabIndex = 4;
            label13.Text = "Desde:";
            // 
            // cmbTipoReporte
            // 
            cmbTipoReporte.FormattingEnabled = true;
            cmbTipoReporte.Location = new Point(202, 77);
            cmbTipoReporte.Name = "cmbTipoReporte";
            cmbTipoReporte.Size = new Size(151, 28);
            cmbTipoReporte.TabIndex = 3;
            cmbTipoReporte.SelectedIndexChanged += cmbTipoReporte_SelectedIndexChanged;
            // 
            // colEjemplares
            // 
            label12.AutoSize = true;
            label12.Location = new Point(43, 80);
            label12.Name = "label12";
            label12.Size = new Size(130, 20);
            label12.TabIndex = 2;
            label12.Text = "Tipo de Reportes: ";
            // 
            // label2
            // 
            label11.AutoSize = true;
            label11.Location = new Point(453, 22);
            label11.Name = "label11";
            label11.RightToLeft = RightToLeft.No;
            label11.Size = new Size(124, 20);
            label11.TabIndex = 1;
            label11.Text = "Generar Reportes";
            // 
            // FrmReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1080, 550);
            Controls.Add(btnExportarPdf);
            Controls.Add(btnGenerarReporte);
            Controls.Add(dgvReportes);
            Controls.Add(label15);
            Controls.Add(dtpHasta);
            Controls.Add(label14);
            Controls.Add(dtpDesde);
            Controls.Add(label13);
            Controls.Add(cmbTipoReporte);
            Controls.Add(label12);
            Controls.Add(label11);
            Name = "FrmReportes";
            Text = "Reportes";
            Load += FrmReportes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReportes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        // --- DECLARACIONES CORREGIDAS ---
        private Button btnExportarPdf;
        private Button btnGenerarReporte;
        private DataGridView dgvReportes;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn COLUM;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private Label label15;
        private DateTimePicker dtpHasta;
        private Label label14;
        private DateTimePicker dtpDesde;
        private Label label13;
        private ComboBox cmbTipoReporte;
        private Label label12;
        private Label label11;
    }
}