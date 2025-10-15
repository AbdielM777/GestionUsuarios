using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUsuarios
{
    internal class Usuario
    {
        protected string nombre;
        protected string rol;

     public void IniciarSesion()
        {
            MessageBox.Show("Inicio de sesión para el usuario: " + nombre);
        }

     public void MostrarDatos()
        {
            MessageBox.Show("Nombre: " + nombre);
            MessageBox.Show("Rol: " + rol);
        }












}
}
