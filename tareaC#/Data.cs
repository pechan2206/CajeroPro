using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace cajeroLite
{
    internal class Data
    {
        public static string[] Usuarios = { "1001", "2002" };
        public static string[] Pines = { "1234", "5678" };
        public static decimal[] Saldos = { 500000m, 1200000m };

        


        //Un método que determine si un usuario existe dentro del sistema.
        public static bool ValidarExistenteUser(string usuario)
        {
            string mensaje;
            bool error;
            if (Usuarios.Contains(usuario)) 
            {
                mensaje = "El usuario existe";
                IO.MostrarMensaje(mensaje);
                return true;
            }

            mensaje = "El usuario no existe";
            error = true;
            IO.MostrarMensaje(mensaje, error);
            return false;   
        }
        //----------------------------------------------------------------
        //Un método que verifique si el PIN ingresado corresponde al usuario.
        public static bool ValidarUserPin(string usuario, string pin)
        {

            string mensaje;
            bool error;

            if (Pines[Index(usuario)] == pin)
            {
                mensaje ="BIENVENIDO AL MENU DIGITAL CAJEROLITE";
                IO.MostrarMensaje(mensaje);
                return true;
            }
            ;
            mensaje = "USUARIO O CONTRASEÑA INCORRECTO";
            error = true;
            IO.MostrarMensaje(mensaje, error);
            return false;
        }
        //----------------------------------------------------------------
        //Un método que permita conocer el saldo actual del usuario.
        public static decimal GetSaldoUser(string usuario)
        {
            
            if (Usuarios[Index(usuario)] == usuario)
            {
                
                return Saldos[Index(usuario)];
            }

            return 0m;
        }
           

        public static decimal Depositar(string usuario, decimal monto)
        {

            string mensaje = "DEPOSITO EXITOSO";
            IO.MostrarMensaje(mensaje);
            return Saldos[Index(usuario)] += monto;

        }

        public static decimal Retirar(string usuario, decimal monto)
        {
            return Saldos[Index(usuario)] -= monto;
        }



        public static int Index(String usuario)
        {
            return Array.IndexOf(Usuarios, usuario);
        }
    } 
}

