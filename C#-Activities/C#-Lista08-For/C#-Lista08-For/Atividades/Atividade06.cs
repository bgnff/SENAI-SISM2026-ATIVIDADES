using System;
class Atividade06 : Atividade
{
    public override string Titulo => "Maior número de uma sequência";
    public override void Executar()
    {
        int quantidade = Entrada.LerPositivo("Quantos números deseja informar? ");
        int maior = 0;
        for (int i = 0; i < quantidade; i++)
        {
            int numero = Entrada.LerInteiro("Digite o número " + (i + 1) + ": ");
            if (i == 0 || numero > maior) maior = numero;
        }
        Console.WriteLine("Maior número: " + maior);
    }
}
