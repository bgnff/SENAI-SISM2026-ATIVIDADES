using System;
class Atividade03 : Atividade
{
    public override string Titulo => "Média de um vetor decimal";
    public override void Executar()
    {
        int tamanho = Entrada.LerPositivo("Quantos números deseja informar? ");
        decimal[] numeros = new decimal[tamanho];
        decimal soma = 0;
        for (int i = 0; i < numeros.Length; i++)
        {
            numeros[i] = Entrada.LerDecimal("Valor " + (i + 1) + ": ");
            soma += numeros[i];
        }
        Console.WriteLine("Média: " + (soma / numeros.Length).ToString("F2"));
    }
}
