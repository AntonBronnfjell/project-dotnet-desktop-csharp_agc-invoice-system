using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace facturaAGC
{
    public partial class formFactura : Form
    {
        public formFactura()
        {
            InitializeComponent();
        }

        private void buttonCalcular_Click(object sender, EventArgs e)
        {
            classFactura classFactura = new classFactura();
            try
            {
                if (radioEfectivo.Checked)
                {
                    MessageBox.Show(classFactura.Calcular(Convert.ToInt32(textCantidad.Text), textDescipcion.Text, Convert.ToDouble(textPrecio.Text), 0));
                }
                else if (radioDebito.Checked)
                {
                    MessageBox.Show(classFactura.Calcular(Convert.ToInt32(textCantidad.Text), textDescipcion.Text, Convert.ToDouble(textPrecio.Text), 0.03));
                }
                else if (radioCredito.Checked)
                {
                    MessageBox.Show(classFactura.Calcular(Convert.ToInt32(textCantidad.Text), textDescipcion.Text, Convert.ToDouble(textPrecio.Text), 0.1));
                }
                else
                {
                    MessageBox.Show("Elige el metodo de pago");
                }
                textSubtotal.Text = classFactura.subtotal.ToString();
                textIVA.Text = classFactura.iva.ToString();
                textTotal.Text = classFactura.total.ToString();
            }
            catch (Exception error)
            {
                MessageBox.Show("Error", error.Message);
            }
        }

        private void buttonLimpiar_Click(object sender, EventArgs e)
        {
            textCantidad.Text = textDescipcion.Text = textPrecio.Text = textSubtotal.Text = textIVA.Text = textTotal.Text = string.Empty;
        }

        private void buttonSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void radioEfectivo_Click(object sender, EventArgs e)
        {
            radioEfectivo.Checked = true;
            radioDebito.Checked = false;
            radioCredito.Checked = false;
        }

        private void radioDebito_Click(object sender, EventArgs e)
        {
            radioEfectivo.Checked = false;
            radioDebito.Checked = true;
            radioCredito.Checked = false;
        }

        private void radioCredito_Click(object sender, EventArgs e)
        {
            radioEfectivo.Checked = false;
            radioDebito.Checked = false;
            radioCredito.Checked = true;
        }
    }
}
