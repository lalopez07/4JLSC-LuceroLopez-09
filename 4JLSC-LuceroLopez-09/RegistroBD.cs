using MySql.Data.MySqlClient;


namespace RegistroBDsp
{
    public class RegistroBD
    {
        private readonly string conexionstring = "Server=127.0.0.1;Port=3306;Database=Tabla_Registro2;User ID=root;Password=1234;SslMode=none;AllowPublicKeyRetrieval=True;";
        public RegistroBD(string connectionstring)
        {
            conexionstring = connectionstring;
        }

        public void InsertarRegistro(string nombre, string apellidos, int edad, decimal estatura, string telefono, string genero)
        {
            const string sql = @"
            INSERT INTO registro (Nombre, Apellidos, Edad, Estatura, Telefono, Genero)
            VALUES (@Nombre, @Apellidos, @Edad, @Estatura, @Telefono, @Genero);";
            using (var connection = new MySqlConnection(conexionstring))
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Nombre", nombre);
                cmd.Parameters.AddWithValue("@Apellidos", apellidos);
                cmd.Parameters.AddWithValue("@Edad", edad);
                cmd.Parameters.AddWithValue("@Estatura", estatura);
                cmd.Parameters.AddWithValue("@Telefono", telefono);
                cmd.Parameters.AddWithValue("@Genero", genero);
                connection.Open();
                cmd.ExecuteNonQuery();

            }

        }
    }
}