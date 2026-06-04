using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventosBDD_CesarMartin.Models
{
    public class Artista
    {
        private int id;
        private string nombre;
        private string genero;

        public Artista(int id, string nombre, string genero)
        {
            this.id = id;
            this.nombre = nombre;
            this.genero = genero;
        }

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Genero { get => genero; set => genero = value; }


    }
}
