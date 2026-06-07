using System;

// Classe base
class Veiculo
{
    public Veiculo(string tipo)
    {
        Console.WriteLine("Tipo de veículo: " + tipo);
    }
}

// Classe derivada
class Carro : Veiculo
{
    public Carro(string tipo, string marca) : base(tipo)
    {
        Console.WriteLine("Marca do carro: " + marca);
    }
}
