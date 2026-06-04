using EventosBDD_CesarMartin.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EventosBDD_CesarMartin.Paginas
{
    /// <summary>
    /// Lógica de interacción para Buscador.xaml
    /// </summary>
    public partial class Buscador : Page
    {
        SqlConnection miConexion;
        ObservableCollection<Evento> listaEventos = new ObservableCollection<Evento>();
        public Buscador(SqlConnection conexion)
        {
            InitializeComponent();
            miConexion = conexion;
            CargarDatos();
        }

        private void tbBuscador_TextChanged(object sender, TextChangedEventArgs e)
        {
            List<Evento> busqueda = new List<Evento>();
            lvBuscar.ItemsSource = null;
            if (listaEventos.Count > 0) 
            {
                foreach(Evento evento in listaEventos)
                {
                    if(evento.Nombre.StartsWith(tbBuscador.Text)) busqueda.Add(evento);

                    if (evento.Artista.Nombre.StartsWith(tbBuscador.Text)) busqueda.Add(evento);

                    if (evento.Ciudad.StartsWith(tbBuscador.Text)) busqueda.Add(evento);

                  
                }
            }

            if (busqueda.Count > 0)
            {
                lvBuscar.Visibility = Visibility.Visible;
                lvBuscar.ItemsSource = busqueda;
            }

            if (tbBuscador.Text.Equals(""))
            {
                lvBuscar.ItemsSource = null;
                lvBuscar.Visibility = Visibility.Hidden;
            }
        }

        private void CargarDatos()
        {
            string sql = @"SELECT 
	                    e.artista AS idArtista,
	                    e.escenario AS escenarioId,
	                    e.Id AS eventoId,
	                    e.imagen AS eventoImg,
	                    e.nombre AS eventoNombre,
	                    e.fecha AS fechaE,
	                    es.Id AS escenarioId,
	                    es.ciudad AS escenarioCiudad,
	                    es.capacidad AS escenarioCapacidad,
	                    es.nombre AS escenarioNombre,
	                    a.nombre AS artistaNombre,
	                    a.genero AS artistaGenero
	                    FROM evento e
                        LEFT JOIN escenario es
	                        on e.escenario = es.Id
                        LEFT JOIN  artista a
	                        on e.artista = a.Id";
            SqlCommand sqlCommand = new SqlCommand(sql, miConexion);
            SqlDataAdapter misResultados = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();

            misResultados.Fill(dataTable);

            foreach (DataRow row in dataTable.Rows)
            {
                Artista artista = new Artista((int)row["idArtista"], (string)row["artistaNombre"], (string)row["artistaGenero"]);

                Escenario escenario = new Escenario((int)row["escenarioId"], (string)row["escenarioNombre"], (int)row["escenarioCapacidad"], (string)row["escenarioCiudad"]);

                Evento evento = new Evento((int)row["eventoId"], (string)row["eventoNombre"], (string)row["eventoImg"], (DateTime)row["fechaE"], (string)row["escenarioCiudad"], escenario, artista);

                listaEventos.Add(evento);
            }
        }
        private void lvBuscador_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
