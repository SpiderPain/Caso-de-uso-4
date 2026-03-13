using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caso_de_uso_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void c_Click(object sender, EventArgs e)
        {
            //Capturando los valores del formulario
            int numFactura = int.Parse(txtNumFact.Text);
            DateTime fechaFact = DateTime.Parse(txtFechaFact.Text);
            double montoFact = double.Parse(txtMontoFact.Text);

            //Objeto de la clase Factura
            Factura objF = new Factura(numFactura, fechaFact, montoFact);

            //Imprimiendo en la lista
            ListViewItem fila = new ListViewItem(objF.numFactura.ToString());
            fila.SubItems.Add(objF.fechaFact.ToString());
            fila.SubItems.Add(objF.montoFact.ToString("C"));
            lvFacturas.Items.Add(fila);

            //Mostrando los montos
            lblTotalFact.Text = objF.totalFacturas().ToString();
            lblTotalSub.Text = objF.calculaTotalSubtotal().ToString("C");
            lblComision.Text = objF.calculaComision().ToString("C");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Configurar ListView para que muestre subitems (modo Details) y columnas
            lvFacturas.View = View.Details;
            lvFacturas.FullRowSelect = true;
            lvFacturas.Columns.Clear();
            lvFacturas.Columns.Add("N° Factura", 100);
            lvFacturas.Columns.Add("Fecha", 150);
            lvFacturas.Columns.Add("Monto", 100);

            // Mostrar fecha actual
            lblFecha.Text = DateTime.Now.ToString();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            txtNumFact.Clear();
            txtMontoFact.Clear();
            txtFechaFact.Clear();

        }
    }
}
