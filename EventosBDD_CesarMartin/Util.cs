using EventosBDD_CesarMartin.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace EventosBDD_CesarMartin
{
    public class Util
    {
        public static Artista mapearArtista(DataRow datos)
        {
            if(datos!=null) return new Artista((int)datos["id"], (string) datos["nombre"],(string) datos["genero"]);
            else return null;
        }
        public static Escenario mapearEscenario(DataRow datos)
        {
            if (datos != null) return new Escenario((int)datos["id"], (string)datos["nombre"], (int)datos["capacidad"], (string)datos["ciudad"]);
            else return null;
        }
        
        public static Evento mapearEvento(DataRow datos,Escenario escenario,Artista artista)
        {
            if (datos != null) return new Evento((int)datos["id"], (string)datos["nombre"], (string)datos["imagen"],(DateTime)datos["fecha"], (string)datos["ciudad"],escenario,artista);
            else return null;
        }

        public static int escenarioId(string nombre, SqlConnection miConexion)
        {
            string sql = "SELECT * FROM ESCENARIO WHERE nombre = @nombre";
            SqlCommand sqlCommand = new SqlCommand(sql, miConexion);
            sqlCommand.Parameters.AddWithValue("@nombre", nombre);
            SqlDataAdapter misResultados = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            misResultados.Fill(dataTable);

            if (dataTable.Rows.Count > 0) return (int)dataTable.Rows[0]["id"];
            return 0;
        }

        public static int artistaId(string nombre, SqlConnection miConexion)
        {
            string sql = "SELECT * FROM ARTISTA WHERE nombre = @nombre";
            SqlCommand sqlCommand = new SqlCommand(sql, miConexion);
            sqlCommand.Parameters.AddWithValue("@nombre", nombre);
            SqlDataAdapter misResultados = new SqlDataAdapter(sqlCommand);
            DataTable dataTable = new DataTable();
            misResultados.Fill(dataTable);

            if (dataTable.Rows.Count > 0) return (int)dataTable.Rows[0]["id"];
            return 0;
        }
    }
}
