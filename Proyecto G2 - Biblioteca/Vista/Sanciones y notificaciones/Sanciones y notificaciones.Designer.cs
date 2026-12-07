namespace Proyecto_G2___Yandry_Cepeda.Vista.Sanciones_y_notificaciones
{
    partial class Sanciones_y_notificaciones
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
            grpDatosSancion = new GroupBox();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            lblIdSancion = new Label();
            txtIdSancion = new TextBox();
            lblUsuario = new Label();
            txtUsuario = new TextBox();
            lblLibro = new Label();
            txtLibro = new TextBox();
            lblTipoGestion = new Label();
            cboTipoGestion = new ComboBox();
            lblDiasRetraso = new Label();
            txtDiasRetraso = new TextBox();
            lblMontoMulta = new Label();
            txtMontoMulta = new TextBox();
            lblFechaVencimiento = new Label();
            dtpFechaVencimiento = new DateTimePicker();
            lblFechaRegistro = new Label();
            dtpFechaRegistro = new DateTimePicker();
            grpMotivoMulta = new GroupBox();
            rdoMorosidad = new RadioButton();
            rdoDeterioro = new RadioButton();
            chkEnviarAlerta = new CheckBox();
            chkMultaPagada = new CheckBox();
            picReferencia = new PictureBox();
            btnCalcular = new Button();
            btnCrear = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            btnCerrar = new Button();
            grpRegistros = new GroupBox();
            dgvSanciones = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colUsuario = new DataGridViewTextBoxColumn();
            colLibro = new DataGridViewTextBoxColumn();
            colTipoGestion = new DataGridViewTextBoxColumn();
            colMotivo = new DataGridViewTextBoxColumn();
            colDiasRetraso = new DataGridViewTextBoxColumn();
            colMontoMulta = new DataGridViewTextBoxColumn();
            colFechaVencimiento = new DataGridViewTextBoxColumn();
            colAlertaEnviada = new DataGridViewCheckBoxColumn();
            colPagada = new DataGridViewCheckBoxColumn();
            grpAlertas = new GroupBox();
            lstHistorialAlertas = new ListBox();
            lblTotalRegistros = new Label();
            grpDatosSancion.SuspendLayout();
            grpMotivoMulta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picReferencia).BeginInit();
            grpRegistros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanciones).BeginInit();
            grpAlertas.SuspendLayout();
            SuspendLayout();
            // 
            // grpDatosSancion
            // 
            grpDatosSancion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpDatosSancion.Controls.Add(txtBuscar);
            grpDatosSancion.Controls.Add(btnBuscar);
            grpDatosSancion.Controls.Add(lblIdSancion);
            grpDatosSancion.Controls.Add(txtIdSancion);
            grpDatosSancion.Controls.Add(lblUsuario);
            grpDatosSancion.Controls.Add(txtUsuario);
            grpDatosSancion.Controls.Add(lblLibro);
            grpDatosSancion.Controls.Add(txtLibro);
            grpDatosSancion.Controls.Add(lblTipoGestion);
            grpDatosSancion.Controls.Add(cboTipoGestion);
            grpDatosSancion.Controls.Add(lblDiasRetraso);
            grpDatosSancion.Controls.Add(txtDiasRetraso);
            grpDatosSancion.Controls.Add(lblMontoMulta);
            grpDatosSancion.Controls.Add(txtMontoMulta);
            grpDatosSancion.Controls.Add(lblFechaVencimiento);
            grpDatosSancion.Controls.Add(dtpFechaVencimiento);
            grpDatosSancion.Controls.Add(lblFechaRegistro);
            grpDatosSancion.Controls.Add(dtpFechaRegistro);
            grpDatosSancion.Controls.Add(grpMotivoMulta);
            grpDatosSancion.Controls.Add(chkEnviarAlerta);
            grpDatosSancion.Controls.Add(chkMultaPagada);
            grpDatosSancion.Controls.Add(picReferencia);
            grpDatosSancion.Controls.Add(btnCalcular);
            grpDatosSancion.Controls.Add(btnCrear);
            grpDatosSancion.Controls.Add(btnActualizar);
            grpDatosSancion.Controls.Add(btnEliminar);
            grpDatosSancion.Controls.Add(btnLimpiar);
            grpDatosSancion.Controls.Add(btnCerrar);
            grpDatosSancion.Location = new Point(15, 15);
            grpDatosSancion.Name = "grpDatosSancion";
            grpDatosSancion.Size = new Size(1171, 275);
            grpDatosSancion.TabIndex = 0;
            grpDatosSancion.TabStop = false;
            grpDatosSancion.Text = "Gestión de Sanciones y Notificaciones";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(882, 220);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(213, 25);
            txtBuscar.TabIndex = 27;
            txtBuscar.KeyPress += txtBuscar_KeyPress;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(765, 212);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(105, 38);
            btnBuscar.TabIndex = 26;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // lblIdSancion
            // 
            lblIdSancion.AutoSize = true;
            lblIdSancion.Location = new Point(20, 36);
            lblIdSancion.Name = "lblIdSancion";
            lblIdSancion.Size = new Size(23, 19);
            lblIdSancion.TabIndex = 0;
            lblIdSancion.Text = "ID";
            // 
            // txtIdSancion
            // 
            txtIdSancion.Location = new Point(165, 33);
            txtIdSancion.Name = "txtIdSancion";
            txtIdSancion.ReadOnly = true;
            txtIdSancion.Size = new Size(90, 25);
            txtIdSancion.TabIndex = 1;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(20, 76);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(56, 19);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(165, 73);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(230, 25);
            txtUsuario.TabIndex = 3;
            txtUsuario.TextChanged += txtUsuario_TextChanged_1;
            txtUsuario.KeyPress += txtUsuario_KeyPress_1;
            txtUsuario.Leave += txtUsuario_Leave_1;
            // 
            // lblLibro
            // 
            lblLibro.AutoSize = true;
            lblLibro.Location = new Point(20, 116);
            lblLibro.Name = "lblLibro";
            lblLibro.Size = new Size(40, 19);
            lblLibro.TabIndex = 4;
            lblLibro.Text = "Libro";
            // 
            // txtLibro
            // 
            txtLibro.Location = new Point(165, 113);
            txtLibro.Name = "txtLibro";
            txtLibro.Size = new Size(230, 25);
            txtLibro.TabIndex = 5;
            txtLibro.KeyPress += txtLibro_KeyPress_1;
            txtLibro.Leave += txtLibro_Leave_1;
            // 
            // lblTipoGestion
            // 
            lblTipoGestion.AutoSize = true;
            lblTipoGestion.Location = new Point(20, 156);
            lblTipoGestion.Name = "lblTipoGestion";
            lblTipoGestion.Size = new Size(103, 19);
            lblTipoGestion.TabIndex = 6;
            lblTipoGestion.Text = "Tipo de gestión";
            // 
            // cboTipoGestion
            // 
            cboTipoGestion.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipoGestion.FormattingEnabled = true;
            cboTipoGestion.Location = new Point(165, 153);
            cboTipoGestion.Name = "cboTipoGestion";
            cboTipoGestion.Size = new Size(230, 25);
            cboTipoGestion.TabIndex = 7;
            cboTipoGestion.SelectedIndexChanged += cboTipoGestion_SelectedIndexChanged_1;
            // 
            // lblDiasRetraso
            // 
            lblDiasRetraso.AutoSize = true;
            lblDiasRetraso.Location = new Point(425, 36);
            lblDiasRetraso.Name = "lblDiasRetraso";
            lblDiasRetraso.Size = new Size(101, 19);
            lblDiasRetraso.TabIndex = 8;
            lblDiasRetraso.Text = "Días de retraso";
            // 
            // txtDiasRetraso
            // 
            txtDiasRetraso.Location = new Point(575, 33);
            txtDiasRetraso.Name = "txtDiasRetraso";
            txtDiasRetraso.Size = new Size(110, 25);
            txtDiasRetraso.TabIndex = 9;
            txtDiasRetraso.Text = "0";
            txtDiasRetraso.TextChanged += txtDiasRetraso_TextChanged_1;
            txtDiasRetraso.KeyPress += txtDiasRetraso_KeyPress_1;
            // 
            // lblMontoMulta
            // 
            lblMontoMulta.AutoSize = true;
            lblMontoMulta.Location = new Point(425, 76);
            lblMontoMulta.Name = "lblMontoMulta";
            lblMontoMulta.Size = new Size(90, 19);
            lblMontoMulta.TabIndex = 10;
            lblMontoMulta.Text = "Monto multa";
            // 
            // txtMontoMulta
            // 
            txtMontoMulta.Location = new Point(575, 73);
            txtMontoMulta.Name = "txtMontoMulta";
            txtMontoMulta.ReadOnly = true;
            txtMontoMulta.Size = new Size(110, 25);
            txtMontoMulta.TabIndex = 11;
            txtMontoMulta.Text = "0.00";
            txtMontoMulta.KeyPress += txtMontoMulta_KeyPress_1;
            txtMontoMulta.Leave += txtMontoMulta_Leave_1;
            // 
            // lblFechaVencimiento
            // 
            lblFechaVencimiento.AutoSize = true;
            lblFechaVencimiento.Location = new Point(425, 116);
            lblFechaVencimiento.Name = "lblFechaVencimiento";
            lblFechaVencimiento.Size = new Size(84, 19);
            lblFechaVencimiento.TabIndex = 12;
            lblFechaVencimiento.Text = "Vencimiento";
            // 
            // dtpFechaVencimiento
            // 
            dtpFechaVencimiento.Format = DateTimePickerFormat.Short;
            dtpFechaVencimiento.Location = new Point(575, 113);
            dtpFechaVencimiento.Name = "dtpFechaVencimiento";
            dtpFechaVencimiento.Size = new Size(155, 25);
            dtpFechaVencimiento.TabIndex = 13;
            dtpFechaVencimiento.ValueChanged += dtpFechaVencimiento_ValueChanged_1;
            // 
            // lblFechaRegistro
            // 
            lblFechaRegistro.AutoSize = true;
            lblFechaRegistro.Location = new Point(425, 156);
            lblFechaRegistro.Name = "lblFechaRegistro";
            lblFechaRegistro.Size = new Size(95, 19);
            lblFechaRegistro.TabIndex = 14;
            lblFechaRegistro.Text = "Fecha registro";
            // 
            // dtpFechaRegistro
            // 
            dtpFechaRegistro.Format = DateTimePickerFormat.Short;
            dtpFechaRegistro.Location = new Point(575, 153);
            dtpFechaRegistro.Name = "dtpFechaRegistro";
            dtpFechaRegistro.Size = new Size(155, 25);
            dtpFechaRegistro.TabIndex = 15;
            dtpFechaRegistro.ValueChanged += dtpFechaRegistro_ValueChanged_1;
            // 
            // grpMotivoMulta
            // 
            grpMotivoMulta.Controls.Add(rdoMorosidad);
            grpMotivoMulta.Controls.Add(rdoDeterioro);
            grpMotivoMulta.Location = new Point(750, 28);
            grpMotivoMulta.Name = "grpMotivoMulta";
            grpMotivoMulta.Size = new Size(245, 72);
            grpMotivoMulta.TabIndex = 16;
            grpMotivoMulta.TabStop = false;
            grpMotivoMulta.Text = "Motivo de multa";
            // 
            // rdoMorosidad
            // 
            rdoMorosidad.AutoSize = true;
            rdoMorosidad.Checked = true;
            rdoMorosidad.Location = new Point(15, 32);
            rdoMorosidad.Name = "rdoMorosidad";
            rdoMorosidad.Size = new Size(93, 23);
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
            rdoDeterioro.Size = new Size(85, 23);
            rdoDeterioro.TabIndex = 1;
            rdoDeterioro.Text = "Deterioro";
            rdoDeterioro.UseVisualStyleBackColor = true;
            rdoDeterioro.CheckedChanged += rdoDeterioro_CheckedChanged_1;
            // 
            // chkEnviarAlerta
            // 
            chkEnviarAlerta.AutoSize = true;
            chkEnviarAlerta.Checked = true;
            chkEnviarAlerta.CheckState = CheckState.Checked;
            chkEnviarAlerta.Location = new Point(750, 114);
            chkEnviarAlerta.Name = "chkEnviarAlerta";
            chkEnviarAlerta.Size = new Size(177, 23);
            chkEnviarAlerta.TabIndex = 17;
            chkEnviarAlerta.Text = "Enviar alerta/notificación";
            chkEnviarAlerta.UseVisualStyleBackColor = true;
            chkEnviarAlerta.CheckedChanged += chkEnviarAlerta_CheckedChanged_1;
            // 
            // chkMultaPagada
            // 
            chkMultaPagada.AutoSize = true;
            chkMultaPagada.Location = new Point(750, 148);
            chkMultaPagada.Name = "chkMultaPagada";
            chkMultaPagada.Size = new Size(113, 23);
            chkMultaPagada.TabIndex = 18;
            chkMultaPagada.Text = "Multa pagada";
            chkMultaPagada.UseVisualStyleBackColor = true;
            chkMultaPagada.CheckedChanged += chkMultaPagada_CheckedChanged_1;
            // 
            // picReferencia
            // 
            picReferencia.BorderStyle = BorderStyle.FixedSingle;
            picReferencia.Location = new Point(1015, 33);
            picReferencia.Name = "picReferencia";
            picReferencia.Size = new Size(135, 150);
            picReferencia.SizeMode = PictureBoxSizeMode.Zoom;
            picReferencia.TabIndex = 19;
            picReferencia.TabStop = false;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(20, 212);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(115, 38);
            btnCalcular.TabIndex = 20;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click_1;
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(148, 212);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(110, 38);
            btnCrear.TabIndex = 21;
            btnCrear.Text = "Crear";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click_1;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(271, 212);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(115, 38);
            btnActualizar.TabIndex = 22;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click_1;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(399, 212);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(110, 38);
            btnEliminar.TabIndex = 23;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click_1;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(522, 212);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 38);
            btnLimpiar.TabIndex = 24;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click_1;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(645, 212);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(105, 38);
            btnCerrar.TabIndex = 25;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            btnCerrar.Click += btnCerrar_Click_1;
            // 
            // grpRegistros
            // 
            grpRegistros.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpRegistros.Controls.Add(dgvSanciones);
            grpRegistros.Location = new Point(15, 302);
            grpRegistros.Name = "grpRegistros";
            grpRegistros.Padding = new Padding(10);
            grpRegistros.Size = new Size(845, 495);
            grpRegistros.TabIndex = 1;
            grpRegistros.TabStop = false;
            grpRegistros.Text = "Sanciones, notificaciones y recordatorios";
            // 
            // dgvSanciones
            // 
            dgvSanciones.AllowUserToAddRows = false;
            dgvSanciones.AllowUserToDeleteRows = false;
            dgvSanciones.BackgroundColor = SystemColors.Window;
            dgvSanciones.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSanciones.Columns.AddRange(new DataGridViewColumn[] { colId, colUsuario, colLibro, colTipoGestion, colMotivo, colDiasRetraso, colMontoMulta, colFechaVencimiento, colAlertaEnviada, colPagada });
            dgvSanciones.Dock = DockStyle.Fill;
            dgvSanciones.Location = new Point(10, 28);
            dgvSanciones.MultiSelect = false;
            dgvSanciones.Name = "dgvSanciones";
            dgvSanciones.ReadOnly = true;
            dgvSanciones.RowHeadersVisible = false;
            dgvSanciones.RowHeadersWidth = 51;
            dgvSanciones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanciones.Size = new Size(825, 457);
            dgvSanciones.TabIndex = 0;
            dgvSanciones.CellClick += dgvSanciones_CellClick_1;
            // 
            // colId
            // 
            colId.HeaderText = "ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Width = 55;
            // 
            // colUsuario
            // 
            colUsuario.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colUsuario.HeaderText = "Usuario";
            colUsuario.MinimumWidth = 6;
            colUsuario.Name = "colUsuario";
            colUsuario.ReadOnly = true;
            // 
            // colLibro
            // 
            colLibro.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colLibro.HeaderText = "Libro";
            colLibro.MinimumWidth = 6;
            colLibro.Name = "colLibro";
            colLibro.ReadOnly = true;
            // 
            // colTipoGestion
            // 
            colTipoGestion.HeaderText = "Tipo";
            colTipoGestion.MinimumWidth = 6;
            colTipoGestion.Name = "colTipoGestion";
            colTipoGestion.ReadOnly = true;
            colTipoGestion.Width = 110;
            // 
            // colMotivo
            // 
            colMotivo.HeaderText = "Motivo";
            colMotivo.MinimumWidth = 6;
            colMotivo.Name = "colMotivo";
            colMotivo.ReadOnly = true;
            // 
            // colDiasRetraso
            // 
            colDiasRetraso.HeaderText = "Días";
            colDiasRetraso.MinimumWidth = 6;
            colDiasRetraso.Name = "colDiasRetraso";
            colDiasRetraso.ReadOnly = true;
            colDiasRetraso.Width = 65;
            // 
            // colMontoMulta
            // 
            colMontoMulta.HeaderText = "Multa";
            colMontoMulta.MinimumWidth = 6;
            colMontoMulta.Name = "colMontoMulta";
            colMontoMulta.ReadOnly = true;
            colMontoMulta.Width = 80;
            // 
            // colFechaVencimiento
            // 
            colFechaVencimiento.HeaderText = "Vencimiento";
            colFechaVencimiento.MinimumWidth = 6;
            colFechaVencimiento.Name = "colFechaVencimiento";
            colFechaVencimiento.ReadOnly = true;
            colFechaVencimiento.Width = 105;
            // 
            // colAlertaEnviada
            // 
            colAlertaEnviada.HeaderText = "Alerta";
            colAlertaEnviada.MinimumWidth = 6;
            colAlertaEnviada.Name = "colAlertaEnviada";
            colAlertaEnviada.ReadOnly = true;
            colAlertaEnviada.Width = 65;
            // 
            // colPagada
            // 
            colPagada.HeaderText = "Pagada";
            colPagada.MinimumWidth = 6;
            colPagada.Name = "colPagada";
            colPagada.ReadOnly = true;
            colPagada.Width = 70;
            // 
            // grpAlertas
            // 
            grpAlertas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            grpAlertas.Controls.Add(lstHistorialAlertas);
            grpAlertas.Location = new Point(872, 302);
            grpAlertas.Name = "grpAlertas";
            grpAlertas.Padding = new Padding(10);
            grpAlertas.Size = new Size(314, 495);
            grpAlertas.TabIndex = 2;
            grpAlertas.TabStop = false;
            grpAlertas.Text = "Alertas y recordatorios enviados";
            // 
            // lstHistorialAlertas
            // 
            lstHistorialAlertas.Dock = DockStyle.Fill;
            lstHistorialAlertas.FormattingEnabled = true;
            lstHistorialAlertas.Location = new Point(10, 28);
            lstHistorialAlertas.Name = "lstHistorialAlertas";
            lstHistorialAlertas.Size = new Size(294, 457);
            lstHistorialAlertas.TabIndex = 0;
            lstHistorialAlertas.SelectedIndexChanged += lstHistorialAlertas_SelectedIndexChanged_1;
            // 
            // lblTotalRegistros
            // 
            lblTotalRegistros.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalRegistros.AutoSize = true;
            lblTotalRegistros.Location = new Point(15, 807);
            lblTotalRegistros.Name = "lblTotalRegistros";
            lblTotalRegistros.Size = new Size(110, 19);
            lblTotalRegistros.TabIndex = 3;
            lblTotalRegistros.Text = "Total registros: 0";
            // 
            // Sanciones_y_notificaciones
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1201, 840);
            Controls.Add(lblTotalRegistros);
            Controls.Add(grpAlertas);
            Controls.Add(grpRegistros);
            Controls.Add(grpDatosSancion);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Sanciones_y_notificaciones";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Gestión de Sanciones y Notificaciones";
            FormClosing += Sanciones_y_notificaciones_FormClosing_1;
            Load += Sanciones_y_notificaciones_Load;
            grpDatosSancion.ResumeLayout(false);
            grpDatosSancion.PerformLayout();
            grpMotivoMulta.ResumeLayout(false);
            grpMotivoMulta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picReferencia).EndInit();
            grpRegistros.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSanciones).EndInit();
            grpAlertas.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpDatosSancion;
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
        private GroupBox grpRegistros;
        private DataGridView dgvSanciones;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colUsuario;
        private DataGridViewTextBoxColumn colLibro;
        private DataGridViewTextBoxColumn colTipoGestion;
        private DataGridViewTextBoxColumn colMotivo;
        private DataGridViewTextBoxColumn colDiasRetraso;
        private DataGridViewTextBoxColumn colMontoMulta;
        private DataGridViewTextBoxColumn colFechaVencimiento;
        private DataGridViewCheckBoxColumn colAlertaEnviada;
        private DataGridViewCheckBoxColumn colPagada;
        private GroupBox grpAlertas;
        private ListBox lstHistorialAlertas;
        private Label lblTotalRegistros;
        private Button btnBuscar;
        private TextBox txtBuscar;
    }
}