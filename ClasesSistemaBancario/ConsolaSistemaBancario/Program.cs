using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClasesSistemaBancario;
    
namespace ConsolaSistemaBancario
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Cuenta> listaDeCuentas = new List<Cuenta>();

            Console.WriteLine("¡Bienvenido!");
            int opcion = 0;

            while (true)
            {
                Console.WriteLine("\n--- SISTEMA GESTIÓN DE BANCARIA ---");
                Console.WriteLine("1. Agregar una cuenta");
                Console.WriteLine("2. Realizar una operacion");
                Console.WriteLine("3. Consultar cuenta");
                Console.WriteLine("4. Mostrar todas las cuentas");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                opcion = int.Parse(Console.ReadLine());
                Console.Clear();

                // Si elige la opción de salida, salir.
                if (opcion == 5)
                {
                    break;
                }

                switch (opcion)
                {
                    case 1:
                        AgregarCuenta(listaDeCuentas);
                        break;
                    case 2:
                        RealizarOperacion(listaDeCuentas);
                        break;
                    case 3:
                        ConsultarCuenta(listaDeCuentas);
                        break;
                    case 4:
                        MostrarTodasLasCuentas(listaDeCuentas);
                        break;
                }
            }

            Console.WriteLine("Cierre SISTEMA DE GESTION BANCARIA");

        }

        static void AgregarCuenta(List<Cuenta> listaDeCuentas)
        {
            int opcion = 0;
            do
            {
                Console.WriteLine("\n--- Elija tipo de cuenta ---");
                Console.WriteLine("1. Estandar");
                Console.WriteLine("2. Plus");
                Console.WriteLine("3. Salir");

                if (!int.TryParse(Console.ReadLine(), out opcion) ) 
                {
                    Console.WriteLine("ERROR: No se puede ingresar ese tipo de dato.");
                    break;
                }
              
                if (opcion == 3)
                {
                    break;
                }
                Random rnd = new Random();
                Console.WriteLine("Ingrese nombre del titular:  ");
                string NombreTitular = Console.ReadLine();
                double SaldoInicial = 0;
                do
                {
                    Console.WriteLine("Ingrese saldo inicial: ");
                    if (!double.TryParse(Console.ReadLine(), out SaldoInicial))
                    {
                        Console.WriteLine("ERROR: No se puede ingresar ese tipo de dato.");
                    }
                    else if (SaldoInicial >= 0)
                    {
                        Console.WriteLine("Saldo Guardado");
                        break;
                    }
                } while (true);
                int ID = 0;
                do
                {
                    bool IDexistente = false;
                    ID = rnd.Next(1, 1000);
                    foreach (Cuenta cuenta in listaDeCuentas)
                    {
                        if (cuenta.NumeroDeCuenta == ID)
                        {
                            IDexistente = true;
                            continue;
                        }
                    }
                    if (IDexistente)
                    {
                        Console.WriteLine("Generando Nuevo ID");
                    }
                    else
                    {
                        Console.WriteLine("Su Numero de cuenta es: " + ID);
                        break;
                    }
                } while (true);
                switch (opcion)
                {
                    case 1:
                        
                        listaDeCuentas.Add(new CuentaEstandar(ID, NombreTitular, SaldoInicial));
                        Console.WriteLine("Cuenta creada Exitosamente");
                        break;

                    case 2:
                        
                        listaDeCuentas.Add(new CuentaPlus(ID, NombreTitular, SaldoInicial));
                        break;
                }
                break;
            }while (true);

        }
        static void RealizarOperacion(List<Cuenta> listaDeCuentas)
        {
            int opcion = 0;
            do
            {
                Console.WriteLine("\n--- Elija Operacion a Realizar ---");
                Console.WriteLine("1. Retirar");
                Console.WriteLine("2. Depositar");
                Console.WriteLine("3. Salir");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("ERROR: No se puede ingresar ese tipo de dato.");
                    break;
                }

                if (opcion == 3)
                {
                    break;

                }
                Console.WriteLine("Ingrese ID De la cuenta a extraer dinero: ");
                int IDretiro = 0;
                if (!int.TryParse(Console.ReadLine(), out IDretiro))
                {
                    Console.WriteLine("ERROR: No se puede ingresar ese tipo de dato.");
                    break;
                }
                if (IDretiro == 3)
                {
                    break;
                }
                Cuenta CuentaEncontrada = null;
                foreach (Cuenta cuenta in listaDeCuentas)
                {
                    if (cuenta.NumeroDeCuenta == IDretiro)
                    {
                        CuentaEncontrada = cuenta;
                        Console.WriteLine("Cuenta encontrada!!");
                    }
                }
                if (CuentaEncontrada == null)
                {
                    Console.WriteLine("ERROR: Cuenta No encontrada");
                    break;
                }
                
            switch (opcion)
                {

                    case 1:
                        CuentaEncontrada.Extraccion();
                        break;
                    case 2:
                        CuentaEncontrada.Depositar();
                        break;
                }break;
            } while(true)  ;
        }
        static void ConsultarCuenta(List<Cuenta> listaDeCuentas)
        {
            Cuenta CuentaEncontrada = null;
            do
            {
                Console.WriteLine("Ingrese ID De la cuenta a extraer dinero: ");
                int IDretiro = 0;
                if (!int.TryParse(Console.ReadLine(), out IDretiro))
                {
                    Console.WriteLine("ERROR: No se puede ingresar ese tipo de dato.");
                    break;
                }
                if (IDretiro == 3)
                {
                    break;
                }
                
                foreach (Cuenta cuenta in listaDeCuentas)
                {
                    if (cuenta.NumeroDeCuenta == IDretiro)
                    {
                        CuentaEncontrada = cuenta;
                        Console.WriteLine("Cuenta encontrada!!");
                    }
                }
                if (CuentaEncontrada == null)
                {
                    Console.WriteLine("ERROR: Cuenta No encontrada");
                    break;
                }
                CuentaEncontrada.MostrarCuenta();
                break;
            } while (true);
        }
        static void MostrarTodasLasCuentas(List<Cuenta> listaDeCuentas)
        {
            foreach (Cuenta cuenta in listaDeCuentas)
            {
                cuenta.MostrarCuenta();
            }
        }
    }
    
}
