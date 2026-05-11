using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Persona p = new Persona();

            Persona p1 = new Persona();
            p1.nomb = "Nataly";
            p1.apell = "Solano";
            p1.edad = 19;
            p1.prio = false;

            Persona p2 = new Persona();
            p2.nomb = "Carlos";
            p2.apell = "Mendoza";
            p2.edad = 25;
            p2.prio = false;

            Persona p3 = new Persona();
            p3.nomb = "Lucía";
            p3.apell = "Ramírez";
            p3.edad = 32;
            p3.prio = true;

            Persona p4 = new Persona();
            p4.nomb = "Jorge";
            p4.apell = "Paredes";
            p4.edad = 41;
            p4.prio = false;

            Persona p5 = new Persona();
            p5.nomb = "Andrea";
            p5.apell = "Vega";
            p5.edad = 28;
            p5.prio = true;

            Persona p6 = new Persona();
            p6.nomb = "Luis";
            p6.apell = "Torres";
            p6.edad = 35;
            p6.prio = false;

            Persona p7 = new Persona();
            p7.nomb = "Camila";
            p7.apell = "Rojas";
            p7.edad = 22;
            p7.prio = true;

            Persona p8 = new Persona();
            p8.nomb = "Fernando";
            p8.apell = "Castillo";
            p8.edad = 30;
            p8.prio = false;

            Persona p9 = new Persona();
            p9.nomb = "Valeria";
            p9.apell = "Navarro";
            p9.edad = 27;
            p9.prio = true;

            Persona p10 = new Persona();
            p10.nomb = "Diego";
            p10.apell = "Salazar";
            p10.edad = 45;
            p10.prio = false;

            ColaPrioridad cp = new ColaPrioridad();
            Console.WriteLine("Persona por encolar...");
            cp.Encolar(p1);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Persona por encolar...");
            cp.Encolar(p2);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Persona por encolar...");
            cp.Encolar(p3);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Persona por encolar...");
            cp.Encolar(p4);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Persona por encolar...");
            cp.Encolar(p5);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Persona por encolar...");
            cp.Encolar(p6);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Persona por encolar...");
            cp.Encolar(p7);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Persona por encolar...");
            cp.Encolar(p8);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Persona por encolar...");
            cp.Encolar(p9);
            cp.MostrarCola();
            Console.ReadKey();

            Console.WriteLine("Persona por encolar...");
            cp.Encolar(p10);
            cp.MostrarCola();
            Console.ReadKey();
        }
    }
}
