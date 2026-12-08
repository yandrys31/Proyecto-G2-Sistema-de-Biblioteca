namespace Proyecto_G2___Yandry_Cepeda.Vista.Sanciones_y_notificaciones
{
    partial class FrmSancionesNotificaciones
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
            lblTotalRegistros = new Label();
            panel1 = new Panel();
            panel4 = new Panel();
            label4 = new Label();
            label3 = new Label();
            panel2 = new Panel();
            dgvSanciones = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            label1 = new Label();
            panel3 = new Panel();
            label2 = new Label();
            lstHistorialAlertas = new ListBox();
            panel5 = new Panel();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            dtpFechaRegistro = new DateTimePicker();
            dtpFechaVencimiento = new DateTimePicker();
            txtMontoMulta = new TextBox();
            txtDiasRetraso = new TextBox();
            lblDiasRetraso = new Label();
            lblMontoMulta = new Label();
            lblFechaVencimiento = new Label();
            lblFechaRegistro = new Label();
            txtLibro = new TextBox();
            lblLibro = new Label();
            lblTipoGestion = new Label();
            txtUsuario = new TextBox();
            cboTipoGestion = new ComboBox();
            lblUsuario = new Label();
            txtIdSancion = new TextBox();
            lblIdSancion = new Label();
            btnCalcular = new Button();
            btnCrear = new Button();
            btnActualizar = new Button();
            btnCerrar = new Button();
            btnLimpiar = new Button();
            btnEliminar = new Button();
            picReferencia = new PictureBox();
            grpMotivoMulta = new GroupBox();
            chkEnviarAlerta = new CheckBox();
            chkMultaPagada = new CheckBox();
            rdoMorosidad = new RadioButton();
            rdoDeterioro = new RadioButton();
            colIsbn = new DataGridViewTextBoxColumn();
            colTitulo = new DataGridViewTextBoxColumn();
            colAutor = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colEditorial = new DataGridViewTextBoxColumn();
            colEjemplares = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanciones).BeginInit();
            panel3.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picReferencia).BeginInit();
            grpMotivoMulta.SuspendLayout();
            SuspendLayout();
            // 
            // lblTotalRegistros
            // 
            lblTotalRegistros.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalRegistros.AutoSize = true;
            lblTotalRegistros.Location = new Point(13, 729);
            lblTotalRegistros.Name = "lblTotalRegistros";
            lblTotalRegistros.Size = new Size(110, 19);
            lblTotalRegistros.TabIndex = 3;
            lblTotalRegistros.Text = "Total registros: 0";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(246, 241, 231);
            panel1.Controls.Add(lblTotalRegistros);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel5);
            panel1.Location = new Point(2, -4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1187, 761);
            panel1.TabIndex = 4;
            panel1.Paint += panel1_Paint;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(31, 58, 95);
            panel4.Controls.Add(label4);
            panel4.Controls.Add(label3);
            panel4.Location = new Point(-67, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(1268, 90);
            panel4.TabIndex = 70;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Variable Display", 20F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(99, 32);
            label4.Name = "label4";
            label4.Size = new Size(494, 36);
            label4.TabIndex = 2;
            label4.Text = "Gestion de Sanciones y Notificaciones";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Palatino Linotype", 7F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(109, 17);
            label3.Name = "label3";
            label3.Size = new Size(146, 15);
            label3.TabIndex = 1;
            label3.Text = "BIBLIOTECA / PRESTAMOS";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(dgvSanciones);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(13, 434);
            panel2.Name = "panel2";
            panel2.Size = new Size(758, 285);
            panel2.TabIndex = 12;
            // 
            // dgvSanciones
            // 
            dgvSanciones.AllowUserToAddRows = false;
            dgvSanciones.AllowUserToDeleteRows = false;
            dgvSanciones.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dgvSanciones.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvSanciones.BackgroundColor = SystemColors.Window;
            dgvSanciones.BorderStyle = BorderStyle.None;
            dgvSanciones.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSanciones.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.LightSteelBlue;
            dataGridViewCellStyle2.Font = new Font("Mongolian Baiti", 10.8F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvSanciones.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvSanciones.ColumnHeadersHeight = 32;
            dgvSanciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvSanciones.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, Column1, Column2, Column3, Column4 });
            dgvSanciones.EnableHeadersVisualStyles = false;
            dgvSanciones.GridColor = SystemColors.ButtonHighlight;
            dgvSanciones.Location = new Point(3, 43);
            dgvSanciones.MultiSelect = false;
            dgvSanciones.Name = "dgvSanciones";
            dgvSanciones.ReadOnly = true;
            dgvSanciones.RowHeadersVisible = false;
            dgvSanciones.RowHeadersWidth = 51;
            dgvSanciones.RowTemplate.Height = 28;
            dgvSanciones.ScrollBars = ScrollBars.Horizontal;
            dgvSanciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanciones.Size = new Size(748, 235);
            dgvSanciones.TabIndex = 17;
            dgvSanciones.CellClick += dgvSanciones_CellClick_1;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.FillWeight = 20F;
            dataGridViewTextBoxColumn1.HeaderText = "ID";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            dataGridViewTextBoxColumn1.Width = 125;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.FillWeight = 30F;
            dataGridViewTextBoxColumn2.HeaderText = "Usuario";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.FillWeight = 25F;
            dataGridViewTextBoxColumn3.HeaderText = "Libro";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            dataGridViewTextBoxColumn3.Width = 125;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.FillWeight = 15F;
            dataGridViewTextBoxColumn4.HeaderText = "Tipo";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            dataGridViewTextBoxColumn4.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.FillWeight = 15F;
            dataGridViewTextBoxColumn5.HeaderText = "Motivo";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            dataGridViewTextBoxColumn5.Width = 125;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.FillWeight = 12F;
            dataGridViewTextBoxColumn6.HeaderText = "Dias";
            dataGridViewTextBoxColumn6.MinimumWidth = 6;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            dataGridViewTextBoxColumn6.Width = 125;
            // 
            // Column1
            // 
            Column1.HeaderText = "Multa";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 125;
            // 
            // Column2
            // 
            Column2.HeaderText = "Vencimiento";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 125;
            // 
            // Column3
            // 
            Column3.HeaderText = "Alerta";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 125;
            // 
            // Column4
            // 
            Column4.HeaderText = "Pagada";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            Column4.Width = 125;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(31, 58, 95);
            label1.Location = new Point(20, 19);
            label1.Name = "label1";
            label1.Size = new Size(322, 21);
            label1.TabIndex = 16;
            label1.Text = "Sanciones, notificaciones y recordatorios";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(label2);
            panel3.Controls.Add(lstHistorialAlertas);
            panel3.Location = new Point(812, 434);
            panel3.Name = "panel3";
            panel3.Size = new Size(344, 285);
            panel3.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(31, 58, 95);
            label2.Location = new Point(13, 10);
            label2.Name = "label2";
            label2.Size = new Size(255, 21);
            label2.TabIndex = 16;
            label2.Text = "Alertas y recordatorios enviados";
            // 
            // lstHistorialAlertas
            // 
            lstHistorialAlertas.FormattingEnabled = true;
            lstHistorialAlertas.Location = new Point(13, 53);
            lstHistorialAlertas.Name = "lstHistorialAlertas";
            lstHistorialAlertas.Size = new Size(314, 208);
            lstHistorialAlertas.TabIndex = 0;
            lstHistorialAlertas.SelectedIndexChanged += lstHistorialAlertas_SelectedIndexChanged_1;
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(txtBuscar);
            panel5.Controls.Add(btnBuscar);
            panel5.Controls.Add(dtpFechaRegistro);
            panel5.Controls.Add(dtpFechaVencimiento);
            panel5.Controls.Add(txtMontoMulta);
            panel5.Controls.Add(txtDiasRetraso);
            panel5.Controls.Add(lblDiasRetraso);
            panel5.Controls.Add(lblMontoMulta);
            panel5.Controls.Add(lblFechaVencimiento);
            panel5.Controls.Add(lblFechaRegistro);
            panel5.Controls.Add(txtLibro);
            panel5.Controls.Add(lblLibro);
            panel5.Controls.Add(lblTipoGestion);
            panel5.Controls.Add(txtUsuario);
            panel5.Controls.Add(cboTipoGestion);
            panel5.Controls.Add(lblUsuario);
            panel5.Controls.Add(txtIdSancion);
            panel5.Controls.Add(lblIdSancion);
            panel5.Controls.Add(btnCalcular);
            panel5.Controls.Add(btnCrear);
            panel5.Controls.Add(btnActualizar);
            panel5.Controls.Add(btnCerrar);
            panel5.Controls.Add(btnLimpiar);
            panel5.Controls.Add(btnEliminar);
            panel5.Controls.Add(picReferencia);
            panel5.Controls.Add(grpMotivoMulta);
            panel5.Location = new Point(13, 111);
            panel5.Name = "panel5";
            panel5.Size = new Size(1143, 306);
            panel5.TabIndex = 97;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(526, 140);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(155, 25);
            txtBuscar.TabIndex = 98;
            txtBuscar.KeyPress += txtBuscar_KeyPress_1;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.White;
            btnBuscar.FlatStyle = FlatStyle.Popup;
            btnBuscar.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            btnBuscar.ForeColor = Color.Black;
            btnBuscar.Location = new Point(526, 182);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(110, 38);
            btnBuscar.TabIndex = 97;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click_1;
            // 
            // dtpFechaRegistro
            // 
            dtpFechaRegistro.Format = DateTimePickerFormat.Short;
            dtpFechaRegistro.Location = new Point(526, 97);
            dtpFechaRegistro.Name = "dtpFechaRegistro";
            dtpFechaRegistro.Size = new Size(155, 25);
            dtpFechaRegistro.TabIndex = 86;
            dtpFechaRegistro.ValueChanged += dtpFechaRegistro_ValueChanged;
            // 
            // dtpFechaVencimiento
            // 
            dtpFechaVencimiento.Format = DateTimePickerFormat.Short;
            dtpFechaVencimiento.Location = new Point(526, 36);
            dtpFechaVencimiento.Name = "dtpFechaVencimiento";
            dtpFechaVencimiento.Size = new Size(155, 25);
            dtpFechaVencimiento.TabIndex = 84;
            dtpFechaVencimiento.ValueChanged += dtpFechaVencimiento_ValueChanged;
            // 
            // txtMontoMulta
            // 
            txtMontoMulta.Location = new Point(280, 159);
            txtMontoMulta.Name = "txtMontoMulta";
            txtMontoMulta.ReadOnly = true;
            txtMontoMulta.Size = new Size(226, 25);
            txtMontoMulta.TabIndex = 82;
            txtMontoMulta.Text = "0.00";
            txtMontoMulta.Leave += txtMontoMulta_Leave;
            // 
            // txtDiasRetraso
            // 
            txtDiasRetraso.Location = new Point(276, 95);
            txtDiasRetraso.Name = "txtDiasRetraso";
            txtDiasRetraso.Size = new Size(230, 25);
            txtDiasRetraso.TabIndex = 80;
            txtDiasRetraso.Text = "0";
            txtDiasRetraso.TextChanged += txtDiasRetraso_TextChanged;
            // 
            // lblDiasRetraso
            // 
            lblDiasRetraso.AutoSize = true;
            lblDiasRetraso.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblDiasRetraso.Location = new Point(276, 76);
            lblDiasRetraso.Name = "lblDiasRetraso";
            lblDiasRetraso.Size = new Size(84, 14);
            lblDiasRetraso.TabIndex = 79;
            lblDiasRetraso.Text = "Días de retraso";
            // 
            // lblMontoMulta
            // 
            lblMontoMulta.AutoSize = true;
            lblMontoMulta.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblMontoMulta.Location = new Point(276, 140);
            lblMontoMulta.Name = "lblMontoMulta";
            lblMontoMulta.Size = new Size(76, 14);
            lblMontoMulta.TabIndex = 81;
            lblMontoMulta.Text = "Monto multa";
            // 
            // lblFechaVencimiento
            // 
            lblFechaVencimiento.AutoSize = true;
            lblFechaVencimiento.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblFechaVencimiento.Location = new Point(526, 17);
            lblFechaVencimiento.Name = "lblFechaVencimiento";
            lblFechaVencimiento.Size = new Size(72, 14);
            lblFechaVencimiento.TabIndex = 83;
            lblFechaVencimiento.Text = "Vencimiento";
            // 
            // lblFechaRegistro
            // 
            lblFechaRegistro.AutoSize = true;
            lblFechaRegistro.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblFechaRegistro.Location = new Point(526, 78);
            lblFechaRegistro.Name = "lblFechaRegistro";
            lblFechaRegistro.Size = new Size(80, 14);
            lblFechaRegistro.TabIndex = 85;
            lblFechaRegistro.Text = "Fecha registro";
            // 
            // txtLibro
            // 
            txtLibro.Location = new Point(23, 159);
            txtLibro.Name = "txtLibro";
            txtLibro.Size = new Size(230, 25);
            txtLibro.TabIndex = 76;
            txtLibro.KeyPress += txtLibro_KeyPress;
            txtLibro.Leave += txtLibro_Leave;
            // 
            // lblLibro
            // 
            lblLibro.AutoSize = true;
            lblLibro.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblLibro.Location = new Point(23, 140);
            lblLibro.Name = "lblLibro";
            lblLibro.Size = new Size(34, 14);
            lblLibro.TabIndex = 75;
            lblLibro.Text = "Libro";
            // 
            // lblTipoGestion
            // 
            lblTipoGestion.AutoSize = true;
            lblTipoGestion.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblTipoGestion.Location = new Point(276, 17);
            lblTipoGestion.Name = "lblTipoGestion";
            lblTipoGestion.Size = new Size(88, 14);
            lblTipoGestion.TabIndex = 77;
            lblTipoGestion.Text = "Tipo de gestión";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(23, 93);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(230, 25);
            txtUsuario.TabIndex = 74;
            txtUsuario.TextChanged += txtUsuario_TextChanged;
            txtUsuario.Leave += txtUsuario_Leave;
            // 
            // cboTipoGestion
            // 
            cboTipoGestion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoGestion.FormattingEnabled = true;
            cboTipoGestion.Location = new Point(276, 35);
            cboTipoGestion.Name = "cboTipoGestion";
            cboTipoGestion.Size = new Size(230, 25);
            cboTipoGestion.TabIndex = 78;
            cboTipoGestion.SelectedIndexChanged += cboTipoGestion_SelectedIndexChanged;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblUsuario.Location = new Point(23, 75);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(47, 14);
            lblUsuario.TabIndex = 73;
            lblUsuario.Text = "Usuario";
            // 
            // txtIdSancion
            // 
            txtIdSancion.Location = new Point(20, 36);
            txtIdSancion.Name = "txtIdSancion";
            txtIdSancion.ReadOnly = true;
            txtIdSancion.Size = new Size(230, 25);
            txtIdSancion.TabIndex = 72;
            // 
            // lblIdSancion
            // 
            lblIdSancion.AutoSize = true;
            lblIdSancion.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            lblIdSancion.Location = new Point(23, 17);
            lblIdSancion.Name = "lblIdSancion";
            lblIdSancion.Size = new Size(18, 14);
            lblIdSancion.TabIndex = 71;
            lblIdSancion.Text = "ID";
            // 
            // btnCalcular
            // 
            btnCalcular.FlatStyle = FlatStyle.Popup;
            btnCalcular.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            btnCalcular.Location = new Point(259, 256);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(115, 38);
            btnCalcular.TabIndex = 91;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnCrear
            // 
            btnCrear.BackColor = Color.FromArgb(31, 58, 95);
            btnCrear.FlatStyle = FlatStyle.Popup;
            btnCrear.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            btnCrear.ForeColor = Color.White;
            btnCrear.Location = new Point(19, 256);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(110, 38);
            btnCrear.TabIndex = 92;
            btnCrear.Text = "Crear";
            btnCrear.UseVisualStyleBackColor = false;
            btnCrear.Click += btnCrear_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.FlatStyle = FlatStyle.Popup;
            btnActualizar.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            btnActualizar.Location = new Point(138, 256);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(115, 38);
            btnActualizar.TabIndex = 93;
            btnActualizar.Text = "Modificar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCerrar
            // 
            btnCerrar.FlatStyle = FlatStyle.Popup;
            btnCerrar.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            btnCerrar.Location = new Point(1021, 256);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(105, 38);
            btnCerrar.TabIndex = 96;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.DimGray;
            btnLimpiar.FlatStyle = FlatStyle.Popup;
            btnLimpiar.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(898, 256);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 38);
            btnLimpiar.TabIndex = 95;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Brown;
            btnEliminar.FlatStyle = FlatStyle.Popup;
            btnEliminar.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(775, 256);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(110, 38);
            btnEliminar.TabIndex = 94;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // picReferencia
            // 
            picReferencia.BorderStyle = BorderStyle.FixedSingle;
            picReferencia.Location = new Point(990, 10);
            picReferencia.Name = "picReferencia";
            picReferencia.Size = new Size(135, 150);
            picReferencia.SizeMode = PictureBoxSizeMode.Zoom;
            picReferencia.TabIndex = 90;
            picReferencia.TabStop = false;
            // 
            // grpMotivoMulta
            // 
            grpMotivoMulta.BackColor = Color.FromArgb(246, 241, 231);
            grpMotivoMulta.Controls.Add(chkEnviarAlerta);
            grpMotivoMulta.Controls.Add(chkMultaPagada);
            grpMotivoMulta.Controls.Add(rdoMorosidad);
            grpMotivoMulta.Controls.Add(rdoDeterioro);
            grpMotivoMulta.Font = new Font("Microsoft Tai Le", 7.8F, FontStyle.Bold);
            grpMotivoMulta.Location = new Point(716, 10);
            grpMotivoMulta.Name = "grpMotivoMulta";
            grpMotivoMulta.Size = new Size(253, 151);
            grpMotivoMulta.TabIndex = 87;
            grpMotivoMulta.TabStop = false;
            grpMotivoMulta.Text = "Motivo de multa";
            // 
            // chkEnviarAlerta
            // 
            chkEnviarAlerta.AutoSize = true;
            chkEnviarAlerta.Checked = true;
            chkEnviarAlerta.CheckState = CheckState.Checked;
            chkEnviarAlerta.Location = new Point(14, 65);
            chkEnviarAlerta.Name = "chkEnviarAlerta";
            chkEnviarAlerta.Size = new Size(156, 18);
            chkEnviarAlerta.TabIndex = 88;
            chkEnviarAlerta.Text = "Enviar alerta/notificación";
            chkEnviarAlerta.UseVisualStyleBackColor = true;
            chkEnviarAlerta.CheckedChanged += chkEnviarAlerta_CheckedChanged_1;
            // 
            // chkMultaPagada
            // 
            chkMultaPagada.AutoSize = true;
            chkMultaPagada.Location = new Point(14, 99);
            chkMultaPagada.Name = "chkMultaPagada";
            chkMultaPagada.Size = new Size(99, 18);
            chkMultaPagada.TabIndex = 89;
            chkMultaPagada.Text = "Multa pagada";
            chkMultaPagada.UseVisualStyleBackColor = true;
            chkMultaPagada.CheckedChanged += chkMultaPagada_CheckedChanged_1;
            // 
            // rdoMorosidad
            // 
            rdoMorosidad.AutoSize = true;
            rdoMorosidad.Checked = true;
            rdoMorosidad.Location = new Point(15, 32);
            rdoMorosidad.Name = "rdoMorosidad";
            rdoMorosidad.Size = new Size(82, 18);
            rdoMorosidad.TabIndex = 0;
            rdoMorosidad.TabStop = true;
            rdoMorosidad.Text = "Morosidad";
            rdoMorosidad.UseVisualStyleBackColor = true;
            rdoMorosidad.CheckedChanged += rdoMorosidad_CheckedChanged_1;
            // 
            // rdoDeterioro
            // 
            rdoDeterioro.AutoSize = true;
            rdoDeterioro.Location = new Point(132, 32);
            rdoDeterioro.Name = "rdoDeterioro";
            rdoDeterioro.Size = new Size(74, 18);
            rdoDeterioro.TabIndex = 1;
            rdoDeterioro.Text = "Deterioro";
            rdoDeterioro.UseVisualStyleBackColor = true;
            rdoDeterioro.CheckedChanged += rdoDeterioro_CheckedChanged_1;
            // 
            // colIsbn
            // 
            colIsbn.FillWeight = 20F;
            colIsbn.HeaderText = "ID";
            colIsbn.MinimumWidth = 6;
            colIsbn.Name = "colIsbn";
            colIsbn.ReadOnly = true;
            colIsbn.Width = 125;
            // 
            // colTitulo
            // 
            colTitulo.FillWeight = 30F;
            colTitulo.HeaderText = "Usuario";
            colTitulo.MinimumWidth = 6;
            colTitulo.Name = "colTitulo";
            colTitulo.ReadOnly = true;
            colTitulo.Width = 125;
            // 
            // colAutor
            // 
            colAutor.FillWeight = 25F;
            colAutor.HeaderText = "Libro";
            colAutor.MinimumWidth = 6;
            colAutor.Name = "colAutor";
            colAutor.ReadOnly = true;
            colAutor.Width = 125;
            // 
            // colCategoria
            // 
            colCategoria.FillWeight = 15F;
            colCategoria.HeaderText = "Tipo de Gestion";
            colCategoria.MinimumWidth = 6;
            colCategoria.Name = "colCategoria";
            colCategoria.ReadOnly = true;
            colCategoria.Width = 125;
            // 
            // colEditorial
            // 
            colEditorial.FillWeight = 15F;
            colEditorial.HeaderText = "Dias de retraso";
            colEditorial.MinimumWidth = 6;
            colEditorial.Name = "colEditorial";
            colEditorial.ReadOnly = true;
            colEditorial.Width = 125;
            // 
            // colEjemplares
            // 
            colEjemplares.FillWeight = 12F;
            colEjemplares.HeaderText = "Monto Multa";
            colEjemplares.MinimumWidth = 6;
            colEjemplares.Name = "colEjemplares";
            colEjemplares.ReadOnly = true;
            colEjemplares.Width = 125;
            // 
            // FrmSancionesNotificaciones
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1179, 758);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmSancionesNotificaciones";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestión de Sanciones y Notificaciones";
            FormClosing += Sanciones_y_notificaciones_FormClosing_1;
            Load += Sanciones_y_notificaciones_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanciones).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picReferencia).EndInit();
            grpMotivoMulta.ResumeLayout(false);
            grpMotivoMulta.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvSanciones;
        private Panel panel2;
        private Label label1;
        private DataGridViewTextBoxColumn colIsbn;
        private DataGridViewTextBoxColumn colTitulo;
        private DataGridViewTextBoxColumn colAutor;
        private DataGridViewTextBoxColumn colCategoria;
        private DataGridViewTextBoxColumn colEditorial;
        private DataGridViewTextBoxColumn colEjemplares;
        
        private Label lblTotalRegistros;
        private Panel panel1;
        private ListBox lstHistorialAlertas;
        private Panel panel3;
        private Label label2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private Label lblIdSancion;
        private TextBox txtIdSancion;
        private Label lblUsuario;
        private TextBox txtUsuario;
        private Label lblLibro;
        private TextBox txtLibro;
        private Label lblTipoGestion;
        private ComboBox cboTipoGestion;
        private Label lblDiasRetraso;
        private TextBox txtDiasRetraso;
        private Label lblMontoMulta;
        private TextBox txtMontoMulta;
        private Label lblFechaVencimiento;
        private DateTimePicker dtpFechaVencimiento;
        private Label lblFechaRegistro;
        private DateTimePicker dtpFechaRegistro;
        private GroupBox grpMotivoMulta;
        private RadioButton rdoMorosidad;
        private RadioButton rdoDeterioro;
        private CheckBox chkEnviarAlerta;
        private CheckBox chkMultaPagada;
        private PictureBox picReferencia;
        private Button btnCalcular;
        private Button btnCrear;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnLimpiar;
        private Button btnCerrar;
        private Panel panel4;
        private Label label4;
        private Label label3;
        private Panel panel5;
        private TextBox txtBuscar;
        private Button btnBuscar;
    }
}