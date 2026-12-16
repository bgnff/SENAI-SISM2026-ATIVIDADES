class Mercadoria
{
    public string Nome { get; set; } = "";
    public int Quantidade { get; set; }
    public decimal Preco { get; set; }
    public decimal ValorTotal() { return Quantidade * Preco; }
}
