

using System.Runtime.InteropServices;

public struct Ciudadano
{
    public int Id;

    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 50)]
    public string Nombre;

    public int Edad;

    public static int Size => Marshal.SizeOf<Ciudadano>();
}