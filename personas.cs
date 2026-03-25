using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4
{

    public class Persona
    {
        // "private" significa que nadie de afuera puede tocar este dato directamente
        // Solo la propia clase puede usarlo internamente
        // Esto es ENCAPSULAMIENTO
        private string nombre;

        // Esta es una PROPIEDAD. Es como una puerta controlada para leer o escribir el nombre
        // "get" permite leer el nombre desde afuera
        // "set" permite escribir el nombre desde afuera
        // Así controlamos cómo se accede al dato
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        // Este es el CONSTRUCTOR. Se ejecuta cuando creamos un objeto de tipo Persona
        // Recibe el nombre como parámetro y lo guarda en el atributo privado
        public Persona(string nombre)
        {
            this.nombre = nombre;
            // "this.nombre" se refiere al atributo de la clase
            // "nombre" sin this se refiere al parámetro que llegó
        }
    }
}
