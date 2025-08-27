using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructores
{
    internal class Acciones
    {
        private double saldo = 0;

        private string nombre = " Hola Pamela";

        public string saludo()
        {
            return nombre;
        }

        public double consultar ()
        { 
            return saldo;
        }

        public void Depositar (double dep)
        {
            saldo += dep;
        }
        public void Retirar (double ret)
        {
            if (saldo > ret)
            {
                saldo -= ret;
            }
            else
            {
                Console.WriteLine("Saldo insuficiente");
            }
        }
    }
}
