using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prySimuladorCafeteria.Cafereria
{
    internal class Bebida
    {
        private string nombre;
        private string tamano;
        private float precio;
        private float des;
        //contructor vacio
        public Bebida()
        {
            nombre = "";
            tamano = "";
            precio = 0;
            des = 0;
        }
        //constructor con parametros
        public Bebida(string nombre, string tamano, float precio, float des)
        {
            this.nombre = nombre;
            this.tamano = tamano;
            this.precio = precio;
            this.des = des;
        }
        //metodo preparar
        public string Preparar()
        {
            return("Preparando un " + nombre + " tamaño " + tamano + "...");
        }
        //metodo descuento
        public float aplicarDescuento()
        {
            float descuento = precio * (des / 100);
            precio = precio - descuento;
            return precio;
        }
        //metodo descripcion
        public string MostrarDescripcion()
        {
            return("Esto es un " + nombre +
                              " de tamaño " + tamano +
                              " con un costo de $" + precio + "\n");
        }
    }
}
