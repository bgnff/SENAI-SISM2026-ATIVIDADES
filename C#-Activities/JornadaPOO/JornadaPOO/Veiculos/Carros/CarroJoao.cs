class CarroJoao : VeiculoTerrestre
{
    public string Motor { get; set; }
    public int Assentos { get; set; }
    private bool ligado;

    public CarroJoao(string nome, string motor, int assentos)
        : base(nome, 4)
    {
        Motor = motor;
        Assentos = assentos;
    }

    // O motorista usa um botão simples, sem acessar o motor diretamente.
    public void Ligar()
    {
        ligado = true;
        Console.WriteLine(Nome + " está ligado.");
    }

    public override void Mover()
    {
        if (ligado)
            Console.WriteLine(Nome + " leva passageiros pela estrada.");
        else
            Console.WriteLine("Ligue " + Nome + " antes de sair.");
    }

    public virtual void Apresentar()
    {
        Console.WriteLine(Nome + ": " + Rodas + " rodas, motor " + Motor +
                          " e " + Assentos + " assentos.");
    }
}
