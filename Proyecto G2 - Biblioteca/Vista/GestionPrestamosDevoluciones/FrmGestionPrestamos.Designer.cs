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
            groupBox1 = new GroupBox();
            panel3 = new Panel();
            txtLibroPrestado = new TextBox();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            label4 = new Label();
            TxtCI = new TextBox();
            label1 = new Label();
            panel2 = new Panel();
            label2 = new Label();
            panel4 = new Panel();
            LBL1 = new Label();
            menuStrip1 = new MenuStrip();
            ulaToolStripMenuItem = new ToolStripMenuItem();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(246, 241, 231);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(menuStrip1);
            panel1.Location = new Point(52, 27);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1071, 578);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(220, 228, 238);
            groupBox1.FlatStyle = FlatStyle.System;
            groupBox1.Location = new Point(620, 160);
            groupBox1.Margin = new Padding(4, 3, 4, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 3, 4, 3);
            groupBox1.Size = new Size(314, 348);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "......hiSTORIAL BETA.....";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(220, 228, 238);
            panel3.Controls.Add(txtLibroPrestado);
            panel3.Controls.Add(button4);
            panel3.Controls.Add(button3);
            panel3.Controls.Add(button2);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(TxtCI);
            panel3.Controls.Add(label1);
            panel3.Location = new Point(61, 121);
            panel3.Margin = new Padding(4, 3, 4, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(427, 261);
            panel3.TabIndex = 1;
            // 
            // txtLibroPrestado
            // 
            txtLibroPrestado.Location = new Point(203, 94);
            txtLibroPrestado.Name = "txtLibroPrestado";
            txtLibroPrestado.Size = new Size(193, 23);
            txtLibroPrestado.TabIndex = 10;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(107, 114, 128);
            button4.ForeColor = SystemColors.ButtonHighlight;
            button4.Location = new Point(309, 193);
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
            button3.BackColor = Color.Red;
            button3.ForeColor = SystemColors.ButtonHighlight;
            button3.Location = new Point(215, 193);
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
            button2.ForeColor = SystemColors.ButtonHighlight;
            button2.Location = new Point(120, 194);
            button2.Margin = new Padding(4, 3, 4, 3);
            button2.Name = "button2";
            button2.Size = new Size(88, 27);
            button2.TabIndex = 7;
            button2.Text = "DEVOLVER";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(31, 58, 95);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(26, 193);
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
            label4.ForeColor = SystemColors.ActiveCaptionText;
            label4.Location = new Point(75, 92);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(102, 15);
            label4.TabIndex = 5;
            label4.Text = " LIBRO PRESTADO";
            label4.Click += label4_Click;
            // 
            // TxtCI
            // 
            TxtCI.Location = new Point(203, 29);
            TxtCI.Margin = new Padding(4, 3, 4, 3);
            TxtCI.MaxLength = 10;
            TxtCI.Name = "TxtCI";
            TxtCI.Size = new Size(193, 23);
            TxtCI.TabIndex = 2;
            TxtCI.TextChanged += TxtCI_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(92, 32);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(92, 15);
            label1.TabIndex = 1;
            label1.Text = "CEDULA/CI/DNI";
            label1.Click += label1_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(31, 58, 95);
            panel2.Controls.Add(label2);
            panel2.ForeColor = SystemColors.ButtonHighlight;
            panel2.Location = new Point(264, 46);
            panel2.Margin = new Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(525, 46);
            panel2.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Tai Le", 15.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(6, 16);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(429, 26);
            label2.TabIndex = 1;
            label2.Text = "GESTION DE PRESTAMOS Y DEVOLUCIONES";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(31, 58, 95);
            panel4.Controls.Add(LBL1);
            panel4.ForeColor = SystemColors.ButtonHighlight;
            panel4.Location = new Point(620, 121);
            panel4.Margin = new Padding(4, 3, 4, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(314, 32);
            panel4.TabIndex = 0;
            // 
            // LBL1
            // 
            LBL1.AutoSize = true;
            LBL1.Location = new Point(106, 0);
            LBL1.Margin = new Padding(4, 0, 4, 0);
            LBL1.Name = "LBL1";
            LBL1.Size = new Size(64, 15);
            LBL1.TabIndex = 0;
            LBL1.Text = "HISTORIAL";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { ulaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(7, 2, 0, 2);
            menuStrip1.Size = new Size(1071, 24);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // ulaToolStripMenuItem
            // 
            ulaToolStripMenuItem.Name = "ulaToolStripMenuItem";
            ulaToolStripMenuItem.Size = new Size(58, 20);
            ulaToolStripMenuItem.Text = "gestion";
            // 
            // FrmGestionPrestamos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1197, 660);
            Controls.Add(panel1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmGestionPrestamos";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label LBL1;
        private System.Windows.Forms.Label label4;

        public TextBox TxtLibroPrestado { get; private set; }

        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox TxtCI;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ulaToolStripMenuItem;
        private TextBox txtLibroPrestado;
    }
}