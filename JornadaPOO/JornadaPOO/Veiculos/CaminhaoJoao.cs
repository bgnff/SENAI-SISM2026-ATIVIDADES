class CaminhaoJoao : VeiculoTerrestre
{
    public CaminhaoJoao() : base("Caminhão João", 6) { }
    public override void Mover() { Console.WriteLine(Nome + " transporta cargas pela estrada."); }
}
