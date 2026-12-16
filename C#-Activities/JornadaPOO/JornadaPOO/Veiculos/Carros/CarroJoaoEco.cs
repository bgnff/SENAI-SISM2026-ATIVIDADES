class CarroJoaoEco : CarroJoao
{
    public CarroJoaoEco() : base("Carro João Eco", "elétrico", 5) { }

    public override void Apresentar()
    {
        base.Apresentar();
        Console.WriteLine("Modelo com propulsão elétrica.");
    }
}
