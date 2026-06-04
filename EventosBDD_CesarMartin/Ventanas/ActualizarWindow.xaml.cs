using EventosBDD_CesarMartin.Models;
using EventosBDD_CesarMartin.Paginas;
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
using System.Windows.Shapes;

namespace EventosBDD_CesarMartin.Ventanas
{
    /// <summary>
    /// Lógica de interacción para ActualizarWindow.xaml
    /// </summary>
    public partial class ActualizarWindow : Window
    {
        SqlConnection miConexion;
        int idEvento = 0;
        public ActualizarWindow(Evento evento,SqlConnection conexion)
        {
            InitializeComponent();
            miConexion = conexion;
            cargarDatos(evento);
            idEvento = evento.Id;
        }
        public void cargarDatos(Evento evento)
        {
            txInfo.Text = $"Actualiza {evento.Nombre} de {evento.Artista.Nombre}";

            string sql = "SELECT * FROM ESCENARIO";
            SqlCommand sqlCommand = new SqlCommand(sql, miConexion);
            SqlDataAdapter misResultados = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            misResultados.Fill(dataTable);

            foreach (DataRow row in dataTable.Rows)
            {
                cbEscenario.Items.Add((string)row["nombre"]);
            }
            if (cbEscenario.Items.Contains(evento.Escenario.Nombre))
            {
                cbEscenario.SelectedItem = evento.Escenario.Nombre;
            }
        }

        private void cbEscenario_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string sql = "SELECT * FROM ESCENARIO WHERE nombre = @nombre";
            SqlCommand sqlCommand = new SqlCommand(sql,miConexion);
            sqlCommand.Parameters.AddWithValue("@nombre", cbEscenario.SelectedValue);
            SqlDataAdapter misResultados = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            misResultados.Fill(dataTable);

            tbCiudad.Text = dataTable.Rows[0]["ciudad"].ToString();
        }

        private void btUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (cbEscenario.SelectedValue != null && tbNombre.Text != null && dpFecha.SelectedDate != null)
            {
                var decision = MessageBox.Show("Estas seguro de que quieres actualizar este evento?","Alerta Actualizacion",MessageBoxButton.YesNo,MessageBoxImage.Warning);
                if (decision == MessageBoxResult.Yes)
                {
                    int idEscenario = Util.escenarioId(cbEscenario.SelectedValue.ToString(),miConexion);
                  
                    string sql = "UPDATE Evento set nombre = @nombre,fecha = @fecha, escenario = @escenario,ciudad = @ciudad   WHERE id = @id";
                    SqlCommand sqlCommand = new SqlCommand( sql,miConexion);
                    sqlCommand.Parameters.AddWithValue("@id",idEvento);
                    sqlCommand.Parameters.AddWithValue("@nombre",tbNombre.Text);
                    sqlCommand.Parameters.AddWithValue("@fecha",dpFecha.SelectedDate);
                    sqlCommand.Parameters.AddWithValue("@escenario",idEscenario);
                    sqlCommand.Parameters.AddWithValue("@ciudad", tbCiudad.Text);

                    try
                    {
                        miConexion.Open();
                        sqlCommand.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    finally { miConexion.Close(); }

                    MessageBox.Show("Evento actualizado Correctamente", "Evento actualizado", MessageBoxButton.OK, MessageBoxImage.Asterisk);
                    this.Close();
                }
               
            }

        }

        
    }
}
