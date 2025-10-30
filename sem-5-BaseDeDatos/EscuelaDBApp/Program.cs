using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        // Cambiá el nombre del servidor si usás otro motor o instancia
        string connectionString = "Data Source=.;Initial Catalog=EscuelaDB;Integrated Security=true;TrustServerCertificate=True;";

        using SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();

        string query = "SELECT Id, Nombre, Legajo, FechaIngreso FROM Alumnos";

        using SqlCommand command = new SqlCommand(query, connection);
        using SqlDataReader reader = command.ExecuteReader();

        Console.WriteLine("Listado de Alumnos:");
        while (reader.Read())
        {
            int id = reader.GetInt32(0);
            string nombre = reader.GetString(1);
            int legajo = reader.GetInt32(2);
            DateTime fecha = reader.GetDateTime(3);

            Console.WriteLine($"ID: {id}, Nombre: {nombre}, Legajo: {legajo}, Fecha: {fecha:dd/MM/yyyy}");
        }
    }
}
