class Program
{
    static void Main()
    {
        // Cada new cria um objeto a partir de uma classe.
        CarroJoao carro = new CarroJoao("Carro João", "econômico", 5);
        CarroJoaoSports sports = new CarroJoaoSports();
        CarroJoaoSUV suv = new CarroJoaoSUV();
        CarroJoaoEco eco = new CarroJoaoEco();

        Console.WriteLine("=== Os carros de João ===");
        carro.Apresentar();
        sports.Apresentar();
        suv.Apresentar();
        eco.Apresentar();

        Console.WriteLine("\n=== Preparando a viagem ===");
        carro.Ligar();

        // Polimorfismo: a mesma chamada Mover tem resultados diferentes.
        List<VeiculoTerrestre> veiculos = new List<VeiculoTerrestre>();
        veiculos.Add(carro);
        veiculos.Add(new OnibusJoao());
        veiculos.Add(new CaminhaoJoao());
        veiculos.Add(new MotoJoao());

        Console.WriteLine("\n=== Veículos em movimento ===");
        foreach (VeiculoTerrestre veiculo in veiculos)
        {
            veiculo.Mover();
        }
    }
}
