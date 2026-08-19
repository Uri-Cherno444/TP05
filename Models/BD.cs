using Microsoft.Data.SqlClient;
using Dapper;
namespace Ej_Session;

public class BD{
    
private static string connectionString = @"Server=localhost;DataBase=BD;Integrated Security=true;TrustServerCertificate=true";
    public static int RegistrarUsuario(Usuarios u)
    {
        int Respuesta = 0;
        using(SqlConnection connection = new SqlConnection(connectionString)) {
        string query = "INSERT INTO Usuarios (Nombre,Apellido,Usuario,Contraseña,Tipo,contraseñaActual) VALUES (@uNombre, @uApellido, @uUsuario, @uContraseña, @uTipo, @uContraseñaActual)";
        Respuesta = connection.Execute(query, new { uNombre = u.Nombre, uApellido = u.Apellido, uUsuario = u.Usuario, uContraseña = u.Contraseña, uTipo = u.Tipo, uContraseñaActual = u.Contraseña });
        }
        return Respuesta;
    }

    public static Usuarios IniciarSesion(string usuario, string contraseña)

    {
        Usuarios usuarios;
        string query = "Select Usuario, Contraseña from Usuarios Where Usuario = @uUsuario and Contraseña = @uContraseña";
        
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            usuarios = connection.QueryFirstOrDefault<Usuarios>(query, new { uUsuario = usuario, uContraseña = contraseña });
        }
        return usuarios;
    }

    public static bool CambiarContraseña(string usuario, string contraseñaActual, string nuevaContraseña)
    {
        int filasAfectadas = 0;

        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            string query = "UPDATE Usuarios SET Contraseña = @nuevaContraseña WHERE Usuario = @uUsuario AND Contraseña = @uContraseñaActual";
            filasAfectadas = connection.Execute(query, new { uUsuario = usuario, uContraseñaActual = contraseñaActual, nuevaContraseña = nuevaContraseña });
        }

        return filasAfectadas > 0;
    }
}