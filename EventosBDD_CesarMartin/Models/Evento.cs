using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventosBDD_CesarMartin.Models
{
    public class Evento
    {
        private int id;
        private string nombre;
        private string imagen;
        private DateTime fecha;
        private string ciudad;
        private Escenario escenario;
        private Artista artista;

        public Evento(int id, string nombre, string imagen, DateTime fecha, string ciudad,Escenario escenario, Artista artista)
        {
            this.id = id;
            this.nombre = nombre;
            this.imagen = imagen;
            this.fecha = fecha;
            this.escenario = escenario;
            this.artista = artista;
            this.ciudad = ciudad;
        }

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Imagen { get => imagen; set => imagen = value; }
        public DateTime Fecha { get => fecha; set => fecha = value; }
        public Escenario Escenario { get => escenario; set => escenario = value; }
        public Artista Artista { get => artista; set => artista = value; }
        public string Ciudad { get => ciudad; set => ciudad = value; }
    }
}
