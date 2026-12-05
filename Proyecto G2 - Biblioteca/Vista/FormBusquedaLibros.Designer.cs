namespace Proyecto_G2___Yandry_Cepeda.Vistas
{
    partial class FormBusquedaLibros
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
            grpFiltros = new GroupBox();
            lblCategoria = new Label();
            cboCategoria = new ComboBox();
            lblCriterio = new Label();
            txtCriterio = new TextBox();
            chkSoloDisponibles = new CheckBox();
            grpBuscarPor = new GroupBox();
            rdoPorTitulo = new RadioButton();
            rdoPorAutor = new RadioButton();
            rdoPorIsbn = new RadioButton();
            btnBuscar = new Button();
            btnLimpiar = new Button();
            btnCerrar = new Button();
            grpResultados = new GroupBox();
            dgvResultados = new DataGridView();
            colIsbn = new DataGridViewTextBoxColumn();
            colTitulo = new DataGridViewTextBoxColumn();
            colAutor = new DataGridViewTextBoxColumn();
            colCategoria = new DataGridViewTextBoxColumn();
            colDisponible = new DataGridViewCheckBoxColumn();
            lblTotalResultados = new Label();
            grpFiltros.SuspendLayout();
            grpBuscarPor.SuspendLayout();
            grpResultados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            SuspendLayout();
            // 
            // grpFiltros
            // 
            grpFiltros.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpFiltros.Controls.Add(lblCategoria);
            grpFiltros.Controls.Add(cboCategoria);
            grpFiltros.Controls.Add(lblCriterio);
            grpFiltros.Controls.Add(txtCriterio);
            grpFiltros.Controls.Add(chkSoloDisponibles);
            grpFiltros.Controls.Add(grpBuscarPor);
            grpFiltros.Controls.Add(btnBuscar);
            grpFiltros.Controls.Add(btnLimpiar);
            grpFiltros.Controls.Add(btnCerrar);
            grpFiltros.Location = new Point(15, 15);
            grpFiltros.Name = "grpFiltros";
            grpFiltros.Size = new Size(1171, 170);
            grpFiltros.TabIndex = 0;
            grpFiltros.TabStop = false;
            grpFiltros.Text = "Filtros de búsqueda";
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(20, 38);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(84, 23);
            lblCategoria.TabIndex = 0;
            lblCategoria.Text = "Categoría";
            // 
            // cboCategoria
            // 
            cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(130, 35);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(230, 31);
            cboCategoria.TabIndex = 1;
            // 
            // lblCriterio
            // 
            lblCriterio.AutoSize = true;
            lblCriterio.Location = new Point(20, 85);
            lblCriterio.Name = "lblCriterio";
            lblCriterio.Size = new Size(66, 23);
            lblCriterio.TabIndex = 2;
            lblCriterio.Text = "Criterio";
            // 
            // txtCriterio
            // 
            txtCriterio.Location = new Point(130, 82);
            txtCriterio.Name = "txtCriterio";
            txtCriterio.Size = new Size(230, 30);
            txtCriterio.TabIndex = 3;
            // 
            // chkSoloDisponibles
            // 
            chkSoloDisponibles.AutoSize = true;
            chkSoloDisponibles.Location = new Point(130, 127);
            chkSoloDisponibles.Name = "chkSoloDisponibles";
            chkSoloDisponibles.Size = new Size(155, 27);
            chkSoloDisponibles.TabIndex = 4;
            chkSoloDisponibles.Text = "Solo disponibles";
            chkSoloDisponibles.UseVisualStyleBackColor = true;
            // 
            // grpBuscarPor
            // 
            grpBuscarPor.Controls.Add(rdoPorTitulo);
            grpBuscarPor.Controls.Add(rdoPorAutor);
            grpBuscarPor.Controls.Add(rdoPorIsbn);
            grpBuscarPor.Location = new Point(400, 25);
            grpBuscarPor.Name = "grpBuscarPor";
            grpBuscarPor.Size = new Size(340, 70);
            grpBuscarPor.TabIndex = 5;
            grpBuscarPor.TabStop = false;
            grpBuscarPor.Text = "Buscar por";
            // 
            // rdoPorTitulo
            // 
            rdoPorTitulo.AutoSize = true;
            rdoPorTitulo.Checked = true;
            rdoPorTitulo.Location = new Point(15, 30);
            rdoPorTitulo.Name = "rdoPorTitulo";
            rdoPorTitulo.Size = new Size(74, 27);
            rdoPorTitulo.TabIndex = 0;
            rdoPorTitulo.TabStop = true;
            rdoPorTitulo.Text = "Título";
            rdoPorTitulo.UseVisualStyleBackColor = true;
            // 
            // rdoPorAutor
            // 
            rdoPorAutor.AutoSize = true;
            rdoPorAutor.Location = new Point(125, 30);
            rdoPorAutor.Name = "rdoPorAutor";
            rdoPorAutor.Size = new Size(74, 27);
            rdoPorAutor.TabIndex = 1;
            rdoPorAutor.Text = "Autor";
            rdoPorAutor.UseVisualStyleBackColor = true;
            // 
            // rdoPorIsbn
            // 
            rdoPorIsbn.AutoSize = true;
            rdoPorIsbn.Location = new Point(235, 30);
            rdoPorIsbn.Name = "rdoPorIsbn";
            rdoPorIsbn.Size = new Size(68, 27);
            rdoPorIsbn.TabIndex = 2;
            rdoPorIsbn.Text = "ISBN";
            rdoPorIsbn.UseVisualStyleBackColor = true;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(400, 115);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(105, 35);
            btnBuscar.TabIndex = 6;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(520, 115);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(105, 35);
            btnLimpiar.TabIndex = 7;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // btnCerrar
            // 
            btnCerrar.Location = new Point(640, 115);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(100, 35);
            btnCerrar.TabIndex = 8;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = true;
            // 
            // grpResultados
            // 
            grpResultados.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpResultados.Controls.Add(dgvResultados);
            grpResultados.Location = new Point(15, 195);
            grpResultados.Name = "grpResultados";
            grpResultados.Padding = new Padding(10);
            grpResultados.Size = new Size(1171, 600);
            grpResultados.TabIndex = 1;
            grpResultados.TabStop = false;
            grpResultados.Text = "Resultados";
            // 
            // dgvResultados
            // 
            dgvResultados.AllowUserToAddRows = false;
            dgvResultados.AllowUserToDeleteRows = false;
            dgvResultados.BackgroundColor = SystemColors.Window;
            dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultados.Columns.AddRange(new DataGridViewColumn[] { colIsbn, colTitulo, colAutor, colCategoria, colDisponible });
            dgvResultados.Dock = DockStyle.Fill;
            dgvResultados.Location = new Point(10, 33);
            dgvResultados.MultiSelect = false;
            dgvResultados.Name = "dgvResultados";
            dgvResultados.ReadOnly = true;
            dgvResultados.RowHeadersVisible = false;
            dgvResultados.RowHeadersWidth = 51;
            dgvResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultados.Size = new Size(1151, 557);
            dgvResultados.TabIndex = 0;
            // 
            // colIsbn
            // 
            colIsbn.HeaderText = "ISBN";
            colIsbn.MinimumWidth = 6;
            colIsbn.Name = "colIsbn";
            colIsbn.ReadOnly = true;
            colIsbn.Width = 125;
            // 
            // colTitulo
            // 
            colTitulo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTitulo.HeaderText = "Título";
            colTitulo.MinimumWidth = 6;
            colTitulo.Name = "colTitulo";
            colTitulo.ReadOnly = true;
            // 
            // colAutor
            // 
            colAutor.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colAutor.HeaderText = "Autor";
            colAutor.MinimumWidth = 6;
            colAutor.Name = "colAutor";
            colAutor.ReadOnly = true;
            // 
            // colCategoria
            // 
            colCategoria.HeaderText = "Categoría";
            colCategoria.MinimumWidth = 6;
            colCategoria.Name = "colCategoria";
            colCategoria.ReadOnly = true;
            colCategoria.Width = 125;
            // 
            // colDisponible
            // 
            colDisponible.HeaderText = "Disponible";
            colDisponible.MinimumWidth = 6;
            colDisponible.Name = "colDisponible";
            colDisponible.ReadOnly = true;
            colDisponible.Width = 90;
            // 
            // lblTotalResultados
            // 
            lblTotalResultados.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTotalResultados.AutoSize = true;
            lblTotalResultados.Location = new Point(15, 807);
            lblTotalResultados.Name = "lblTotalResultados";
            lblTotalResultados.Size = new Size(147, 23);
            lblTotalResultados.TabIndex = 2;
            lblTotalResultados.Text = "Total resultados: 0";
            // 
            // FormBusquedaLibros
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1201, 840);
            Controls.Add(lblTotalResultados);
            Controls.Add(grpResultados);
            Controls.Add(grpFiltros);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormBusquedaLibros";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Búsqueda de Libros";
            Load += FormBusquedaLibros_Load_1;
            grpFiltros.ResumeLayout(false);
            grpFiltros.PerformLayout();
            grpBuscarPor.ResumeLayout(false);
            grpBuscarPor.PerformLayout();
            grpResultados.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpFiltros;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.ComboBox cboCategoria;
        private System.Windows.Forms.Label lblCriterio;
        private System.Windows.Forms.TextBox txtCriterio;
        private System.Windows.Forms.CheckBox chkSoloDisponibles;
        private System.Windows.Forms.GroupBox grpBuscarPor;
        private System.Windows.Forms.RadioButton rdoPorTitulo;
        private System.Windows.Forms.RadioButton rdoPorAutor;
        private System.Windows.Forms.RadioButton rdoPorIsbn;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.GroupBox grpResultados;
        private System.Windows.Forms.DataGridView dgvResultados;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIsbn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTitulo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAutor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategoria;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colDisponible;
        private System.Windows.Forms.Label lblTotalResultados;

    }
}