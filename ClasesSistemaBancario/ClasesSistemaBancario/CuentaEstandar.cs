using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClasesSistemaBancario
{
    public class CuentaEstandar : Cuenta
    {
        public CuentaEstandar(int id, string nombreTitular, double SaldoInicial)
        {
            this.NumeroDeCuenta = id;
            this.NombreTitular = nombreTitular;
            this.Saldo = SaldoInicial;
            this.TipoDeCuenta = "Estandar";        
        }
        public override void Extraccion()
        {
            Console.WriteLine("Ingrese monto a retirar");
            double valorARetirar = 0;
            if (!double.TryParse(Console.ReadLine(), out valorARetirar))
            {
                Console.WriteLine("ERROR: Ingrese un valor que se pueda retirar.");
            }
            else if (valorARetirar > 0 && valorARetirar < Saldo && valorARetirar <= 50000)
            {
                this.Saldo -=  valorARetirar - (valorARetirar * 0.05);
                Console.WriteLine($"Se retiro: {valorARetirar - (valorARetirar * 0.05)}");
            }
            else
            {
                Console.WriteLine("No se puede retirar ese dinero");

            }
            
        }
    }
}
