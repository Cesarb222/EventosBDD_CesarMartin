using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventosBDD_CesarMartin.Models
{
    public class Escenario
    {
        private int id;
        private string nombre;
        private int capacidad;
        private string ciudad;

        public Escenario(int id, string nombre, int capacidad, string ciudad)
        {
            this.id = id;
            this.nombre = nombre;
            this.capacidad = capacidad;
            this.ciudad = ciudad;
        }

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public int Capacidad { get => capacidad; set => capacidad = value; }
        public string Ciudad { get => ciudad; set => ciudad = value; }
    }
}
