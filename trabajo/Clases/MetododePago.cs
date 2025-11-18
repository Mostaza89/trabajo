using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace trabajo.Clases
{
    internal interface MetododePago
    {
        double Saldo { get; set; }
        bool ProcesarPago(double cantidad);
    }
}
