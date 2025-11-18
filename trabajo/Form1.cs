using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using trabajo.Clases;

namespace trabajo
{
    public partial class Form1 : Form
    {
        Dictionary<CheckBox, double> precios;
        public Form1()
        {
            InitializeComponent();

            precios = new Dictionary<CheckBox, double>
            {
                { checkBox1, 250 },
                { checkBox2, 100 },
                { checkBox3, 50.50 },
                { checkBox4, 80 },
                { checkBox5, 120 },
                { checkBox6, 200 }
            };

            comboBoxMetodo.Items.Add("PayPal");
            comboBoxMetodo.Items.Add("Tarjeta de crédito");
            comboBoxMetodo.Items.Add("Transferencia bancaria");
        }

        private void textBoxbanco_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxnumcuenta_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxnumtarjeta_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void textBoxtitular_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxcorreo_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonpago_Click(object sender, EventArgs e)
        {
            double total = precios.Where(p => p.Key.Checked).Sum(p => p.Value);

            if (total == 0)
            {
                MessageBox.Show("Selecciona artículos.");
                return;
            }

            if (comboBoxMetodo.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona un método de pago.");
                return;
            }

            MetododePago metodo = null;
            string metodoSel = comboBoxMetodo.SelectedItem.ToString();
            int numTemporal;

            switch (metodoSel)
            {
                case "PayPal":
                    if (string.IsNullOrWhiteSpace(textBoxcorreo.Text))
                    {
                        MessageBox.Show("Ingresa tu correo de PayPal.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    metodo = new Paypal(textBoxcorreo.Text, 1000);
                    break;

                case "Tarjeta de crédito":
                    if (string.IsNullOrWhiteSpace(textBoxnumtarjeta.Text) || !int.TryParse(textBoxnumtarjeta.Text, out numTemporal))
                    {
                        MessageBox.Show("Ingresa un número de tarjeta válido (solo dígitos).", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(textBoxtitular.Text))
                    {
                        MessageBox.Show("Ingresa el nombre del titular.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    metodo = new TarjetadeCredito(numTemporal, textBoxtitular.Text, 1500);
                    break;

                case "Transferencia bancaria":
                    if (string.IsNullOrWhiteSpace(textBoxbanco.Text))
                    {
                        MessageBox.Show("Ingresa el nombre del banco.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(textBoxnumcuenta.Text) || !int.TryParse(textBoxnumcuenta.Text, out numTemporal))
                    {
                        MessageBox.Show("Ingresa un número de cuenta válido (solo dígitos).", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    metodo = new Transferencia(textBoxbanco.Text, numTemporal, 2000);
                    break;
            }

            if (metodo != null)
            {
                metodo.ProcesarPago(total);
            }
        }


        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboBoxMetodo_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}
