public class Bicicleta : Vehiculo
{
    public bool EsElectrica { get; set; }

    public Bicicleta(string marca, string modelo, int año, bool esElectrica)
        : base(marca, modelo, año)
    {
        EsElectrica = esElectrica;
    }

    public override void MostrarInformacion()
    {
        base.MostrarInformacion();
        string tipo = EsElectrica ? "Electrica" : "Convencional";
        Console.WriteLine($"Tipo: {tipo}");
    }
}


