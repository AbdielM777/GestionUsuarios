using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUsuarios
{
    internal class Administrador:Usuario
    {
        public void AsignarDatos(string nombre, string rol)
        {

         base.nombre = (nombre);
         base.rol = (rol);

        }

        public void IniciarSesion()
        {
            base.IniciarSesion();
            MessageBox.Show("El admin ya entro papu");

        }

        public void MostrarAdmin()
        {
            base.MostrarDatos();
            MessageBox.Show("El admin esta aqui bro");

        }













    }
}
