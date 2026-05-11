using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ColaPrioridad
    {
        Nodo frente = null;
        Nodo final = null;

        public void Encolar(Persona p)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = p;

            if (frente == null)
            {
                frente = nuevo;
            }
            else
            {
                //Con prioridades
                if (p.prio)
                {
                    if (!frente.dato.prio)
                    {
                        //si el dato del frente no tiene prioridad
                        nuevo.sig = frente;
                        frente = nuevo;
                    }
                    else
                    {
                        //sabiendo que la cola si tiene elementos con prioridad
                        Nodo temp = frente;
                        while (temp.sig.dato.prio)
                        {
                            temp = temp.sig;
                        }
                        //temp con el ultimo elemento con prioridad
                        nuevo.sig = temp.sig;
                        temp.sig = nuevo;
                    }
                }
                //Sin prioridades
                else
                {
                    final.sig = nuevo;
                    final = nuevo;
                }
            }
        }

        public Persona Desencolar()
        {
            Persona p = null;
            if (frente != null)
            {
                p = frente.dato;
                frente = frente.sig;
            }
            return p;

            /*try
            {
                Pedido p = frente.dato;
                frente = frente.sig;
                return p;
            }
            catch (Exception)
            {
                return null;
            }*/
        }

        public void MostrarCola()
        {
            Console.WriteLine("========FRENTE========");
            Nodo temp = frente;
            while (temp != null)
            {
                Console.WriteLine(temp.dato);
                temp = temp.sig;
            }
            Console.WriteLine("========FINAL========");
        }
    }
}
