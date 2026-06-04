using System;
using System.Collections.Generic;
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
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using EventosBDD_CesarMartin.Models;
using System.Collections.ObjectModel;
using EventosBDD_CesarMartin.Comparadores;
using EventosBDD_CesarMartin.Ventanas;
namespace EventosBDD_CesarMartin
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        SqlConnection miConexion;
        ObservableCollection<Evento> listaEventos = new ObservableCollection<Evento>();
        Boolean borrarFiltros = false;

        public MainWindow()
        {
            InitializeComponent();
            string cadenaConexion = ConfigurationManager.ConnectionStrings["EventosBDD_CesarMartin.Properties.Settings.EventosBDDConnectionString"].ConnectionString;
            miConexion = new SqlConnection(cadenaConexion);
            CargarDatosInicio();
            
        }

        public void CargarDatosInicio()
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
            SqlCommand sqlCommand = new SqlCommand(sql,miConexion);
            SqlDataAdapter misResultados = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();

            misResultados.Fill(dataTable);

            foreach (DataRow row in dataTable.Rows) {
                Artista artista = new Artista((int)row["idArtista"], (string)row["artistaNombre"], (string)row["artistaGenero"]);

                Escenario escenario = new Escenario((int)row["escenarioId"], (string)row["escenarioNombre"], (int)row["escenarioCapacidad"], (string)row["escenarioCiudad"]);

                Evento evento = new Evento((int)row["eventoId"], (string)row["eventoNombre"], (string)row["eventoImg"], (DateTime)row["fechaE"], (string)row["escenarioCiudad"], escenario, artista);

                listaEventos.Add(evento);
            }

            

            lvInicio.ItemsSource = listaEventos;

            sql = "SELECT DISTINCT ciudad FROM EVENTO ";
          
            cbCiudades.Items.Clear();
            sqlCommand = new SqlCommand(sql, miConexion);
            misResultados = new SqlDataAdapter(sqlCommand);
            dataTable = new DataTable();
            misResultados.Fill(dataTable);
          
            foreach (DataRow row in dataTable.Rows)
            {
                cbCiudades.Items.Add((string)row["ciudad"]);
            }
        }

       
        

        private void administrar_Click(object sender, RoutedEventArgs e)
        {
            Administrar ventanaAdministrar = new Administrar(miConexion);
            ventanaAdministrar.ShowDialog();
            listaEventos.Clear();
            CargarDatosInicio();
        }


        private void ciudades_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbCiudades.SelectedItem == null) return;
            borrarFiltros = true;
            string valor = cbCiudades.SelectedValue.ToString();
            string sql = "SELECT * FROM EVENTO WHERE ciudad = @ciudadEvento";
            SqlCommand sqlCommand = new SqlCommand(sql, miConexion);
            sqlCommand.Parameters.AddWithValue("@ciudadEvento", valor);
            SqlDataAdapter misResultados = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();

            misResultados.Fill(dataTable);
            listaEventos.Clear();
            foreach (DataRow row in dataTable.Rows)
            {
                sql = "SELECT * FROM ARTISTA WHERE id = @idArtista";
                sqlCommand = new SqlCommand(sql, miConexion);
                sqlCommand.Parameters.AddWithValue("@idArtista", (int)row["artista"]);
                misResultados = new SqlDataAdapter(sqlCommand);
                DataTable dataTable2 = new DataTable();
                misResultados.Fill(dataTable2);
                Artista artista = Util.mapearArtista(dataTable2.Rows[0]);


                sql = "SELECT * FROM ESCENARIO WHERE id = @idEscenario";
                sqlCommand.Parameters.Clear();
                sqlCommand = new SqlCommand(sql, miConexion);
                sqlCommand.Parameters.AddWithValue("@idEscenario", (int)row["escenario"]);
                misResultados = new SqlDataAdapter(sqlCommand);
                dataTable2 = new DataTable();
                misResultados.Fill(dataTable2);
                Escenario escenario = Util.mapearEscenario(dataTable2.Rows[0]);

                Evento evento = Util.mapearEvento(row, escenario, artista);
                listaEventos.Add(evento);
            }
            lvInicio.ItemsSource = listaEventos;

            if (borrarFiltros) btBorrarFiltros.Visibility = Visibility.Visible;
        }

        private void btBorrarFiltros_Click(object sender, RoutedEventArgs e)
        {
            btBorrarFiltros.Visibility = Visibility.Hidden;
            borrarFiltros = false;
            cbCiudades.SelectedItem = null;
            if(cbfecha.IsChecked == true) cbfecha.IsChecked = false;
            cbCiudades.Items.Clear();
            listaEventos.Clear();
            CargarDatosInicio();
        }


        private void cbfecha_Checked(object sender, RoutedEventArgs e)
        {
            borrarFiltros = true;
            if (borrarFiltros) btBorrarFiltros.Visibility = Visibility.Visible;
            List<Evento> eventos = new List<Evento>();
            foreach (Evento evento in listaEventos)
            {
                eventos.Add(evento);
            }
            if (cbfecha.IsChecked == true)
            {
                eventos.Sort(new CompararFecha());
                lvInicio.ItemsSource= eventos;
            }
            else
            {
                lvInicio.ItemsSource = eventos;
            }
        }

       
    }
}
