using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace trabajo.Clases
{
    internal class TarjetadeCredito: MetododePago
    {
        public int Numero { get; set; }
        public string Titular { get; set; }
        public double Saldo { get; set; }

        public TarjetadeCredito(int numero, string titular, double saldo)
        {
            Numero = numero;
            Titular = titular;
            Saldo = saldo;
        }

        public bool ProcesarPago(double cantidad)
        {
            if (Saldo >= cantidad)
            {
                Saldo -= cantidad;
                MessageBox.Show($"Pago con tarjeta realizado. Total pagado: {cantidad:C}", "Pago Exitoso");
                return true;
            }

            MessageBox.Show("Saldo insuficiente en la tarjeta.");
            return false;
        }
    }
}
