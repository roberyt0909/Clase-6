// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");


using System.Runtime.Versioning;

public class Coche
{
    public string Marca { get; set; }
    public int Velocidad { get; set; }
    // crear el constructor
    public Coche(string marca, int velocidad)
    {
        Marca = marca;
        Velocidad = velocidad;
    }
    // metodos
    public void Acelerar(int incremento)
    {
        Velocidad += incremento;
        Console.WriteLine($"Coche {Marca} acelera a: {Velocidad} km/h ");
    }

}

// clase principal

class Program
{

    static void Main(string[] args)
    {
        Coche coche1 = new Coche("Toyota", 30);
        coche1.Acelerar(20);

        Coche coche2 = new Coche("Ford", 40);
        coche2.Acelerar(40);

        Coche1 cochenuevo = new Coche1();
        cochenuevo.Acelerar(30);

        Vehiculo vehiculo1 = new Vehiculo();
        vehiculo1.Arrancar();

        Coche2 segundocoche = new Coche2();
        segundocoche.Acelerar();

        Vehiculo1 vehiculo2 = new Coche3();
        vehiculo2.SonarClaxon();

        Vehiculo1 vehiculo3 = new Vehiculo1();
        vehiculo3.SonarClaxon();

        Perro perro1 = new Perro("Tobi", 3);
        perro1.HacerSonido();

         Gato gato1 = new Gato("Pelusa", 1);
        gato1.HacerSonido();




    }
}

// Encapsulamiento
public class Coche1
{
    private int _velocidad;
    public int Velocidad
    {
        get { return _velocidad; }
        set
        {
            if (value >= 0)
                _velocidad = value;
            else
                Console.WriteLine("Velocidad no puede ser negativo");
        }
    }
    public void Acelerar(int incremento)
    {
        Velocidad += incremento;
        Console.WriteLine($"La velocidad es: {Velocidad} ");
    }
}

// Herencia

public class Vehiculo
{
    public string? Marca { get; set; }
    public void Arrancar()
    {
        Console.WriteLine("El vehiculo inicio arrancar");
    }
}
// clase hija
public class Coche2 : Vehiculo
{
    public void Acelerar()
    {
        Console.WriteLine("El coche 2 inicio arrancar");
    }
}

// Polimorfismo
public class Vehiculo1
{
    public virtual void SonarClaxon()
    {
        Console.WriteLine("Beep");
    }
}

public class Coche3 : Vehiculo1
{
    public override void SonarClaxon()
    {
        Console.WriteLine("Beep mas fuerte");
    }

}

// ejercicios
// simulacion de juego de mascotas


public interface IMascota
{
    void HacerSonido();
}

public class Perro : IMascota
{
    public string? Nombre { get; set; }
    public int Edad { get; set; }
    public Perro(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }
    public void HacerSonido()
    {
        Console.WriteLine($"Mi perro se llama {Nombre}. Edad: {Edad} ");
        Console.WriteLine("guau guau");
    }
}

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




