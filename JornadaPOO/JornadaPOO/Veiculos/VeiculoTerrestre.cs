abstract class VeiculoTerrestre
{
    public string Nome { get; set; }
    public int Rodas { get; set; }

    protected VeiculoTerrestre(string nome, int rodas)
    {
        Nome = nome;
        Rodas = rodas;
    }

    // Cada tipo de veículo explicará como se move.
    public abstract void Mover();
}
