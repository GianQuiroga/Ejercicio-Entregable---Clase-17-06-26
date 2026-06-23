using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ClasesSistemaBancario
{
    public class CuentaPlus : Cuenta
    {
        public CuentaPlus(int id, string NombreDeTitular, double SaldoInicial) {
            this.NumeroDeCuenta = id;
            this.NombreTitular = NombreDeTitular;
            this.Saldo = SaldoInicial;
            this.TipoDeCuenta = "Plus";
        }
        public override void Extraccion()
        {
            Console.WriteLine("Ingrese monto a retirar");
            double valorARetirar = 0;
            if (!double.TryParse(Console.ReadLine(), out valorARetirar))
            {
                Console.WriteLine("ERROR: Ingrese un valor que se pueda retirar.");
            }
            else if (valorARetirar > 0 && valorARetirar < Saldo)
            {
                this.Saldo -= valorARetirar - (valorARetirar * 0.025);
                Console.WriteLine($"Se retiro: {valorARetirar - (valorARetirar * 0.025)}");
            }
            else
            {
                Console.WriteLine("No se puede retirar ese dinero");
            }
        }
    }
}
