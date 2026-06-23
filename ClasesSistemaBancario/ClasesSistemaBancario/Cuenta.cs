using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace ClasesSistemaBancario
{
    public abstract class Cuenta
    {
        public int NumeroDeCuenta { get;  set; }
        public string NombreTitular { get;  set; }
        public double Saldo { get;  set; }
        public string TipoDeCuenta { get;  set; }
        public virtual void Extraccion()
        {
            Console.WriteLine("Ingrese monto a retirar");
            double valorARetirar = 0;
            if (!double.TryParse(Console.ReadLine(), out valorARetirar))
            {
                Console.WriteLine("ERROR: Ingrese un valor que se pueda retirar.");
            } else if (valorARetirar > 0 && valorARetirar < Saldo) {
                Saldo -= valorARetirar;
            } else
            {
                Console.WriteLine("No tiene ese dinero para retirar");
            }
        }
        public virtual void Depositar()
        {
            Console.WriteLine("Ingrese monto a Depositar. ");
            double valorADepositar = 0;
            if (!double.TryParse(Console.ReadLine(), out valorADepositar))
            {
                Console.WriteLine("ERROR: Ingrese un valor que se pueda retirar.");
            } else if (valorADepositar > 0)
            {
                this.Saldo += valorADepositar;
                Console.WriteLine($"Se deposito: {valorADepositar}");
            }
            

        }
        public void MostrarCuenta()
        {
            Console.WriteLine("Cuenta:");
            Console.WriteLine("Titular= " + this.NombreTitular);
            Console.WriteLine("Numero De Cuenta = " + this.NumeroDeCuenta);
            Console.WriteLine("Saldo= " + this.Saldo);
            Console.WriteLine("Tipo De Cuenta= " + this.TipoDeCuenta);
        }

    }
          
}
