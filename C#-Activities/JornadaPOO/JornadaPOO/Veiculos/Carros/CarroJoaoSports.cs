class CarroJoaoSports : CarroJoao
{
    public CarroJoaoSports() : base("Carro João Sports", "potente", 2) { }

    public override void Apresentar()
    {
        base.Apresentar();
        Console.WriteLine("Modelo com design esportivo.");
    }
}
