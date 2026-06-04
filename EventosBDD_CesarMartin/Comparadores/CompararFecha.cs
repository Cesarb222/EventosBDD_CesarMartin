using EventosBDD_CesarMartin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventosBDD_CesarMartin.Comparadores
{
    public class CompararFecha : IComparer<Evento>
    {
        public int Compare(Evento x, Evento y)
        {
            return x.Fecha.CompareTo(y.Fecha);
        }
    }
}
