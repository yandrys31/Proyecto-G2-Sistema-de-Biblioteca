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
            dtpHasta = new DateTimePicker();
            dtpDesde = new DateTimePicker();
            cmbTipoReporte = new ComboBox();
            panel1 = new Panel();
            panel6 = new Panel();
            label4 = new Label();
            label5 = new Label();
            panel2 = new Panel();
            label3 = new Label();
            label2 = new Label();
            lblCategoria = new Label();
            label1 = new Label();
            panel5 = new Panel();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).BeginInit();
            panel1.SuspendLayout();
            panel6.SuspendLayout();
            panel2.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // btnExportarPdf
            // 
            btnExportarPdf.ForeColor = Color.Black;
            btnExportarPdf.Location = new Point(889, 122);
            btnExportarPdf.Name = "btnExportarPdf";
            btnExportarPdf.Size = new Size(147, 44);
            btnExportarPdf.TabIndex = 11;
            btnExportarPdf.Text = "Exportar PDF";
            btnExportarPdf.UseVisualStyleBackColor = true;
            // 
            // btnGenerarReporte
            // 
            btnGenerarReporte.Location = new Point(889, 172);
            btnGenerarReporte.Name = "btnGenerarReporte";
            btnGenerarReporte.Size = new Size(147, 45);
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
            dgvReportes.Location = new Point(171, 46);
            dgvReportes.Name = "dgvReportes";
            dgvReportes.RowHeadersWidth = 51;
            dgvReportes.Size = new Size(655, 301);
            dgvReportes.TabIndex = 9;
            // 
            // Column1
            // 
            Column1.Name = "Column1";
            // 
            // COLUM
            // 
            COLUM.Name = "COLUM";
            // 
            // Column2
            // 
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.Name = "Column5";
            // 
            // dtpHasta
            // 
            dtpHasta.Format = DateTimePickerFormat.Custom;
            dtpHasta.Location = new Point(769, 92);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(137, 23);
            dtpHasta.TabIndex = 7;
            // 
            // dtpDesde
            // 
            dtpDesde.Format = DateTimePickerFormat.Custom;
            dtpDesde.Location = new Point(537, 94);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(137, 23);
            dtpDesde.TabIndex = 5;
            dtpDesde.ValueChanged += dtpDesde_ValueChanged;
            // 
            // cmbTipoReporte
            // 
            cmbTipoReporte.FormattingEnabled = true;
            cmbTipoReporte.Location = new Point(279, 95);
            cmbTipoReporte.Name = "cmbTipoReporte";
            cmbTipoReporte.Size = new Size(151, 23);
            cmbTipoReporte.TabIndex = 3;
            cmbTipoReporte.SelectedIndexChanged += cmbTipoReporte_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(246, 241, 231);
            panel1.Controls.Add(panel6);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel5);
            panel1.Location = new Point(-8, -19);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1195, 797);
            panel1.TabIndex = 73;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(31, 58, 95);
            panel6.Controls.Add(label4);
            panel6.Controls.Add(label5);
            panel6.Location = new Point(-55, 20);
            panel6.Margin = new Padding(3, 2, 3, 2);
            panel6.Name = "panel6";
            panel6.Size = new Size(1247, 92);
            panel6.TabIndex = 71;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(89, 32);
            label4.Name = "label4";
            label4.Size = new Size(130, 36);
            label4.TabIndex = 2;
            label4.Text = "Reportes";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Palatino Linotype", 7F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(94, 20);
            label5.Name = "label5";
            label5.Size = new Size(136, 15);
            label5.TabIndex = 1;
            label5.Text = "BIBLIOTECA / REPORTES";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(label3);
            panel2.Controls.Add(dtpHasta);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(lblCategoria);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(dtpDesde);
            panel2.Controls.Add(cmbTipoReporte);
            panel2.Location = new Point(34, 135);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(1125, 202);
            panel2.TabIndex = 73;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            label3.Location = new Point(769, 63);
            label3.Name = "label3";
            label3.Size = new Size(46, 18);
            label3.TabIndex = 46;
            label3.Text = "Hasta";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            label2.Location = new Point(533, 65);
            label2.Name = "label2";
            label2.Size = new Size(49, 18);
            label2.TabIndex = 45;
            label2.Text = "Desde";
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Microsoft Tai Le", 10F, FontStyle.Bold);
            lblCategoria.Location = new Point(279, 65);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(129, 18);
            lblCategoria.TabIndex = 44;
            lblCategoria.Text = "Tipos de Reportes";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(31, 58, 95);
            label1.Location = new Point(10, 9);
            label1.Name = "label1";
            label1.Size = new Size(77, 21);
            label1.TabIndex = 43;
            label1.Text = "Reportes";
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(label7);
            panel5.Controls.Add(btnExportarPdf);
            panel5.Controls.Add(btnGenerarReporte);
            panel5.Controls.Add(dgvReportes);
            panel5.Location = new Point(34, 377);
            panel5.Margin = new Padding(3, 2, 3, 2);
            panel5.Name = "panel5";
            panel5.Size = new Size(1125, 376);
            panel5.TabIndex = 74;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(31, 58, 95);
            label7.Location = new Point(19, 14);
            label7.Name = "label7";
            label7.Size = new Size(100, 21);
            label7.TabIndex = 47;
            label7.Text = "Vista Previa";
            // 
            // FrmReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1179, 758);
            Controls.Add(panel1);
            Name = "FrmReportes";
            Text = "Reportes";
            Load += FrmReportes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReportes).EndInit();
            panel1.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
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
        private DateTimePicker dtpHasta;
        private DateTimePicker dtpDesde;
        private ComboBox cmbTipoReporte;
        private Panel panel1;
        private Panel panel6;
        private Label label4;
        private Label label5;
        private Panel panel2;
        private Label label1;
        private Panel panel5;
        private Label label7;
        private Label label2;
        private Label lblCategoria;
        private Label label3;
    }
}