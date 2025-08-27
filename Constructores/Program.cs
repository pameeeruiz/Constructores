using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Acciones acciones = new Acciones();
            bool entrar = loggin();
            if (entrar)
            {
                EnumMenu opcion;
                do
                {
                    opcion = Menu();
                    switch (opcion)
                    {
                        case EnumMenu.Consultar:
                            Console.WriteLine("Tu saldo es: " + acciones.consultar());
                            break;
                        case EnumMenu.Depositar:
                            Console.WriteLine("Ingresa la cantidad a depositar:");
                            double dep = double.Parse(Console.ReadLine());
                            acciones.Depositar(dep);
                            break;
                        case EnumMenu.Retirar:
                            Console.WriteLine("Ingresa la cantidad a retirar:");
                            double ret = double.Parse(Console.ReadLine());
                            acciones.Retirar(ret);
                            break;
                        case EnumMenu.Salir:
                            Console.WriteLine("Gracias por usar el cajero");
                            break;
                        default:
                            Console.WriteLine("Opcion no valida");
                            break;
                    }
                } while (opcion != EnumMenu.Salir);
            }
            else
            {
                Console.WriteLine("Pin incorrecto");
            }
            Console.ReadKey();

        }

        static bool loggin()
        {
            Acciones acciones = new Acciones();

            Console.WriteLine("Bienvenid@ a nuestro Banco C.C!!");
            Console.WriteLine("Ingresa el pin:");
            string pin = Console.ReadLine();
            if (pin == "1234")
            {
                
                Console.WriteLine(acciones.saludo());
                return true;
               

            }
            else
            {
                return false;
            }
        }

        public enum EnumMenu
        {
            Consultar = 1, Depositar, Retirar, Salir
        }
        static EnumMenu Menu()
        {
            Console.WriteLine("1. Consultar");
            Console.WriteLine("2. Depositar");
            Console.WriteLine("3. Retirar");
            Console.WriteLine("4. Salir");
            Console.WriteLine("Elige una opcion:");
            EnumMenu opcion = (EnumMenu)int.Parse(Console.ReadLine());
            return opcion;
        }

    }
}
