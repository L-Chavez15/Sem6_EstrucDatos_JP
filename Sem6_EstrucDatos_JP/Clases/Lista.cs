using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Lista
    {
        public Nodo primero = null;
        public Nodo ultimo=null;
        public Nodo actual = null;

        public void IngrearVentana(string c)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = c;
            if (primero == null)
            {
                primero = nuevo;
                ultimo = primero;
                actual = primero;
            }
            else
            {
                ultimo.siguiente = nuevo;
                nuevo.anterior = ultimo;
                nuevo.siguiente = primero;
                primero.anterior = nuevo;
                ultimo = nuevo;
            }
        }
        public void Mostrar()
        {
            Nodo temp = primero;
            do
            {
                Console.WriteLine(temp.dato);
                temp=temp.siguiente;
            } while (temp!=primero);
        }
        public void MostrarActual()
        {
            Console.WriteLine(actual);
        }
        public void AvanzarPagina()
        {
            actual = actual.siguiente;
            Console.WriteLine(actual);
        }
        public void RegresarPagina()
        {
            actual = actual.anterior;
            Console.WriteLine(actual);
        }
        public void CerrarVentana()
        {
            if (primero == null)
            {
                Console.WriteLine("No hay ninguna ventana abierta");
                return;
            }
            if (actual == actual.siguiente)
            {
                //vaciar lista
                primero = null;
                ultimo = null;
            }
            Nodo temp = actual.siguiente;
            if (actual == primero)
            { 
                //no eliminamos, actualiza los datos
                primero = actual.siguiente;
            }
            if (actual==ultimo)
            {
                ultimo = actual.anterior;
            }
            actual.anterior.siguiente = actual.siguiente;
            actual.siguiente.anterior = actual.anterior;
            temp= temp.siguiente;

        }
    }
}
