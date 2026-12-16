using System;
class Atividade03 : Atividade
{
    public override string Titulo => "Letras de uma palavra";
    public override void Executar()
    {
        string palavra = Entrada.LerTexto("Digite uma palavra: ");
        for (int i = 0; i < palavra.Length; i++) Console.WriteLine(palavra[i]);
    }
}
