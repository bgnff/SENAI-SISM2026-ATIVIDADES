class CarroJoaoSUV : CarroJoao
{
    public int CapacidadeCarga { get; set; }

    public CarroJoaoSUV() : base("Carro João SUV", "a combustão", 5)
    {
        CapacidadeCarga = 500;
    }

    public override void Apresentar()
    {
        base.Apresentar();
        Console.WriteLine("Modelo mais alto, com capacidade de carga de " + CapacidadeCarga + " kg.");
    }
}
