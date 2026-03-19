using System.IO;
using System.Text;

public class GestorIndice
{
    private readonly string path = "datos_ciudadanos.idx";

    public void GuardarIndice(int id, int posicion)
    {
        using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write))
        {
            using (BinaryWriter writer = new BinaryWriter(fs, Encoding.UTF8))
            {
                writer.Write(id);
                writer.Write(posicion);
            }
        }
    }

    public int? BuscarPosicion(int id)
    {
        if (!File.Exists(path)) return null;

        using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
        {
            using (BinaryReader reader = new BinaryReader(fs, Encoding.UTF8))
            {
                while (fs.Position < fs.Length)
                {
                    int idLeido = reader.ReadInt32();
                    int pos = reader.ReadInt32();

                    if (idLeido == id)
                        return pos;
                }
            }
        }

        return null;
    }
}