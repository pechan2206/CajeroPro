using System;
using cajeroLite;

namespace cajeroLite
{
    internal class App
    {
        private static string user;
        private static string pin;

        static void Main(string[] args)
        {
            InicioSesion();
            Opciones();
        }

        public static void InicioSesion()
        {
            int intentos = 0;

            Console.WriteLine("=====================================");
            Console.WriteLine("BIENVENIDO AL CAJEROLITEAPP CONSOLE");
            Console.WriteLine("=====================================");

            Console.WriteLine("INGRESA TU USUARIO:");
            user = Console.ReadLine();

            while ((string.IsNullOrWhiteSpace(user) || !Data.ValidarExistenteUser(user)) && intentos < 3)
            {
                IO.MostrarMensaje("Usuario no válido. Inténtelo nuevamente:", true);
                user = Console.ReadLine();
                intentos++;

                if (intentos == 3)
                {
                    IO.MostrarMensaje("Excedió el número de intentos. Inténtelo más tarde.", true);
                    Environment.Exit(0);
                }
            }

            Console.WriteLine("INGRESA TU PIN:");
            pin = IO.LeerEntradaConfidencial();
            intentos = 0;

            while ((string.IsNullOrWhiteSpace(pin) || !Data.ValidarUserPin(user, pin)) && intentos < 3)
            {
                IO.MostrarMensaje("PIN incorrecto. Inténtelo nuevamente:", true);
                pin = IO.LeerEntradaConfidencial();
                intentos++;

                if (intentos == 3)
                {
                    IO.MostrarMensaje("Excedió el número de intentos. Inténtelo más tarde.", true);
                    Environment.Exit(0);
                }
            }

            IO.MostrarEncabezado("INGRESO EXITOSO AL MENÚ CAJEROLITEAPP");
        }

        public static void Opciones()
        {
            bool salir = false;

            while (!salir)
            {
                IO.MostrarEncabezado(
                    "---- SELECCIONE UNA OPCIÓN ----\n" +
                    "1 - CONSULTAR SU SALDO ACTUAL\n" +
                    "2 - RETIRAR SALDO DE SU CUENTA\n" +
                    "3 - INGRESAR SALDO A SU CUENTA\n" +
                    "4 - SALIR DEL PROGRAMA"
                );

                string opcion = Console.ReadLine();

                while (!Utilidades.ValidarOpcion(opcion))
                {
                    IO.MostrarMensaje("Opción inválida, inténtelo nuevamente:", true);
                    opcion = Console.ReadLine();
                }

                switch (opcion)
                {
                    case "1":
                        Operaciones.ConsultarSaldo(user);
                        Utilidades.Pausar();
                        break;

                    case "2":
                        Console.WriteLine("INGRESE EL MONTO A RETIRAR:");
                        if (decimal.TryParse(Console.ReadLine(), out decimal montoRetiro))
                        {
                            Operaciones.Retiro(user, montoRetiro);
                        }
                        else
                        {
                            IO.MostrarMensaje("Monto inválido. Inténtelo nuevamente.", true);
                        }
                        Utilidades.Pausar();
                        break;

                    case "3":
                        Console.WriteLine("INGRESE EL MONTO A DEPOSITAR:");
                        if (decimal.TryParse(Console.ReadLine(), out decimal montoDeposito))
                        {
                            Operaciones.Deposito(user, montoDeposito);
                        }
                        else
                        {
                            IO.MostrarMensaje("Monto inválido. Inténtelo nuevamente.", true);
                        }
                        Utilidades.Pausar();
                        break;

                    case "4":
                        Console.WriteLine("¡Has salido exitosamente de la app CAJEROLITEAPP!");
                        salir = true;
                        break;

                    default:
                        IO.MostrarMensaje("¡INGRESE UNA OPCIÓN VÁLIDA!", true);
                        break;
                }
            }
        }
    }
}
