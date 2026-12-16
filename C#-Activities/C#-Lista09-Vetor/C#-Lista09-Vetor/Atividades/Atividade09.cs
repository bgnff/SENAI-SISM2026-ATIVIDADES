using System;
class Atividade09 : Atividade
{
    public override string Titulo => "Listagem de 10 nomes";
    public override void Executar()
    {
        string[] nomes = new string[10];
        for (int i = 0; i < nomes.Length; i++) nomes[i] = Entrada.LerTexto("Nome " + (i + 1) + ": ");
        Console.WriteLine("\nNomes cadastrados:");
        for (int i = 0; i < nomes.Length; i++) Console.WriteLine(nomes[i]);
    }
}
