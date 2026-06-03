using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaDeClases
{
    public class Vehiculo
    {
        public string marca { get; set; }
        public Vehiculo (string marca)
        {
           marca = marca;
               
        }
        
        public class Auto : Vehiculo
        {
            public int Puertas { get; set; }
            public Auto(string marca, int puertas) : base(marca)
            {
                Puertas = puertas;
            }
        }
    }
}
