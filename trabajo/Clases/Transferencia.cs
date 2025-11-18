using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace trabajo.Clases
{
    internal class Transferencia: MetododePago
    {
        public string Banco { get; set; }
        public int Cuenta { get; set; }
        public double Saldo { get; set; }

        public Transferencia(string banco, int cuenta, double saldo)
        {
            Banco = banco;
            Cuenta = cuenta;
            Saldo = saldo;
        }

        public bool ProcesarPago(double cantidad)
        {
            if (Saldo >= cantidad)
            {
                Saldo -= cantidad;
                MessageBox.Show($"Transferencia realizada. Total pagado: {cantidad:C}", "Pago Exitoso");
                return true;
            }

            MessageBox.Show("Saldo insuficiente en la cuenta bancaria.");
            return false;
        }
    }
}
