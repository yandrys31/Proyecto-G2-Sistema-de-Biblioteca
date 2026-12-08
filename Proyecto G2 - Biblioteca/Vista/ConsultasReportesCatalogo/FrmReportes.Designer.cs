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
            // label14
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
            // label13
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
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(43, 80);
            label12.Name = "label12";
            label12.Size = new Size(130, 20);
            label12.TabIndex = 2;
            label12.Text = "Tipo de Reportes: ";
            // 
            // label11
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
            AutoScaleDimensions = new SizeF(8F, 20F);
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
            PerformLayout();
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