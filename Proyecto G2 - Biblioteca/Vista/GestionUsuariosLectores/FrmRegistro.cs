using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.GestionUsuariosLectores
{
    public partial class FrmRegistro : Form
    {
        public FrmRegistro()
        {
            InitializeComponent();
        }

        private void FrmRegistro_Load(object sender, EventArgs e)
        {
            RedondeoHelper.Redondear(panel1, 15);
            RedondeoHelper.Redondear(panel2, 15);
            RedondeoHelper.Redondear(panel4, 15);
            RedondeoHelper.Redondear(panel5, 15);
            RedondeoHelper.Redondear(panel6, 15);
            RedondeoHelper.Redondear(panel7, 15);
            RedondeoHelper.Redondear(panel8, 15);
            RedondeoHelper.Redondear(panel9, 15);
            RedondeoHelper.Redondear(panel10, 15);
            RedondeoHelper.Redondear(panel11, 15);
            RedondeoHelper.Redondear(panel12, 15);
            RedondeoHelper.Redondear(panel13, 15);
            RedondeoHelper.Redondear(panel14, 15);
            RedondeoHelper.Redondear(panel15, 15);
            RedondeoHelper.Redondear(btnCrear, 15);
            RedondeoHelper.Redondear(btnLimpiar, 15);
        }

        private void panel10_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
