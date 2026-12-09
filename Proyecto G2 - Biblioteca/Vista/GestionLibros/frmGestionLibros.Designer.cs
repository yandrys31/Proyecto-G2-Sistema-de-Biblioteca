namespace Proyecto_G2___Yandry_Cepeda.Vistas
{
    partial class FrmGestionLibros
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGestionLibros));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblIsbn = new Label();
            txtIsbn = new TextBox();
            lblTitulo = new Label();
            txtTitulo = new TextBox();
            lblAutor = new Label();
            cboAutor = new ComboBox();
            lblCategoria = new Label();
            lblEditorial = new Label();
            cboEditorial = new ComboBox();
            lblFechaPublicacion = new Label();
            dtpFechaPublicacion = new DateTimePicker();
            lblEjemplares = new Label();
            nudEjemplares = new NumericUpDown();
            chkDisponible = new CheckBox();
            btnRegistrar = new Button();
            btnConsultar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            panel1 = new Panel();
            panel2 = new Panel();
            panel6 = new Panel();
            cboCategoria = new ComboBox();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            panel10 = new Panel();
            label1 = new Label();
            panel3 = new Panel();
            panel4 = new Panel();
            panel5 = new Panel();
            panel7 = new Panel();
            panel8 = new Panel();
            panel9 = new Panel();
            panel12 = new Panel();
            label4 = new Label();
            label5 = new Label();
            dgvLibros = new DataGridView();
            colIsbn = new DataGridViewTextBoxColumn();
            colTitulo = new DataGridViewTextBoxColumn();
            colAutor = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colEditorial = new DataGridViewTextBoxColumn();
            colEjemplares = new DataGridViewTextBoxColumn();
            panel11 = new Panel();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudEjemplares).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel9.SuspendLayout();
            panel12.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).BeginInit();
            panel11.SuspendLayout();
            SuspendLayout();
            // 
            // lblIsbn
            // 
            lblIsbn.AutoSize = true;
            lblIsbn.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblIsbn.Location = new Point(35, 45);
            lblIsbn.Name = "lblIsbn";
            lblIsbn.Size = new Size(32, 14);
            lblIsbn.TabIndex = 0;
            lblIsbn.Text = "ISBN";
            // 
            // txtIsbn
            // 
            txtIsbn.BackColor = Color.FromArgb(203, 213, 225);
            txtIsbn.BorderStyle = BorderStyle.None;
            txtIsbn.Location = new Point(14, 13);
            txtIsbn.MaxLength = 17;
            txtIsbn.Name = "txtIsbn";
            txtIsbn.Size = new Size(346, 18);
            txtIsbn.TabIndex = 1;
            txtIsbn.TextChanged += txtIsbn_TextChanged;
            txtIsbn.KeyPress += txtIsbn_KeyPress_1;
            txtIsbn.Leave += txtIsbn_Leave;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblTitulo.Location = new Point(35, 130);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(37, 14);
            lblTitulo.TabIndex = 2;
            lblTitulo.Text = "Título";
            // 
            // txtTitulo
            // 
            txtTitulo.BackColor = Color.FromArgb(203, 213, 225);
            txtTitulo.BorderStyle = BorderStyle.None;
            txtTitulo.Location = new Point(17, 15);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(346, 18);
            txtTitulo.TabIndex = 3;
            txtTitulo.KeyPress += txtTitulo_KeyPress_1;
            txtTitulo.Leave += txtTitulo_Leave_1;
            // 
            // lblAutor
            // 
            lblAutor.AutoSize = true;
            lblAutor.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblAutor.Location = new Point(34, 209);
            lblAutor.Name = "lblAutor";
            lblAutor.Size = new Size(37, 14);
            lblAutor.TabIndex = 4;
            lblAutor.Text = "Autor";
            // 
            // cboAutor
            // 
            cboAutor.BackColor = Color.FromArgb(203, 213, 225);
            cboAutor.DropDownStyle = ComboBoxStyle.DropDownList;
            cboAutor.FlatStyle = FlatStyle.Popup;
            cboAutor.FormattingEnabled = true;
            cboAutor.Location = new Point(13, 10);
            cboAutor.Name = "cboAutor";
            cboAutor.Size = new Size(346, 25);
            cboAutor.TabIndex = 5;
            cboAutor.SelectedIndexChanged += cboAutor_SelectedIndexChanged_1;
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblCategoria.Location = new Point(35, 291);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(57, 14);
            lblCategoria.TabIndex = 6;
            lblCategoria.Text = "Categoría";
            // 
            // lblEditorial
            // 
            lblEditorial.AutoSize = true;
            lblEditorial.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblEditorial.Location = new Point(537, 52);
            lblEditorial.Name = "lblEditorial";
            lblEditorial.Size = new Size(50, 14);
            lblEditorial.TabIndex = 8;
            lblEditorial.Text = "Editorial";
            // 
            // cboEditorial
            // 
            cboEditorial.BackColor = Color.FromArgb(203, 213, 225);
            cboEditorial.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEditorial.FlatStyle = FlatStyle.Popup;
            cboEditorial.FormattingEnabled = true;
            cboEditorial.Location = new Point(555, 78);
            cboEditorial.Name = "cboEditorial";
            cboEditorial.Size = new Size(346, 25);
            cboEditorial.TabIndex = 9;
            cboEditorial.SelectedIndexChanged += cboEditorial_SelectedIndexChanged;
            // 
            // lblFechaPublicacion
            // 
            lblFechaPublicacion.AutoSize = true;
            lblFechaPublicacion.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblFechaPublicacion.Location = new Point(537, 130);
            lblFechaPublicacion.Name = "lblFechaPublicacion";
            lblFechaPublicacion.Size = new Size(100, 14);
            lblFechaPublicacion.TabIndex = 10;
            lblFechaPublicacion.Text = "Fecha publicación";
            // 
            // dtpFechaPublicacion
            // 
            dtpFechaPublicacion.CalendarTitleForeColor = SystemColors.ActiveCaption;
            dtpFechaPublicacion.CalendarTrailingForeColor = Color.FromArgb(203, 213, 225);
            dtpFechaPublicacion.Format = DateTimePickerFormat.Short;
            dtpFechaPublicacion.Location = new Point(555, 158);
            dtpFechaPublicacion.Name = "dtpFechaPublicacion";
            dtpFechaPublicacion.Size = new Size(346, 25);
            dtpFechaPublicacion.TabIndex = 11;
            dtpFechaPublicacion.ValueChanged += dtpFechaPublicacion_ValueChanged_1;
            // 
            // lblEjemplares
            // 
            lblEjemplares.AutoSize = true;
            lblEjemplares.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblEjemplares.Location = new Point(537, 209);
            lblEjemplares.Name = "lblEjemplares";
            lblEjemplares.Size = new Size(63, 14);
            lblEjemplares.TabIndex = 12;
            lblEjemplares.Text = "Ejemplares";
            // 
            // nudEjemplares
            // 
            nudEjemplares.BackColor = Color.FromArgb(203, 213, 225);
            nudEjemplares.BorderStyle = BorderStyle.None;
            nudEjemplares.Location = new Point(18, 12);
            nudEjemplares.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            nudEjemplares.Name = "nudEjemplares";
            nudEjemplares.Size = new Size(346, 21);
            nudEjemplares.TabIndex = 13;
            nudEjemplares.ValueChanged += nudEjemplares_ValueChanged_1;
            // 
            // chkDisponible
            // 
            chkDisponible.AutoSize = true;
            chkDisponible.Location = new Point(537, 324);
            chkDisponible.Name = "chkDisponible";
            chkDisponible.Size = new Size(92, 23);
            chkDisponible.TabIndex = 14;
            chkDisponible.Text = "Disponible";
            chkDisponible.UseVisualStyleBackColor = true;
            chkDisponible.CheckedChanged += chkDisponible_CheckedChanged_1;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(31, 58, 95);
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(31, 406);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(145, 38);
            btnRegistrar.TabIndex = 1;
            btnRegistrar.Text = "     Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnCrear_Click;
            // 
            // btnConsultar
            // 
            btnConsultar.BackColor = Color.FromArgb(47, 93, 140);
            btnConsultar.Cursor = Cursors.Hand;
            btnConsultar.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
            btnConsultar.FlatStyle = FlatStyle.Flat;
            btnConsultar.ForeColor = Color.White;
            btnConsultar.Location = new Point(199, 406);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(159, 38);
            btnConsultar.TabIndex = 2;
            btnConsultar.Text = "     Consultar";
            btnConsultar.UseVisualStyleBackColor = false;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(47, 93, 140);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(380, 406);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(159, 38);
            btnActualizar.TabIndex = 3;
            btnActualizar.Text = "     Modificar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click_1;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Brown;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(764, 406);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(159, 38);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "   Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click_1;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.DimGray;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(939, 406);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(159, 38);
            btnLimpiar.TabIndex = 8;
            btnLimpiar.Text = "   Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(246, 241, 231);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel12);
            panel1.Controls.Add(dgvLibros);
            panel1.Controls.Add(panel11);
            panel1.Location = new Point(1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1194, 747);
            panel1.TabIndex = 9;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(panel6);
            panel2.Controls.Add(pictureBox5);
            panel2.Controls.Add(pictureBox4);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(panel10);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(btnLimpiar);
            panel2.Controls.Add(lblEditorial);
            panel2.Controls.Add(lblIsbn);
            panel2.Controls.Add(btnEliminar);
            panel2.Controls.Add(cboEditorial);
            panel2.Controls.Add(btnRegistrar);
            panel2.Controls.Add(lblFechaPublicacion);
            panel2.Controls.Add(btnActualizar);
            panel2.Controls.Add(dtpFechaPublicacion);
            panel2.Controls.Add(lblEjemplares);
            panel2.Controls.Add(lblTitulo);
            panel2.Controls.Add(lblCategoria);
            panel2.Controls.Add(chkDisponible);
            panel2.Controls.Add(lblAutor);
            panel2.Controls.Add(btnConsultar);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(panel7);
            panel2.Controls.Add(panel8);
            panel2.Controls.Add(panel9);
            panel2.Location = new Point(32, 97);
            panel2.Name = "panel2";
            panel2.Size = new Size(1127, 456);
            panel2.TabIndex = 9;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(203, 213, 225);
            panel6.Controls.Add(cboCategoria);
            panel6.Location = new Point(35, 314);
            panel6.Name = "panel6";
            panel6.Size = new Size(375, 48);
            panel6.TabIndex = 19;
            // 
            // cboCategoria
            // 
            cboCategoria.BackColor = Color.FromArgb(203, 213, 225);
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.FlatStyle = FlatStyle.Popup;
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(13, 10);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(346, 25);
            cboCategoria.TabIndex = 29;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.DimGray;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(971, 415);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(20, 21);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 28;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Brown;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(791, 415);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(20, 21);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 27;
            pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.FromArgb(47, 93, 140);
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(407, 414);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(20, 21);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 26;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(47, 93, 140);
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(228, 414);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(20, 21);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 25;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(31, 58, 95);
            pictureBox1.Image = Properties.Resources.mas;
            pictureBox1.Location = new Point(66, 415);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(13, 20);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 24;
            pictureBox1.TabStop = false;
            // 
            // panel10
            // 
            panel10.BackColor = Color.Gainsboro;
            panel10.Location = new Point(3, 391);
            panel10.Name = "panel10";
            panel10.Size = new Size(1127, 1);
            panel10.TabIndex = 23;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(31, 58, 95);
            label1.Location = new Point(28, 14);
            label1.Name = "label1";
            label1.Size = new Size(122, 21);
            label1.TabIndex = 15;
            label1.Text = "Datos del libro";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(203, 213, 225);
            panel3.Controls.Add(txtIsbn);
            panel3.Location = new Point(35, 70);
            panel3.Name = "panel3";
            panel3.Size = new Size(375, 48);
            panel3.TabIndex = 16;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(203, 213, 225);
            panel4.Controls.Add(txtTitulo);
            panel4.Location = new Point(34, 149);
            panel4.Name = "panel4";
            panel4.Size = new Size(375, 48);
            panel4.TabIndex = 17;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(203, 213, 225);
            panel5.Controls.Add(cboAutor);
            panel5.Location = new Point(35, 228);
            panel5.Name = "panel5";
            panel5.Size = new Size(375, 48);
            panel5.TabIndex = 18;
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(203, 213, 225);
            panel7.Location = new Point(537, 70);
            panel7.Name = "panel7";
            panel7.Size = new Size(375, 48);
            panel7.TabIndex = 20;
            // 
            // panel8
            // 
            panel8.BackColor = Color.FromArgb(203, 213, 225);
            panel8.Location = new Point(537, 149);
            panel8.Name = "panel8";
            panel8.Size = new Size(375, 48);
            panel8.TabIndex = 21;
            // 
            // panel9
            // 
            panel9.BackColor = Color.FromArgb(203, 213, 225);
            panel9.Controls.Add(nudEjemplares);
            panel9.Location = new Point(537, 228);
            panel9.Name = "panel9";
            panel9.Size = new Size(375, 48);
            panel9.TabIndex = 22;
            // 
            // panel12
            // 
            panel12.BackColor = Color.FromArgb(31, 58, 95);
            panel12.Controls.Add(label4);
            panel12.Controls.Add(label5);
            panel12.Location = new Point(-57, 2);
            panel12.Margin = new Padding(3, 2, 3, 2);
            panel12.Name = "panel12";
            panel12.Size = new Size(1247, 82);
            panel12.TabIndex = 72;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(89, 32);
            label4.Name = "label4";
            label4.Size = new Size(196, 36);
            label4.TabIndex = 2;
            label4.Text = "Gestion Libros";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Palatino Linotype", 7F, FontStyle.Bold);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(94, 20);
            label5.Name = "label5";
            label5.Size = new Size(119, 15);
            label5.TabIndex = 1;
            label5.Text = "BIBLIOTECA / LIBROS";
            // 
            // dgvLibros
            // 
            dgvLibros.AllowUserToAddRows = false;
            dgvLibros.AllowUserToDeleteRows = false;
            dgvLibros.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dgvLibros.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLibros.BackgroundColor = SystemColors.Window;
            dgvLibros.BorderStyle = BorderStyle.None;
            dgvLibros.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLibros.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.LightSteelBlue;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvLibros.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLibros.ColumnHeadersHeight = 32;
            dgvLibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvLibros.Columns.AddRange(new DataGridViewColumn[] { colIsbn, colTitulo, colAutor, colCategoria, colEditorial, colEjemplares });
            dgvLibros.EnableHeadersVisualStyles = false;
            dgvLibros.GridColor = SystemColors.ButtonHighlight;
            dgvLibros.Location = new Point(47, 601);
            dgvLibros.MultiSelect = false;
            dgvLibros.Name = "dgvLibros";
            dgvLibros.ReadOnly = true;
            dgvLibros.RowHeadersVisible = false;
            dgvLibros.RowHeadersWidth = 51;
            dgvLibros.RowTemplate.Height = 28;
            dgvLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLibros.Size = new Size(1093, 125);
            dgvLibros.TabIndex = 10;
            dgvLibros.CellClick += dgvLibros_CellClick;
            dgvLibros.SelectionChanged += dgvLibros_SelectionChanged_1;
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
            // panel11
            // 
            panel11.BackColor = Color.White;
            panel11.Controls.Add(label2);
            panel11.Location = new Point(32, 566);
            panel11.Name = "panel11";
            panel11.Size = new Size(1130, 160);
            panel11.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(31, 58, 95);
            label2.Location = new Point(10, 7);
            label2.Name = "label2";
            label2.Size = new Size(138, 21);
            label2.TabIndex = 16;
            label2.Text = "Listado de Libros";
            // 
            // FrmGestionLibros
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1190, 755);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmGestionLibros";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestion Libros";
            WindowState = FormWindowState.Maximized;
            Load += FrmLibros_Load_1;
            ((System.ComponentModel.ISupportInitialize)nudEjemplares).EndInit();
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel9.ResumeLayout(false);
            panel12.ResumeLayout(false);
            panel12.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).EndInit();
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            ResumeLayout(false);
        }



        #endregion
        private System.Windows.Forms.Label lblIsbn;
        private System.Windows.Forms.TextBox txtIsbn;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.ComboBox cboAutor;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Label lblEditorial;
        private System.Windows.Forms.ComboBox cboEditorial;
        private System.Windows.Forms.Label lblFechaPublicacion;
        private System.Windows.Forms.DateTimePicker dtpFechaPublicacion;
        private System.Windows.Forms.Label lblEjemplares;
        private System.Windows.Forms.NumericUpDown nudEjemplares;
        private System.Windows.Forms.CheckBox chkDisponible;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.Button btnConsultar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private Button btnLimpiar;
        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Panel panel5;
        private Panel panel3;
        private Panel panel4;
        private Panel panel10;
        private Panel panel6;
        private Panel panel7;
        private Panel panel8;
        private Panel panel9;
        private DataGridView dgvLibros;
        private DataGridViewTextBoxColumn colIsbn;
        private DataGridViewTextBoxColumn colTitulo;
        private DataGridViewTextBoxColumn colAutor;
        private DataGridViewTextBoxColumn colCategoria;
        private DataGridViewTextBoxColumn colEditorial;
        private DataGridViewTextBoxColumn colEjemplares;
        private Panel panel11;
        private Label label2;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private PictureBox pictureBox4;
        private PictureBox pictureBox3;
        private PictureBox pictureBox5;
        private ComboBox cboCategoria;
        private Panel panel12;
        private Label label4;
        private Label label5;
    }
}
