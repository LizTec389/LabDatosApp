using System.IO;
using System.Text;

internal class GestorArchivos
{
    private readonly string path = "datos_ciudadanos.dat";

    public void GuardarCiudadano(Ciudadano c, int posicion)
    {
        using (FileStream fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.Write))
        {
            long offset = posicion * Ciudadano.Size;
            fs.Seek(offset, SeekOrigin.Begin);

            using (BinaryWriter writer = new BinaryWriter(fs, Encoding.UTF8, true))
            {
                writer.Write(c.Id);
                writer.Write(c.Nombre.PadRight(50).ToCharArray());
                writer.Write(c.Edad);
            }
        }
    }

    public Ciudadano? LeerCiudadano(int posicion)
    {
        if (!File.Exists(path)) return null;

        using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
        {
            long offset = posicion * Ciudadano.Size;

            if (offset >= fs.Length) return null;

            fs.Seek(offset, SeekOrigin.Begin);

            using (BinaryReader reader = new BinaryReader(fs, Encoding.UTF8, true))
            {
                Ciudadano c = new Ciudadano();
                c.Id = reader.ReadInt32();
                c.Nombre = new string(reader.ReadChars(50)).Trim();
                c.Edad = reader.ReadInt32();

                return c;
            }
        }
    }
}



