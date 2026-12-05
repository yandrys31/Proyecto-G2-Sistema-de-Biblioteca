namespace Proyecto_G2___Yandry_Cepeda.Vista
{
    partial class FormLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            pnlContenedor = new Panel();
            label6 = new Label();
            pictureBox5 = new PictureBox();
            panel2 = new Panel();
            pictureBox4 = new PictureBox();
            txtPassword = new TextBox();
            label5 = new Label();
            pnlHeader = new Panel();
            pictureBox2 = new PictureBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            btnIngresar = new Button();
            lblPassword = new Label();
            lblUsuario = new Label();
            panel1 = new Panel();
            pictureBox3 = new PictureBox();
            txtUsuario = new TextBox();
            label7 = new Label();
            label8 = new Label();
            pnlContenedor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pnlContenedor
            // 
            pnlContenedor.BackColor = Color.FromArgb(246, 241, 231);
            pnlContenedor.Controls.Add(label8);
            pnlContenedor.Controls.Add(label7);
            pnlContenedor.Controls.Add(label6);
            pnlContenedor.Controls.Add(pictureBox5);
            pnlContenedor.Controls.Add(panel2);
            pnlContenedor.Controls.Add(label5);
            pnlContenedor.Controls.Add(pnlHeader);
            pnlContenedor.Controls.Add(label1);
            pnlContenedor.Controls.Add(btnIngresar);
            pnlContenedor.Controls.Add(lblPassword);
            pnlContenedor.Controls.Add(lblUsuario);
            pnlContenedor.Controls.Add(panel1);
            pnlContenedor.Dock = DockStyle.Fill;
            pnlContenedor.Location = new Point(0, 0);
            pnlContenedor.Margin = new Padding(3, 4, 3, 4);
            pnlContenedor.Name = "pnlContenedor";
            pnlContenedor.Size = new Size(1201, 840);
            pnlContenedor.TabIndex = 1;
            pnlContenedor.Paint += pnlContenedor_Paint;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(31, 58, 95);
            label6.Location = new Point(871, 478);
            label6.Name = "label6";
            label6.Size = new Size(203, 20);
            label6.TabIndex = 9;
            label6.Text = "¿Olvidaste tu contraseña?";
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.FromArgb(31, 58, 95);
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(894, 564);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(28, 27);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 4;
            pictureBox5.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(pictureBox4);
            panel2.Controls.Add(txtPassword);
            panel2.Location = new Point(690, 415);
            panel2.Name = "panel2";
            panel2.Size = new Size(384, 50);
            panel2.TabIndex = 8;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(7, 8);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(38, 34);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 3;
            pictureBox4.TabStop = false;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.White;
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.ForeColor = Color.FromArgb(43, 43, 43);
            txtPassword.Location = new Point(60, 14);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(298, 23);
            txtPassword.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = SystemColors.ControlDarkDark;
            label5.Location = new Point(690, 246);
            label5.Name = "label5";
            label5.Size = new Size(303, 20);
            label5.TabIndex = 6;
            label5.Text = "Introduce tus datos para acceder a tu cuenta";
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(31, 58, 95);
            pnlHeader.Controls.Add(pictureBox2);
            pnlHeader.Controls.Add(label4);
            pnlHeader.Controls.Add(label3);
            pnlHeader.Controls.Add(label2);
            pnlHeader.Controls.Add(pictureBox1);
            pnlHeader.Location = new Point(-10, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(600, 846);
            pnlHeader.TabIndex = 0;
            pnlHeader.Paint += pnlHeader_Paint;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(47, 93, 140);
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(32, 60);
            pictureBox2.Margin = new Padding(3, 4, 3, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(37, 40);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Bell MT", 22.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(75, 58);
            label4.Name = "label4";
            label4.Size = new Size(244, 42);
            label4.TabIndex = 9;
            label4.Text = "Lumina Libros";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(58, 728);
            label3.Name = "label3";
            label3.Size = new Size(366, 46);
            label3.TabIndex = 8;
            label3.Text = "Consulta el catálogo y gestiona tus préstamos \r\nen un solo lugar.";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Modern No. 20", 28F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(58, 626);
            label2.Name = "label2";
            label2.Size = new Size(348, 96);
            label2.TabIndex = 7;
            label2.Text = "Qué gusto\r\ntenerte de vuelta";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(98, 193);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(407, 323);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Baskerville Old Face", 35F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(31, 58, 95);
            label1.Location = new Point(689, 178);
            label1.Name = "label1";
            label1.Size = new Size(332, 67);
            label1.TabIndex = 0;
            label1.Text = "Inicia sesión";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnIngresar
            // 
            btnIngresar.BackColor = Color.FromArgb(31, 58, 95);
            btnIngresar.Cursor = Cursors.Hand;
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnIngresar.ForeColor = Color.White;
            btnIngresar.Location = new Point(689, 553);
            btnIngresar.Margin = new Padding(3, 4, 3, 4);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(385, 47);
            btnIngresar.TabIndex = 4;
            btnIngresar.Text = "Entrar       ";
            btnIngresar.UseVisualStyleBackColor = false;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(43, 43, 43);
            lblPassword.Location = new Point(689, 389);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(99, 23);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Contraseña";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsuario.ForeColor = Color.FromArgb(43, 43, 43);
            lblUsuario.Location = new Point(689, 299);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(70, 23);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "Usuario";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(txtUsuario);
            panel1.Location = new Point(689, 325);
            panel1.Name = "panel1";
            panel1.Size = new Size(384, 50);
            panel1.TabIndex = 7;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(7, 9);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(38, 34);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.White;
            txtUsuario.BorderStyle = BorderStyle.None;
            txtUsuario.Font = new Font("Segoe UI", 10F);
            txtUsuario.ForeColor = Color.FromArgb(43, 43, 43);
            txtUsuario.Location = new Point(60, 14);
            txtUsuario.Margin = new Padding(3, 4, 3, 4);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(298, 23);
            txtUsuario.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe Fluent Icons", 9F, FontStyle.Bold);
            label7.ForeColor = Color.FromArgb(31, 58, 95);
            label7.Location = new Point(689, 58);
            label7.Name = "label7";
            label7.Size = new Size(175, 15);
            label7.TabIndex = 10;
            label7.Text = "PORTAL DE LA BIBLIOTECA";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe Fluent Icons", 30F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(184, 137, 59);
            label8.Location = new Point(657, 27);
            label8.Name = "label8";
            label8.Size = new Size(35, 50);
            label8.TabIndex = 11;
            label8.Text = "-";
            label8.Click += label8_Click;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 241, 231);
            ClientSize = new Size(1201, 840);
            Controls.Add(pnlContenedor);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Acceso al Sistema";
            Load += FormLogin_Load;
            pnlContenedor.ResumeLayout(false);
            pnlContenedor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnlContenedor;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Button btnIngresar;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel pnlHeader;
        private Label label2;
        private Label label4;
        private Label label3;
        private PictureBox pictureBox2;
        private Label label5;
        private Panel panel2;
        private TextBox txtPassword;
        private Panel panel1;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox5;
        private Label label6;
        private Label label7;
        private Label label8;
    }
}