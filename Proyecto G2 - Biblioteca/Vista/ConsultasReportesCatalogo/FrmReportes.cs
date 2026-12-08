using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Proyecto_G2___Yandry_Cepeda.Vista
{
    public partial class FrmReportes : Form
    {
        public FrmReportes()
        {
            InitializeComponent();
        }

        private void dtpDesde_ValueChanged(object sender, EventArgs e)
        {
            if (dtpDesde.Value > dtpHasta.Value)
            {
                MessageBox.Show("La fecha 'Desde' no puede ser mayor que la fecha 'Hasta'.",
                                "Validación de Fechas",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);


                dtpHasta.Value = dtpDesde.Value;
            }
        }

        private void cmbTipoReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipoReporte.SelectedIndex >= 0)
            {
                btnGenerarReporte.Enabled = true;
            }
            else
            {
                btnGenerarReporte.Enabled = false;
            }
        }

        private void btnGenerarReporte_Click(object sender, EventArgs e)
        {
            if (cmbTipoReporte.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, seleccione un tipo de reporte.", "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // Validación de rango de fechas
            if (dtpDesde.Value > dtpHasta.Value)
            {
                MessageBox.Show("El rango de fechas es incorrecto. Revise las fechas 'Desde' y 'Hasta'.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            dgvReportes.Rows.Clear();

            // Hacemos una simulacion de datos dependiendo del reporte elegido
            if (cmbTipoReporte.Text == "Prestamos Activos")
            {
                dgvReportes.Rows.Add("1", "Juan Pérez", "El Quijote", dtpDesde.Value.ToShortDateString(),
                    dtpHasta.Value.ToShortDateString(),
                    "Activo");

                dgvReportes.Rows.Add("2", "María López", "Cien Años de Soledad",
                    dtpDesde.Value.ToShortDateString(),
                    dtpHasta.Value.ToShortDateString(),
                    "Activo");
            }
            else
            {
                dgvReportes.Rows.Add("3", "Carlos Ruiz", "Fundación", dtpDesde.Value.ToShortDateString(),
                    dtpHasta.Value.ToShortDateString(),
                    "Finalizado");
            }

            MessageBox.Show("Reporte generado con éxito.", "Éxito",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            cmbTipoReporte.Items.Clear();

            // Opciones de reportes 
            cmbTipoReporte.Items.Add("Préstamos Activos");
            cmbTipoReporte.Items.Add("Libros Más Prestados");
            cmbTipoReporte.Items.Add("Usuarios Sancionados");
            cmbTipoReporte.Items.Add("Historial de Préstamos");



            btnGenerarReporte.Enabled = true;

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }
    }
}
