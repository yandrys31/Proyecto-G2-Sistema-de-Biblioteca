using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista.ConsultasReportesCatalogo
{
    public partial class FrmCatalogos : Form
    {
        public FrmCatalogos()
        {
            InitializeComponent();
        }

        private void FrmCatalogos_Load(object sender, EventArgs e)
        {
            RedondeoHelper.Redondear(panel2, 15);
            RedondeoHelper.Redondear(panel11, 15);
            RedondeoHelper.Redondear(panel5, 15);
            RedondeoHelper.Redondear(panel4, 15);
            RedondeoHelper.Redondear(panel6, 15);
            RedondeoHelper.Redondear(btnConsultar, 15);
            RedondeoHelper.Redondear(btnLimpiar, 15);
        }

        private void lblCriterio_Click(object sender, EventArgs e)
        {

        }
    }
}
