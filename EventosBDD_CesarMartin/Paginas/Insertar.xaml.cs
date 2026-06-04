using System;
using System.Collections.Generic;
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
    /// Lógica de interacción para Insertar.xaml
    /// </summary>
    public partial class Insertar : Page
    {
        SqlConnection miConexion;
        public Insertar(SqlConnection Conexion)
        {
            InitializeComponent();
            miConexion = Conexion;
            Cargar();
        }

        public void Cargar()
        {
            string sql = "SELECT * FROM EVENTO";
            SqlCommand sqlCommand = new SqlCommand(sql,miConexion);
            SqlDataAdapter misResultados = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            misResultados.Fill(dataTable);

            txInfo.Text = $"Hay {dataTable.Rows.Count} eventos registrados";

            sql = "SELECT * FROM ESCENARIO";
            sqlCommand = new SqlCommand(sql, miConexion);
            misResultados = new SqlDataAdapter(sqlCommand);
            dataTable = new DataTable();
            misResultados.Fill(dataTable);

            foreach (DataRow row in dataTable.Rows)
            {
                cbEscenario.Items.Add((string)row["nombre"]);
            }

            sql = "SELECT * FROM ARTISTA";
            sqlCommand = new SqlCommand(sql, miConexion);
            misResultados = new SqlDataAdapter(sqlCommand);
            dataTable = new DataTable();
            misResultados.Fill(dataTable);

            foreach (DataRow row in dataTable.Rows)
            {
                cbArtista.Items.Add((string)row["nombre"]);
            }

        }

        private void cbEscenario_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string valor = cbEscenario.SelectedItem.ToString();
            string sql = "SELECT * FROM ESCENARIO WHERE nombre = @nombreEscenario";
            SqlCommand sqlCommand = new SqlCommand(sql, miConexion);
            sqlCommand.Parameters.AddWithValue("@nombreEscenario",valor);
            SqlDataAdapter misResultados = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            misResultados.Fill(dataTable);

            tbCiudad.Text = (string)dataTable.Rows[0]["ciudad"];

           

        }


        private void btInsertar2_Click(object sender, RoutedEventArgs e)
        {
            if (cbArtista.SelectedItem !=null && cbEscenario.SelectedItem != null && tbNombre!=null && tbCiudad !=null)
            { 

                int idArtista = Util.artistaId(cbArtista.SelectedValue.ToString(),miConexion);
                int idEscenario = Util.escenarioId(cbEscenario.SelectedValue.ToString(),miConexion);

                try
                {
                    miConexion.Open();
                    string sql = "INSERT INTO EVENTO (nombre,imagen,escenario,fecha,artista,ciudad) values (@n,@i,@e,@f,@a,@c)";
                    SqlCommand sqlCommand = new SqlCommand(sql, miConexion);
                    sqlCommand.Parameters.AddWithValue("@n", tbNombre.Text);
                    sqlCommand.Parameters.AddWithValue("@i", "prueba.png");
                    sqlCommand.Parameters.AddWithValue("@e", idEscenario);
                    sqlCommand.Parameters.AddWithValue("@f", dpFecha.SelectedDate.Value);
                    sqlCommand.Parameters.AddWithValue("@a", idArtista);
                    sqlCommand.Parameters.AddWithValue("@c", tbCiudad.Text);


                    sqlCommand.ExecuteNonQuery();

                    MessageBox.Show("Evento creado con exito","Evento creado",MessageBoxButton.OK, MessageBoxImage.Information );
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    miConexion.Close();
                }
            }
            
        }

        
    }
}
