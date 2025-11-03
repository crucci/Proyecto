using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace TiendaGM
{
    internal class Conexion
    {
            public static MySqlConnection conexion()
            {
                string servidor = "localhost";
                string bd = "bufete_abogados";
                string usuario = "root";
                string password = "Obed21";
                //se crea la cadena conexion con los datos anteriormente guardados
                string cadenaConexion = "Database=" + bd + ";Data Source=" + servidor + ";User Id=" + usuario + ";Password=" + password + "";

                try //se intenta la coneccion
                {
                    MySqlConnection conexionBD = new MySqlConnection(cadenaConexion);

                    return conexionBD;
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine("Error: " + ex.Message); //en caso de que no se conecte a mysql da este mensaje
                    return null;
                }
            }
        }
    }

