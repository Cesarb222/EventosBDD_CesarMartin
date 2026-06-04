using System;
using System.Collections.Generic;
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
using EventosBDD_CesarMartin.Paginas;

namespace EventosBDD_CesarMartin.Ventanas
{
    /// <summary>
    /// Lógica de interacción para Administrar.xaml
    /// </summary>
    public partial class Administrar : Window
    {
        SqlConnection miConexion;
        public Administrar(SqlConnection conexion)
        {
            InitializeComponent();
            miConexion = conexion;
            frPagina.NavigationService.Navigate(new Insertar(miConexion));
        }

        private void btInsertar_Click(object sender, RoutedEventArgs e)
        {
            frPagina.NavigationService.Navigate(new Insertar(miConexion));
        }

        private void btBorrar_Click(object sender, RoutedEventArgs e)
        {
            frPagina.NavigationService.Navigate(new Eliminar(miConexion));
        }

        private void btActualizar_Click(object sender, RoutedEventArgs e)
        {
            frPagina.NavigationService.Navigate(new Actualizar(miConexion));
        }

        private void btAtras_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btBuscar_Click(object sender, RoutedEventArgs e)
        {
            frPagina.NavigationService.Navigate(new Buscador(miConexion));
        }
    }
}
