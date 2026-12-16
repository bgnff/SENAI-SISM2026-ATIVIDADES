class Aluno
{
    public string Nome { get; set; } = "";
    public decimal Nota1 { get; set; }
    public decimal Nota2 { get; set; }
    public decimal Media() { return (Nota1 + Nota2) / 2; }
}
