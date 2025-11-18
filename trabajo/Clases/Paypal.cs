using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace trabajo.Clases
{
    internal class Paypal : MetododePago
    {
        public string Correo { get; set; }
        public double Saldo { get; set; }

        public Paypal(string correo, double saldo)
        {
            Correo = correo;
            Saldo = saldo;
        }

        public bool ProcesarPago(double cantidad)
        {
            if (Saldo >= cantidad)
            {
                Saldo -= cantidad;
                MessageBox.Show($"Pago realizado con PayPal. Total pagado: {cantidad:C}", "Pago Exitoso");
                return true;
            }

            MessageBox.Show("Saldo insuficiente en PayPal.");
            return false;
        }
    }
}
