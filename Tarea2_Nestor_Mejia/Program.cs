using System;

class Program
{
    static void Main(string[] args)
    {
 
        Carro carro1 = new Carro("Toyota", "Corolla", 2020, 4, "Gasolina");
        Carro carro2 = new Carro("Tesla", "Model 3", 2022, 4, "Electrico");

        Moto moto1 = new Moto("Yamaha", "R3", 2019, 321, false);
        Moto moto2 = new Moto("Honda", "CB500X", 2021, 500, true);
  
        Bicicleta bici1 = new Bicicleta("Trek", "Marlin", 2024, false);
        Bicicleta bici2 = new Bicicleta("Bacini", "Classic", 2015, true);
       
        Console.WriteLine("*** VEHICULOS REGISTRADOS ***\n");

        carro1.MostrarInformacion();
        Console.WriteLine();

        carro2.MostrarInformacion();
        Console.WriteLine();

        moto1.MostrarInformacion();
        Console.WriteLine();

        moto2.MostrarInformacion();
        Console.WriteLine();

        bici1.MostrarInformacion();
        Console.WriteLine();

        bici2.MostrarInformacion();
        Console.WriteLine();

        Console.WriteLine("Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
