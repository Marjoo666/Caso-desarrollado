using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caso_desarrollado
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            //CAPTURANDO LOS VALORES DEL  FORMULARIO
            int NumFactura = int.Parse(txtNumFact.Text);
            DateTime FechaFact = DateTime.Parse(txtFechaFact.Text);
            double montoFact = double.Parse(txtMontoFact.Text);

            //OBJETO DE LA CLASE FACTURA
            Factura objF = new Factura (NumFactura, FechaFact, montoFact);

            //IMPRIMIENDO EN LA LISTA
            ListViewItem fila = new ListViewItem(objF.numFactura.ToString());
            fila.SubItems.Add(objF.fechaFact.ToShortDateString());
            fila.SubItems.Add(objF.montoFact.ToString("C"));
            IvFacturas.Items.Add(fila);

            //MOSTRANDO LOS MONTOS
            lblTotalFact.Text = objF.totalfacturas().ToString();
            lblTotalSub.Text = objF.calculaTotalSubtotal().ToString("C");
            lblComision.Text = objF.calculaComision().ToString("C");
        }

        private void IvFacturas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
