namespace Proyecto_G2___Yandry_Cepeda.Vista.GestionPrestamosDevoluciones
{
    partial class FrmGestionPrestamos
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            panel3 = new Panel();
            panel2 = new Panel();
            TxtCI = new TextBox();
            label2 = new Label();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            label4 = new Label();
            label1 = new Label();
            panel6 = new Panel();
            txtLibroPrestado = new TextBox();
            panel4 = new Panel();
            label6 = new Label();
            panel5 = new Panel();
            label3 = new Label();
            label5 = new Label();
            groupBox1 = new GroupBox();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(246, 241, 231);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel5);
            panel1.Controls.Add(groupBox1);
            panel1.Location = new Point(1, -4);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1054, 634);
            panel1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(panel2);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(button4);
            panel3.Controls.Add(button3);
            panel3.Controls.Add(button2);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(panel6);
            panel3.Location = new Point(61, 104);
            panel3.Margin = new Padding(4, 3, 4, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(427, 261);
            panel3.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(203, 213, 225);
            panel2.Controls.Add(TxtCI);
            panel2.Location = new Point(39, 67);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(328, 36);
            panel2.TabIndex = 17;
            // 
            // TxtCI
            // 
            TxtCI.BackColor = Color.FromArgb(203, 213, 225);
            TxtCI.BorderStyle = BorderStyle.None;
            TxtCI.Location = new Point(9, 9);
            TxtCI.Margin = new Padding(4, 3, 4, 3);
            TxtCI.MaxLength = 10;
            TxtCI.Name = "TxtCI";
            TxtCI.Size = new Size(311, 16);
            TxtCI.TabIndex = 2;
            TxtCI.TextChanged += TxtCI_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(31, 58, 95);
            label2.Location = new Point(26, 11);
            label2.Name = "label2";
            label2.Size = new Size(122, 21);
            label2.TabIndex = 16;
            label2.Text = "Datos del libro";
            // 
            // button4
            // 
            button4.BackColor = Color.DimGray;
            button4.FlatStyle = FlatStyle.Popup;
            button4.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            button4.ForeColor = SystemColors.ButtonHighlight;
            button4.Location = new Point(310, 208);
            button4.Margin = new Padding(4, 3, 4, 3);
            button4.Name = "button4";
            button4.Size = new Size(88, 27);
            button4.TabIndex = 9;
            button4.Text = "HISTORIAL";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Brown;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            button3.ForeColor = SystemColors.ButtonHighlight;
            button3.Location = new Point(216, 208);
            button3.Margin = new Padding(4, 3, 4, 3);
            button3.Name = "button3";
            button3.Size = new Size(88, 27);
            button3.TabIndex = 8;
            button3.Text = "BORRAR";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(184, 137, 59);
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            button2.ForeColor = SystemColors.ActiveCaptionText;
            button2.Location = new Point(121, 209);
            button2.Margin = new Padding(4, 3, 4, 3);
            button2.Name = "button2";
            button2.Size = new Size(88, 26);
            button2.TabIndex = 7;
            button2.Text = "DEVOLVER";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(31, 58, 95);
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(27, 208);
            button1.Margin = new Padding(4, 3, 4, 3);
            button1.Name = "button1";
            button1.Size = new Size(88, 27);
            button1.TabIndex = 6;
            button1.Text = "PRESTAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(39, 118);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(100, 14);
            label4.TabIndex = 5;
            label4.Text = " LIBRO PRESTADO";
            label4.Click += label4_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(39, 50);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(90, 14);
            label1.TabIndex = 1;
            label1.Text = "CEDULA/CI/DNI";
            label1.Click += label1_Click;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(203, 213, 225);
            panel6.Controls.Add(txtLibroPrestado);
            panel6.Location = new Point(39, 135);
            panel6.Margin = new Padding(3, 2, 3, 2);
            panel6.Name = "panel6";
            panel6.Size = new Size(328, 36);
            panel6.TabIndex = 18;
            // 
            // txtLibroPrestado
            // 
            txtLibroPrestado.BackColor = Color.FromArgb(203, 213, 225);
            txtLibroPrestado.BorderStyle = BorderStyle.None;
            txtLibroPrestado.Location = new Point(5, 7);
            txtLibroPrestado.Name = "txtLibroPrestado";
            txtLibroPrestado.Size = new Size(314, 16);
            txtLibroPrestado.TabIndex = 10;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(220, 228, 238);
            panel4.Controls.Add(label6);
            panel4.ForeColor = SystemColors.ButtonHighlight;
            panel4.Location = new Point(497, 104);
            panel4.Margin = new Padding(4, 3, 4, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(541, 39);
            panel4.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(31, 58, 95);
            label6.Location = new Point(6, 4);
            label6.Name = "label6";
            label6.Size = new Size(75, 21);
            label6.TabIndex = 19;
            label6.Text = "Historial";
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(31, 58, 95);
            panel5.Controls.Add(label3);
            panel5.Controls.Add(label5);
            panel5.Location = new Point(-59, 5);
            panel5.Margin = new Padding(3, 2, 3, 2);
            panel5.Name = "panel5";
            panel5.Size = new Size(1110, 94);
            panel5.TabIndex = 70;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(87, 30);
            label3.Name = "label3";
            label3.Size = new Size(487, 36);
            label3.TabIndex = 2;
            label3.Text = "Gestion de Prestamos y Devoluciones";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Palatino Linotype", 7F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(95, 19);
            label5.Name = "label5";
            label5.Size = new Size(129, 15);
            label5.TabIndex = 1;
            label5.Text = "BIBLIOTECA / GESTION";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.FlatStyle = FlatStyle.System;
            groupBox1.Location = new Point(497, 115);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(541, 463);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Enter += groupBox1_Enter;
            // 
            // FrmGestionPrestamos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1051, 630);
            Controls.Add(panel1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmGestionPrestamos";
            Text = "Prestamos y devoluciones";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RedondeoHelper.Redondear(panel2, 15);
            RedondeoHelper.Redondear(panel3, 15);
            RedondeoHelper.Redondear(panel6, 15);
            RedondeoHelper.Redondear(panel4, 15);

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label4;

        public TextBox TxtLibroPrestado { get; private set; }


        private System.Windows.Forms.TextBox TxtCI;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private TextBox txtLibroPrestado;
        private Panel panel5;
        private Label label3;
        private Label label5;
        private Label label2;
        private Panel panel2;
        private Panel panel6;
        private Label label6;
    }
}