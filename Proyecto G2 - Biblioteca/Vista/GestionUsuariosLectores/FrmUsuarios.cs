using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.GestionUsuariosLectores
{
    public partial class FrmUsuarios : Form
    {
        public FrmUsuarios()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void pnlVistaUsuarios_Paint(object sender, PaintEventArgs e)
        {


        }

        private void FrmRegistro_Load(object sender, EventArgs e)
        {
            RedondeoHelper.Redondear(panel12, 15);
            RedondeoHelper.Redondear(panel1, 15);
            RedondeoHelper.Redondear(panel2, 15);
            RedondeoHelper.Redondear(panel4, 15);
            RedondeoHelper.Redondear(panel5, 15);
            RedondeoHelper.Redondear(panel9, 15);
            RedondeoHelper.Redondear(comboBox1, 15);
            RedondeoHelper.Redondear(comboBox2, 15);
            RedondeoHelper.Redondear(panel11, 15);
            RedondeoHelper.Redondear(btnCrear, 15);
            RedondeoHelper.Redondear(btnActualizar, 15);
            RedondeoHelper.Redondear(btnEliminar, 15);

            MostrarPanel(true); 
        }
        private void MostrarPanel(bool mostrarUsuarios)
        {
            pnlVistaUsuarios.Visible = mostrarUsuarios;
            pnlVistaRoles.Visible = !mostrarUsuarios;

            if (mostrarUsuarios)
                pnlVistaUsuarios.BringToFront();
            else
                pnlVistaRoles.BringToFront();

            // Opcional: resaltar cuál pestaña está activa
            btnUsuarios.BackColor = mostrarUsuarios
                ? ColorTranslator.FromHtml("#DCE4EE")
                : ColorTranslator.FromHtml("#F6F1E7");

            btnRoles.BackColor = !mostrarUsuarios
                ? ColorTranslator.FromHtml("#DCE4EE")
                : ColorTranslator.FromHtml("#F6F1E7");
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            MostrarPanel(true);
        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            MostrarPanel(false);
        }
    }
}
