namespace Proyecto_G2___Yandry_Cepeda.Vista.GestionUsuariosLectores
{
    partial class FrmUsuarios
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUsuarios));
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            pnlContenedor = new Panel();
            pnlVistaRoles = new Panel();
            panel12 = new Panel();
            dgvPermisosRol = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            label19 = new Label();
            btnRolesAccesos = new Button();
            panel3 = new Panel();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnUsuariosLectores = new Button();
            pnlVistaUsuarios = new Panel();
            panel11 = new Panel();
            pictureBox4 = new PictureBox();
            btnEliminar = new Button();
            pictureBox3 = new PictureBox();
            btnModificar = new Button();
            pictureBox2 = new PictureBox();
            btnRegistrar = new Button();
            dgvDirectorio = new DataGridView();
            colIsbn = new DataGridViewTextBoxColumn();
            colTitulo = new DataGridViewTextBoxColumn();
            colAutor = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colEditorial = new DataGridViewTextBoxColumn();
            colEjemplares = new DataGridViewTextBoxColumn();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            cmbFiltroEstado = new ComboBox();
            cmbFiltroRol = new ComboBox();
            panel9 = new Panel();
            txtBuscarDirectorio = new TextBox();
            pictureBox1 = new PictureBox();
            label15 = new Label();
            panel2 = new Panel();
            panel8 = new Panel();
            label11 = new Label();
            label7 = new Label();
            panel4 = new Panel();
            label14 = new Label();
            panel10 = new Panel();
            label8 = new Label();
            label1 = new Label();
            panel5 = new Panel();
            label13 = new Label();
            panel6 = new Panel();
            label9 = new Label();
            label5 = new Label();
            panel1 = new Panel();
            label12 = new Label();
            panel7 = new Panel();
            label10 = new Label();
            label6 = new Label();
            pnlContenedor.SuspendLayout();
            pnlVistaRoles.SuspendLayout();
            panel12.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPermisosRol).BeginInit();
            panel3.SuspendLayout();
            pnlVistaUsuarios.SuspendLayout();
            panel11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDirectorio).BeginInit();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlContenedor
            // 
            pnlContenedor.BackColor = Color.FromArgb(246, 241, 231);
            pnlContenedor.Controls.Add(pnlVistaRoles);
            pnlContenedor.Controls.Add(btnRolesAccesos);
            pnlContenedor.Controls.Add(panel3);
            pnlContenedor.Controls.Add(btnUsuariosLectores);
            pnlContenedor.Controls.Add(pnlVistaUsuarios);
            pnlContenedor.Dock = DockStyle.Fill;
            pnlContenedor.Location = new Point(0, 0);
            pnlContenedor.Name = "pnlContenedor";
            pnlContenedor.Size = new Size(1179, 758);
            pnlContenedor.TabIndex = 2;
            pnlContenedor.Paint += pnlContenedor_Paint;
            // 
            // pnlVistaRoles
            // 
            pnlVistaRoles.Controls.Add(panel12);
            pnlVistaRoles.Location = new Point(68, 197);
            pnlVistaRoles.Margin = new Padding(3, 2, 3, 2);
            pnlVistaRoles.Name = "pnlVistaRoles";
            pnlVistaRoles.Size = new Size(1043, 471);
            pnlVistaRoles.TabIndex = 17;
            // 
            // panel12
            // 
            panel12.BackColor = Color.White;
            panel12.Controls.Add(dgvPermisosRol);
            panel12.Controls.Add(label19);
            panel12.Location = new Point(3, 11);
            panel12.Margin = new Padding(3, 2, 3, 2);
            panel12.Name = "panel12";
            panel12.Size = new Size(1026, 437);
            panel12.TabIndex = 34;
            // 
            // dgvPermisosRol
            // 
            dgvPermisosRol.AllowUserToAddRows = false;
            dgvPermisosRol.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dgvPermisosRol.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPermisosRol.BackgroundColor = SystemColors.Window;
            dgvPermisosRol.BorderStyle = BorderStyle.None;
            dgvPermisosRol.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPermisosRol.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.LightSteelBlue;
            dataGridViewCellStyle2.Font = new Font("Mongolian Baiti", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvPermisosRol.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPermisosRol.ColumnHeadersHeight = 32;
            dgvPermisosRol.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPermisosRol.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dgvPermisosRol.EnableHeadersVisualStyles = false;
            dgvPermisosRol.GridColor = SystemColors.ButtonHighlight;
            dgvPermisosRol.Location = new Point(3, 50);
            dgvPermisosRol.Margin = new Padding(3, 2, 3, 2);
            dgvPermisosRol.MultiSelect = false;
            dgvPermisosRol.Name = "dgvPermisosRol";
            dgvPermisosRol.ReadOnly = true;
            dgvPermisosRol.RowHeadersVisible = false;
            dgvPermisosRol.RowHeadersWidth = 51;
            dgvPermisosRol.RowTemplate.Height = 28;
            dgvPermisosRol.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPermisosRol.Size = new Size(1020, 388);
            dgvPermisosRol.TabIndex = 28;
            dgvPermisosRol.CellClick += dgvPermisosRol_CellClick;
            dgvPermisosRol.SelectionChanged += DgvPermisosRol_SelectionChanged;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn1.FillWeight = 93.8502655F;
            dataGridViewTextBoxColumn1.HeaderText = "Funcion del sistema";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            dataGridViewTextBoxColumn1.Width = 750;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn2.FillWeight = 7.159712F;
            dataGridViewTextBoxColumn2.HeaderText = "Administrador";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            dataGridViewTextBoxColumn2.Width = 150;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn3.FillWeight = 5.96642637F;
            dataGridViewTextBoxColumn3.HeaderText = "Bibliotecario";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            dataGridViewTextBoxColumn3.Width = 150;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewTextBoxColumn4.FillWeight = 3.579856F;
            dataGridViewTextBoxColumn4.HeaderText = "Lector";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            dataGridViewTextBoxColumn4.Width = 150;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label19.ForeColor = Color.FromArgb(54, 73, 99);
            label19.Location = new Point(20, 16);
            label19.Name = "label19";
            label19.Size = new Size(160, 22);
            label19.TabIndex = 27;
            label19.Text = "Permisos por rol";
            // 
            // btnRolesAccesos
            // 
            btnRolesAccesos.BackColor = Color.White;
            btnRolesAccesos.Cursor = Cursors.Hand;
            btnRolesAccesos.FlatAppearance.BorderSize = 0;
            btnRolesAccesos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRolesAccesos.ForeColor = Color.FromArgb(31, 58, 95);
            btnRolesAccesos.Location = new Point(302, 132);
            btnRolesAccesos.Name = "btnRolesAccesos";
            btnRolesAccesos.Size = new Size(200, 35);
            btnRolesAccesos.TabIndex = 11;
            btnRolesAccesos.Text = "Roles y accesos";
            btnRolesAccesos.UseVisualStyleBackColor = false;
            btnRolesAccesos.Click += BtnRolesAccesos_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(31, 58, 95);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Location = new Point(-59, 0);
            panel3.Margin = new Padding(3, 2, 3, 2);
            panel3.Name = "panel3";
            panel3.Size = new Size(1238, 92);
            panel3.TabIndex = 10;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(87, 24);
            label4.Name = "label4";
            label4.Size = new Size(392, 36);
            label4.TabIndex = 2;
            label4.Text = "Gestion de usuarios y lectores";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Palatino Linotype", 7F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(95, 13);
            label3.Name = "label3";
            label3.Size = new Size(190, 15);
            label3.TabIndex = 1;
            label3.Text = "ADMINISTRACION DE BIBLIOTECA";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8F);
            label2.ForeColor = Color.FromArgb(224, 224, 224);
            label2.Location = new Point(95, 58);
            label2.Name = "label2";
            label2.Size = new Size(303, 13);
            label2.TabIndex = 0;
            label2.Text = "Administra personas, credenciales y acceso a tu biblioteca";
            // 
            // btnUsuariosLectores
            // 
            btnUsuariosLectores.BackColor = Color.FromArgb(219, 229, 237);
            btnUsuariosLectores.Cursor = Cursors.Hand;
            btnUsuariosLectores.FlatAppearance.BorderSize = 0;
            btnUsuariosLectores.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnUsuariosLectores.ForeColor = Color.FromArgb(31, 58, 95);
            btnUsuariosLectores.Location = new Point(70, 132);
            btnUsuariosLectores.Name = "btnUsuariosLectores";
            btnUsuariosLectores.Size = new Size(200, 35);
            btnUsuariosLectores.TabIndex = 4;
            btnUsuariosLectores.Text = "Usuarios y lectores";
            btnUsuariosLectores.UseVisualStyleBackColor = false;
            btnUsuariosLectores.Click += BtnUsuariosLectores_Click;
            // 
            // pnlVistaUsuarios
            // 
            pnlVistaUsuarios.Controls.Add(panel11);
            pnlVistaUsuarios.Controls.Add(label17);
            pnlVistaUsuarios.Controls.Add(label16);
            pnlVistaUsuarios.Controls.Add(cmbFiltroEstado);
            pnlVistaUsuarios.Controls.Add(cmbFiltroRol);
            pnlVistaUsuarios.Controls.Add(panel9);
            pnlVistaUsuarios.Controls.Add(label15);
            pnlVistaUsuarios.Controls.Add(panel2);
            pnlVistaUsuarios.Controls.Add(panel4);
            pnlVistaUsuarios.Controls.Add(panel5);
            pnlVistaUsuarios.Controls.Add(panel1);
            pnlVistaUsuarios.Location = new Point(68, 204);
            pnlVistaUsuarios.Margin = new Padding(3, 2, 3, 2);
            pnlVistaUsuarios.Name = "pnlVistaUsuarios";
            pnlVistaUsuarios.Size = new Size(1048, 473);
            pnlVistaUsuarios.TabIndex = 16;
            pnlVistaUsuarios.Paint += pnlVistaUsuarios_Paint;
            // 
            // panel11
            // 
            panel11.BackColor = Color.White;
            panel11.Controls.Add(pictureBox4);
            panel11.Controls.Add(btnEliminar);
            panel11.Controls.Add(pictureBox3);
            panel11.Controls.Add(btnModificar);
            panel11.Controls.Add(pictureBox2);
            panel11.Controls.Add(btnRegistrar);
            panel11.Controls.Add(dgvDirectorio);
            panel11.Controls.Add(label18);
            panel11.Location = new Point(24, 181);
            panel11.Margin = new Padding(3, 2, 3, 2);
            panel11.Name = "panel11";
            panel11.Size = new Size(1000, 270);
            panel11.TabIndex = 33;
            // 
            // pictureBox4
            // 
            pictureBox4.BackColor = Color.Brown;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(892, 15);
            pictureBox4.Margin = new Padding(3, 2, 3, 2);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(18, 16);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 34;
            pictureBox4.TabStop = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Brown;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(881, 9);
            btnEliminar.Margin = new Padding(3, 2, 3, 2);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(107, 28);
            btnEliminar.TabIndex = 33;
            btnEliminar.Text = "   Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.FromArgb(47, 93, 140);
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(780, 15);
            pictureBox3.Margin = new Padding(3, 2, 3, 2);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(18, 16);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 32;
            pictureBox3.TabStop = false;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.FromArgb(47, 93, 140);
            btnModificar.Cursor = Cursors.Hand;
            btnModificar.FlatAppearance.BorderColor = Color.FromArgb(31, 58, 95);
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.ForeColor = Color.White;
            btnModificar.Location = new Point(769, 8);
            btnModificar.Margin = new Padding(3, 2, 3, 2);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(107, 28);
            btnModificar.TabIndex = 31;
            btnModificar.Text = "     Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(31, 58, 95);
            pictureBox2.Image = Properties.Resources.mas;
            pictureBox2.Location = new Point(674, 16);
            pictureBox2.Margin = new Padding(3, 2, 3, 2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(11, 15);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 30;
            pictureBox2.TabStop = false;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.FromArgb(31, 58, 95);
            btnRegistrar.Cursor = Cursors.Hand;
            btnRegistrar.FlatAppearance.BorderSize = 0;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(657, 9);
            btnRegistrar.Margin = new Padding(3, 2, 3, 2);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(107, 28);
            btnRegistrar.TabIndex = 29;
            btnRegistrar.Text = "     Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click_1;
            // 
            // dgvDirectorio
            // 
            dgvDirectorio.AllowUserToAddRows = false;
            dgvDirectorio.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.BackColor = Color.WhiteSmoke;
            dgvDirectorio.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvDirectorio.BackgroundColor = SystemColors.Window;
            dgvDirectorio.BorderStyle = BorderStyle.None;
            dgvDirectorio.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDirectorio.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.LightSteelBlue;
            dataGridViewCellStyle4.Font = new Font("Mongolian Baiti", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle4.SelectionForeColor = Color.Black;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvDirectorio.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvDirectorio.ColumnHeadersHeight = 32;
            dgvDirectorio.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDirectorio.Columns.AddRange(new DataGridViewColumn[] { colIsbn, colTitulo, colAutor, colCategoria, colEditorial, colEjemplares });
            dgvDirectorio.EnableHeadersVisualStyles = false;
            dgvDirectorio.GridColor = SystemColors.ButtonHighlight;
            dgvDirectorio.Location = new Point(0, 50);
            dgvDirectorio.Margin = new Padding(3, 2, 3, 2);
            dgvDirectorio.MultiSelect = false;
            dgvDirectorio.Name = "dgvDirectorio";
            dgvDirectorio.ReadOnly = true;
            dgvDirectorio.RowHeadersVisible = false;
            dgvDirectorio.RowHeadersWidth = 51;
            dgvDirectorio.RowTemplate.Height = 28;
            dgvDirectorio.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDirectorio.Size = new Size(1000, 220);
            dgvDirectorio.TabIndex = 28;
            dgvDirectorio.SelectionChanged += dgvDirectorio_SelectionChanged_1;
            // 
            // colIsbn
            // 
            colIsbn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colIsbn.FillWeight = 93.8502655F;
            colIsbn.HeaderText = "Nombre completo / ID";
            colIsbn.MinimumWidth = 6;
            colIsbn.Name = "colIsbn";
            colIsbn.ReadOnly = true;
            colIsbn.Width = 300;
            // 
            // colTitulo
            // 
            colTitulo.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colTitulo.FillWeight = 7.159712F;
            colTitulo.HeaderText = "Correo / Usuario";
            colTitulo.MinimumWidth = 6;
            colTitulo.Name = "colTitulo";
            colTitulo.ReadOnly = true;
            colTitulo.Width = 300;
            // 
            // colAutor
            // 
            colAutor.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colAutor.FillWeight = 5.96642637F;
            colAutor.HeaderText = "Tipo";
            colAutor.MinimumWidth = 6;
            colAutor.Name = "colAutor";
            colAutor.ReadOnly = true;
            colAutor.Width = 150;
            // 
            // colCategoria
            // 
            colCategoria.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colCategoria.FillWeight = 3.579856F;
            colCategoria.HeaderText = "Rol";
            colCategoria.MinimumWidth = 6;
            colCategoria.Name = "colCategoria";
            colCategoria.ReadOnly = true;
            colCategoria.Width = 150;
            // 
            // colEditorial
            // 
            colEditorial.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colEditorial.FillWeight = 3.579856F;
            colEditorial.HeaderText = "Credencial";
            colEditorial.MinimumWidth = 6;
            colEditorial.Name = "colEditorial";
            colEditorial.ReadOnly = true;
            colEditorial.Width = 150;
            // 
            // colEjemplares
            // 
            colEjemplares.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colEjemplares.FillWeight = 2.86388445F;
            colEjemplares.HeaderText = "Estado";
            colEjemplares.MinimumWidth = 6;
            colEjemplares.Name = "colEjemplares";
            colEjemplares.ReadOnly = true;
            colEjemplares.Width = 125;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Arial Rounded MT Bold", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label18.ForeColor = Color.FromArgb(54, 73, 99);
            label18.Location = new Point(20, 16);
            label18.Name = "label18";
            label18.Size = new Size(101, 22);
            label18.TabIndex = 27;
            label18.Text = "Directorio";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label17.Location = new Point(818, 127);
            label17.Name = "label17";
            label17.Size = new Size(94, 15);
            label17.TabIndex = 32;
            label17.Text = "Estado del lector";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label16.Location = new Point(598, 127);
            label16.Name = "label16";
            label16.Size = new Size(24, 15);
            label16.TabIndex = 31;
            label16.Text = "Rol";
            // 
            // cmbFiltroEstado
            // 
            cmbFiltroEstado.FlatStyle = FlatStyle.Popup;
            cmbFiltroEstado.FormattingEnabled = true;
            cmbFiltroEstado.Location = new Point(818, 144);
            cmbFiltroEstado.Margin = new Padding(3, 2, 3, 2);
            cmbFiltroEstado.Name = "cmbFiltroEstado";
            cmbFiltroEstado.Size = new Size(207, 23);
            cmbFiltroEstado.TabIndex = 30;
            cmbFiltroEstado.Text = "  Todos";
            cmbFiltroEstado.SelectedIndexChanged += cmbFiltroEstado_SelectedIndexChanged;
            // 
            // cmbFiltroRol
            // 
            cmbFiltroRol.FlatStyle = FlatStyle.Popup;
            cmbFiltroRol.FormattingEnabled = true;
            cmbFiltroRol.Location = new Point(598, 144);
            cmbFiltroRol.Margin = new Padding(3, 2, 3, 2);
            cmbFiltroRol.Name = "cmbFiltroRol";
            cmbFiltroRol.Size = new Size(207, 23);
            cmbFiltroRol.TabIndex = 29;
            cmbFiltroRol.Text = "  Todos los roles";
            cmbFiltroRol.SelectedIndexChanged += cmbFiltroRol_SelectedIndexChanged;
            // 
            // panel9
            // 
            panel9.BackColor = Color.White;
            panel9.Controls.Add(txtBuscarDirectorio);
            panel9.Controls.Add(pictureBox1);
            panel9.Location = new Point(28, 144);
            panel9.Margin = new Padding(3, 2, 3, 2);
            panel9.Name = "panel9";
            panel9.Size = new Size(557, 25);
            panel9.TabIndex = 28;
            // 
            // txtBuscarDirectorio
            // 
            txtBuscarDirectorio.BorderStyle = BorderStyle.None;
            txtBuscarDirectorio.Location = new Point(57, 6);
            txtBuscarDirectorio.Margin = new Padding(3, 2, 3, 2);
            txtBuscarDirectorio.Name = "txtBuscarDirectorio";
            txtBuscarDirectorio.Size = new Size(498, 16);
            txtBuscarDirectorio.TabIndex = 1;
            txtBuscarDirectorio.TextChanged += TxtBuscarDirectorio_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.lupa;
            pictureBox1.Location = new Point(9, 2);
            pictureBox1.Margin = new Padding(3, 2, 3, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(43, 20);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label15.Location = new Point(28, 127);
            label15.Name = "label15";
            label15.Size = new Size(124, 15);
            label15.TabIndex = 27;
            label15.Text = "Buscar en el directorio";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(panel8);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label7);
            panel2.Location = new Point(797, 14);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(228, 96);
            panel2.TabIndex = 15;
            // 
            // panel8
            // 
            panel8.BackColor = Color.FromArgb(60, 79, 102);
            panel8.Location = new Point(27, 14);
            panel8.Margin = new Padding(3, 2, 3, 2);
            panel8.Name = "panel8";
            panel8.Size = new Size(26, 3);
            panel8.TabIndex = 26;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(60, 79, 102);
            label11.Location = new Point(27, 34);
            label11.Name = "label11";
            label11.Size = new Size(106, 51);
            label11.TabIndex = 4;
            label11.Text = "0000";
            label11.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label7.Location = new Point(27, 19);
            label7.Name = "label7";
            label7.Size = new Size(112, 15);
            label7.TabIndex = 3;
            label7.Text = "Credenciales activas";
            label7.Click += label7_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(label14);
            panel4.Controls.Add(panel10);
            panel4.Controls.Add(label8);
            panel4.Controls.Add(label1);
            panel4.Location = new Point(24, 14);
            panel4.Margin = new Padding(3, 2, 3, 2);
            panel4.Name = "panel4";
            panel4.Size = new Size(228, 96);
            panel4.TabIndex = 12;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label14.Location = new Point(20, 22);
            label14.Name = "label14";
            label14.Size = new Size(96, 15);
            label14.TabIndex = 26;
            label14.Text = "Total de usuarios";
            // 
            // panel10
            // 
            panel10.BackColor = Color.FromArgb(54, 73, 99);
            panel10.Location = new Point(20, 14);
            panel10.Margin = new Padding(3, 2, 3, 2);
            panel10.Name = "panel10";
            panel10.Size = new Size(26, 3);
            panel10.TabIndex = 24;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            label8.ForeColor = Color.FromArgb(54, 73, 99);
            label8.Location = new Point(14, 34);
            label8.Name = "label8";
            label8.Size = new Size(106, 51);
            label8.TabIndex = 1;
            label8.Text = "0000";
            label8.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Location = new Point(14, 10);
            label1.Name = "label1";
            label1.Size = new Size(74, 8);
            label1.TabIndex = 25;
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(label13);
            panel5.Controls.Add(panel6);
            panel5.Controls.Add(label9);
            panel5.Controls.Add(label5);
            panel5.Location = new Point(273, 14);
            panel5.Margin = new Padding(3, 2, 3, 2);
            panel5.Name = "panel5";
            panel5.Size = new Size(228, 96);
            panel5.TabIndex = 13;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label13.Location = new Point(23, 22);
            label13.Name = "label13";
            label13.Size = new Size(91, 15);
            label13.TabIndex = 27;
            label13.Text = "Lectores activos";
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(61, 92, 128);
            panel6.Location = new Point(23, 14);
            panel6.Margin = new Padding(3, 2, 3, 2);
            panel6.Name = "panel6";
            panel6.Size = new Size(26, 3);
            panel6.TabIndex = 25;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(61, 92, 128);
            label9.Location = new Point(23, 34);
            label9.Name = "label9";
            label9.Size = new Size(106, 51);
            label9.TabIndex = 2;
            label9.Text = "0000";
            label9.TextAlign = ContentAlignment.MiddleLeft;
            label9.Click += label9_Click;
            // 
            // label5
            // 
            label5.Location = new Point(15, 10);
            label5.Name = "label5";
            label5.Size = new Size(73, 8);
            label5.TabIndex = 26;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label12);
            panel1.Controls.Add(panel7);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label6);
            panel1.Location = new Point(532, 14);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(228, 96);
            panel1.TabIndex = 14;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label12.Location = new Point(27, 19);
            label12.Name = "label12";
            label12.Size = new Size(120, 15);
            label12.TabIndex = 28;
            label12.Text = "Lectores suspendidos";
            // 
            // panel7
            // 
            panel7.BackColor = Color.FromArgb(147, 71, 73);
            panel7.Location = new Point(27, 14);
            panel7.Margin = new Padding(3, 2, 3, 2);
            panel7.Name = "panel7";
            panel7.Size = new Size(26, 3);
            panel7.TabIndex = 26;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 28F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(147, 71, 73);
            label10.Location = new Point(27, 34);
            label10.Name = "label10";
            label10.Size = new Size(106, 51);
            label10.TabIndex = 3;
            label10.Text = "0000";
            label10.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.Location = new Point(18, 10);
            label6.Name = "label6";
            label6.Size = new Size(70, 8);
            label6.TabIndex = 27;
            // 
            // FrmUsuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1179, 758);
            Controls.Add(pnlContenedor);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmUsuarios";
            Text = "FrmUsuarios";
            Load += FrmRegistro_Load;
            pnlContenedor.ResumeLayout(false);
            pnlVistaRoles.ResumeLayout(false);
            panel12.ResumeLayout(false);
            panel12.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPermisosRol).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            pnlVistaUsuarios.ResumeLayout(false);
            pnlVistaUsuarios.PerformLayout();
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDirectorio).EndInit();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlContenedor;
        private Button btnUsuariosLectores;
        private Panel panel3;
        private Label label4;
        private Label label3;
        private Label label2;
        private Panel panel4;
        private Button btnRolesAccesos;
        private Panel panel2;
        private Label label7;
        private Panel panel1;
        private Label label6;
        private Panel panel5;
        private Label label5;
        private Label label1;
        private Label label8;
        private Label label10;
        private Label label9;
        private Label label11;
        private Panel panel10;
        private Panel panel8;
        private Panel panel7;
        private Panel panel6;
        private Label label12;
        private Label label13;
        private Label label14;
        private Panel pnlVistaUsuarios;
        private ComboBox cmbFiltroRol;
        private Panel panel9;
        private TextBox txtBuscarDirectorio;
        private PictureBox pictureBox1;
        private Label label15;
        private Label label17;
        private Label label16;
        private ComboBox cmbFiltroEstado;
        private Panel panel11;
        private Label label18;
        private DataGridView dgvDirectorio;
        private DataGridViewTextBoxColumn colIsbn;
        private DataGridViewTextBoxColumn colTitulo;
        private DataGridViewTextBoxColumn colAutor;
        private DataGridViewTextBoxColumn colCategoria;
        private DataGridViewTextBoxColumn colEditorial;
        private DataGridViewTextBoxColumn colEjemplares;
        private Panel pnlVistaRoles;
        private PictureBox pictureBox2;
        private Button btnRegistrar;
        private PictureBox pictureBox3;
        private Button btnModificar;
        private Panel panel12;
        private DataGridView dgvPermisosRol;
        private Label label19;
        private PictureBox pictureBox4;
        private Button btnEliminar;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    }
}