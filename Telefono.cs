public class Telefono : IDispositivoElectronico
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public bool EstaEncendido { get; set; }

    public Telefono(string marca, string modelo)
    {
        Marca = marca;
        Modelo = modelo;
        EstaEncendido = false; 
    }

    public void Encender()
    {
        EstaEncendido = true;
        Console.WriteLine($"El teléfono {Marca} {Modelo} se ha encendido.");
    }

    public void Apagar()
    {
        EstaEncendido = false;
        Console.WriteLine($"El teléfono {Marca} {Modelo} se ha apagado.");
    }

    public void MostrarEstado()
    {
        string estado = EstaEncendido ? "encendido" : "apagado";
        Console.WriteLine($"Teléfono - Marca: {Marca}, Modelo: {Modelo}, Estado: {estado}");
    }
}
