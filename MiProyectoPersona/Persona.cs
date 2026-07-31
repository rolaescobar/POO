namespace MiProyectoPersona;

public class Persona
{
    // Atributos públicos (+)
    public string Nombre { get; set; } = string.Empty;
    public int Edad { get; set; }

    // Método público (+)
    public void MostrarDatos()
    {
        Console.WriteLine($"Nombre: {Nombre}");
        Console.WriteLine($"Edad: {Edad}");
    }
}