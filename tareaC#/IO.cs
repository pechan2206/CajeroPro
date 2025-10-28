using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using cajeroLite;


namespace cajeroLite
{
    internal class IO
    {
        // ●	Un método que muestre mensajes informativos y de error en pantalla.
        public static void MostrarMensaje(string mensaje, bool esError = false)
        {
            if (esError)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR " + mensaje);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(mensaje);
            }
            Console.ResetColor();

        }

        // ●	Un método que capture texto o valores ingresados por el usuario y gestione reintentos ante entradas inválidas.
        public static string CapturarEntrada(string mensaje, Func<string, bool> validacion)
        {
            String entrada;
            do
            {
                Console.WriteLine(mensaje);
                entrada = Console.ReadLine();
                if (validacion(entrada))
                {
                    break;
                }
                else
                {
                    MostrarMensaje("Entrada invalida. Intenta Nuevamente", true);
                }
            } while (true);
            return entrada;


        }
        // ●	Un método que lea información confidencial (como el PIN) sin mostrar los caracteres en la consola.
        public static string LeerEntradaConfidencial()
        {
            String entrada = String.Empty;
            ConsoleKeyInfo tecla;


            do
            {
                tecla = Console.ReadKey(true);
                if(tecla.Key == ConsoleKey.Enter){
                    break;
                   
                }
                if (tecla.Key == ConsoleKey.Backspace)
                {
                    if (entrada.Length > 0)
                    {
                        entrada = entrada.Substring(0, entrada.Length - 1);
                    }
                }
                else
                {
                    entrada += tecla.KeyChar;
                    Console.Write("*");
                }
                

            } while (true);

            return entrada;
        }

        // ●	Un método que presente encabezados o títulos para secciones del programa.
        public static void MostrarEncabezado(string titulo)
        {
            Console.WriteLine("\n" + new string('-', 30));
            Console.WriteLine(titulo.ToUpper());
            Console.WriteLine(new string('-', 30) + "\n");
        }

        // ●	Un método que permita pausar la ejecución para que el usuario lea los resultados antes de continuar.
        public static void PausarEjecucion(string mensaje = "Presiona cualquier tecla para continuar...")
        {
            Console.WriteLine(mensaje);
            Console.ReadKey(true);
        }
    }
}