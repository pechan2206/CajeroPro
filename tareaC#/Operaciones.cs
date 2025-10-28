using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace cajeroLite
{
    internal class Operaciones
    {

        public static bool Deposito(string usuario, decimal monto)
        {
            if (Utilidades.ValidarMonto(monto))
            {
                Data.Depositar(usuario, monto);
            }
                

            return false;
        }

        //Un método que intente realizar un retiro, validando previamente que haya fondos suficientes

        public static bool Retiro(string usuario, decimal monto)
        {

            string mensaje;
            bool error;

            if (!Utilidades.ValidarMonto(monto)) {
                    IO.MostrarMensaje("Error en el retiro", true);
                    return false;
            }

            if (Data.GetSaldoUser(usuario) <= 0m) {

                mensaje = "No es posible hacer retiro, fondos insuficientes";
                error = true;
                IO.MostrarMensaje(mensaje, error);

                return false;

            }

            if (monto > Data.GetSaldoUser(usuario)) {

                mensaje = $"El monto es mayor al saldo, saldo acutal {Data.GetSaldoUser(usuario)}";
                error = true;

                IO.MostrarMensaje(mensaje, error);
                return false;

            }


            Data.Retirar(usuario,monto);
            Console.WriteLine($"Retiro realizado con exito!");
            return true;
        }

        //Un método que consulte y devuelva el saldo disponible del usuario
        public static void ConsultarSaldo(string usuario)
        {
            CultureInfo culture = new CultureInfo("es-CO");
            Console.WriteLine(Data.GetSaldoUser(usuario).ToString("C0",culture));
        }
      

    }


}
