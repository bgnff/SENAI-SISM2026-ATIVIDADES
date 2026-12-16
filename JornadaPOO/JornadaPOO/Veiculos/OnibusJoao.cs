class OnibusJoao : VeiculoTerrestre
{
    public OnibusJoao() : base("Ônibus João", 6) { }
    public override void Mover() { Console.WriteLine(Nome + " transporta vários passageiros."); }
}
