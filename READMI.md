# Programacion Orientado a Objetos con Csharp

### Como crear un proyecto en c# en consola
```bash
dotnet new console
```
### estructura de clase en c#
```csharp
public class Gato : IMascota
{
    public string? Nombre { get; set; }
    public int Edad { get; set; }
    public Gato(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }
    public void HacerSonido()
    {
        Console.WriteLine($"Mi gato se llama {Nombre}. Edad: {Edad} ");
        Console.WriteLine("Miau");
    }
}