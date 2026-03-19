using Microsoft.Data.SqlClient;
using System.IO;
using System.Text;
using System.Threading.Tasks;

public class MigradorSql
{
string connectionString = "Server=LIZETH;Database=LabDatos;Trusted_Connection=True;TrustServerCertificate=True;";  
    
    
    public MigradorSql(string conn)
    {
        connectionString = conn;
    }

    public async Task Migrar()
    {
        string archivo = "datos_ciudadanos.dat";

        if (!File.Exists(archivo)) return;

        using (FileStream fs = new FileStream(archivo, FileMode.Open, FileAccess.Read))
        {
            using (BinaryReader reader = new BinaryReader(fs, Encoding.UTF8))
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();

                    while (fs.Position + Ciudadano.Size <= fs.Length)
                    {
                        int id = reader.ReadInt32();
                        string nombre = new string(reader.ReadChars(50)).Trim();
                        int edad = reader.ReadInt32();

                        string query = @"IF NOT EXISTS (SELECT 1 FROM Ciudadanos WHERE Id=@Id)
                                         INSERT INTO Ciudadanos (Id, Nombre, Edad)
                                         VALUES (@Id, @Nombre, @Edad)";

                        using (SqlCommand cmd = new SqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@Id", id);
                            cmd.Parameters.AddWithValue("@Nombre", nombre);
                            cmd.Parameters.AddWithValue("@Edad", edad);

                            await cmd.ExecuteNonQueryAsync();
                        }
                    }
                }
            }
        }
    }
}

