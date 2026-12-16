class MotoJoao : VeiculoTerrestre
{
    public MotoJoao() : base("Moto João", 2) { }
    public override void Mover() { Console.WriteLine(Nome + " se desloca sobre duas rodas."); }
}
