using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Persona
    {
        public string nomb;
        public string apell;
        public int edad;
        public bool prio;

        public override string ToString()
        {
            return $"Nombre: {nomb} \n" +
                   $"Apellidos: {apell} \n" +
                   $"Edad: {edad} \n" +
                   $"Prioridad {prio}";
        }
    }
}
