namespace Proyecto_G2___Yandry_Cepeda.Vistas
{
    partial class FormPrincipal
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
            mnuLibros = new ToolStripMenuItem();
            mnuLibrosGestion = new ToolStripMenuItem();
            MnuLibrosBusqueda = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            prestamosYDevolucionesToolStripMenuItem = new ToolStripMenuItem();
            registrarUsuariosToolStripMenuItem = new ToolStripMenuItem();
            gestionUsuariosToolStripMenuItem = new ToolStripMenuItem();
            prestamosYDevolucionesToolStripMenuItem1 = new ToolStripMenuItem();
            consultaYReportesToolStripMenuItem = new ToolStripMenuItem();
            consultaToolStripMenuItem = new ToolStripMenuItem();
            reportesToolStripMenuItem = new ToolStripMenuItem();
            catalogosToolStripMenuItem = new ToolStripMenuItem();
            sancionesYNotificaionesToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // mnuLibros
            // 
            mnuLibros.DropDownItems.AddRange(new ToolStripItem[] { mnuLibrosGestion, MnuLibrosBusqueda });
            mnuLibros.ForeColor = Color.Black;
            mnuLibros.Name = "mnuLibros";
            mnuLibros.Size = new Size(51, 26);
            mnuLibros.Text = "Libros";
            // 
            // mnuLibrosGestion
            // 
            mnuLibrosGestion.Name = "mnuLibrosGestion";
            mnuLibrosGestion.Size = new Size(177, 22);
            mnuLibrosGestion.Text = "Gestion de Libros";
            mnuLibrosGestion.Click += mnuLibrosGestion_Click;
            // 
            // MnuLibrosBusqueda
            // 
            MnuLibrosBusqueda.Name = "MnuLibrosBusqueda";
            MnuLibrosBusqueda.Size = new Size(177, 22);
            MnuLibrosBusqueda.Text = "Busqueda de Libros";
            MnuLibrosBusqueda.Click += MnuLibrosBusqueda_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuLibros, prestamosYDevolucionesToolStripMenuItem, prestamosYDevolucionesToolStripMenuItem1, consultaYReportesToolStripMenuItem, sancionesYNotificaionesToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(1194, 30);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // prestamosYDevolucionesToolStripMenuItem
            // 
            prestamosYDevolucionesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { registrarUsuariosToolStripMenuItem, gestionUsuariosToolStripMenuItem });
            prestamosYDevolucionesToolStripMenuItem.ForeColor = Color.Black;
            prestamosYDevolucionesToolStripMenuItem.Name = "prestamosYDevolucionesToolStripMenuItem";
            prestamosYDevolucionesToolStripMenuItem.Size = new Size(115, 26);
            prestamosYDevolucionesToolStripMenuItem.Text = "Usuario y Lectores";
            // 
            // registrarUsuariosToolStripMenuItem
            // 
            registrarUsuariosToolStripMenuItem.Name = "registrarUsuariosToolStripMenuItem";
            registrarUsuariosToolStripMenuItem.Size = new Size(168, 22);
            registrarUsuariosToolStripMenuItem.Text = "Registrar Usuarios";
            registrarUsuariosToolStripMenuItem.Click += registrarUsuariosToolStripMenuItem_Click;
            // 
            // gestionUsuariosToolStripMenuItem
            // 
            gestionUsuariosToolStripMenuItem.Name = "gestionUsuariosToolStripMenuItem";
            gestionUsuariosToolStripMenuItem.Size = new Size(168, 22);
            gestionUsuariosToolStripMenuItem.Text = "Gestion Usuarios";
            gestionUsuariosToolStripMenuItem.Click += gestionUsuariosToolStripMenuItem_Click;
            // 
            // prestamosYDevolucionesToolStripMenuItem1
            // 
            prestamosYDevolucionesToolStripMenuItem1.ForeColor = Color.Black;
            prestamosYDevolucionesToolStripMenuItem1.Name = "prestamosYDevolucionesToolStripMenuItem1";
            prestamosYDevolucionesToolStripMenuItem1.Size = new Size(157, 26);
            prestamosYDevolucionesToolStripMenuItem1.Text = "Prestamos y Devoluciones";
            prestamosYDevolucionesToolStripMenuItem1.Click += prestamosYDevolucionesToolStripMenuItem1_Click;
            // 
            // consultaYReportesToolStripMenuItem
            // 
            consultaYReportesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { consultaToolStripMenuItem, reportesToolStripMenuItem, catalogosToolStripMenuItem });
            consultaYReportesToolStripMenuItem.ForeColor = Color.Black;
            consultaYReportesToolStripMenuItem.Name = "consultaYReportesToolStripMenuItem";
            consultaYReportesToolStripMenuItem.Size = new Size(124, 26);
            consultaYReportesToolStripMenuItem.Text = "Consulta y Reportes";
            // 
            // consultaToolStripMenuItem
            // 
            consultaToolStripMenuItem.Name = "consultaToolStripMenuItem";
            consultaToolStripMenuItem.Size = new Size(127, 22);
            consultaToolStripMenuItem.Text = "Consultas";
            consultaToolStripMenuItem.Click += consultaToolStripMenuItem_Click;
            // 
            // reportesToolStripMenuItem
            // 
            reportesToolStripMenuItem.Name = "reportesToolStripMenuItem";
            reportesToolStripMenuItem.Size = new Size(127, 22);
            reportesToolStripMenuItem.Text = "Reportes";
            reportesToolStripMenuItem.Click += reportesToolStripMenuItem_Click;
            // 
            // catalogosToolStripMenuItem
            // 
            catalogosToolStripMenuItem.Name = "catalogosToolStripMenuItem";
            catalogosToolStripMenuItem.Size = new Size(127, 22);
            catalogosToolStripMenuItem.Text = "Catalogos";
            catalogosToolStripMenuItem.Click += catalogosToolStripMenuItem_Click;
            // 
            // sancionesYNotificaionesToolStripMenuItem
            // 
            sancionesYNotificaionesToolStripMenuItem.AutoSize = false;
            sancionesYNotificaionesToolStripMenuItem.ForeColor = Color.Black;
            sancionesYNotificaionesToolStripMenuItem.Name = "sancionesYNotificaionesToolStripMenuItem";
            sancionesYNotificaionesToolStripMenuItem.Size = new Size(224, 26);
            sancionesYNotificaionesToolStripMenuItem.Text = "Sanciones y Notificaiones";
            sancionesYNotificaionesToolStripMenuItem.Click += sancionesYNotificaionesToolStripMenuItem_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1194, 821);
            Controls.Add(menuStrip1);
            ForeColor = Color.Black;
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SistemaBiblioteca";
            TransparencyKey = Color.FromArgb(64, 64, 64);
            Load += FormPrincipal_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ToolStripMenuItem mnuLibros;
        private ToolStripMenuItem mnuLibrosGestion;
        private ToolStripMenuItem MnuLibrosBusqueda;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem prestamosYDevolucionesToolStripMenuItem;
        private ToolStripMenuItem prestamosYDevolucionesToolStripMenuItem1;
        private ToolStripMenuItem consultaYReportesToolStripMenuItem;
        private ToolStripMenuItem sancionesYNotificaionesToolStripMenuItem;
        private ToolStripMenuItem consultaToolStripMenuItem;
        private ToolStripMenuItem reportesToolStripMenuItem;
        private ToolStripMenuItem catalogosToolStripMenuItem;
        private ToolStripMenuItem registrarUsuariosToolStripMenuItem;
        private ToolStripMenuItem gestionUsuariosToolStripMenuItem;
    }
}