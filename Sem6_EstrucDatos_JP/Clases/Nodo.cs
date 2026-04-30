using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Nodo
    {
        public string dato;
        public Nodo siguiente;
        public Nodo anterior;

        public Nodo()
        {
            siguiente = this;
            anterior= this;
        }

        public override string ToString()
        {
            return $"ventana acual:{dato}";
        }
    }
}
