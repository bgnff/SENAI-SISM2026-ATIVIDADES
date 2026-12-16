using System;
class Atividade01 : Atividade
{
    public override string Titulo => "Exibir valores de um vetor";
    public override void Executar()
    {
        int tamanho = Entrada.LerPositivo("Quantos números deseja informar? ");
        int[] numeros = Entrada.LerVetorInteiro(tamanho);
        Console.WriteLine("Valores do vetor:");
        for (int i = 0; i < numeros.Length; i++) Console.WriteLine(numeros[i]);
    }
}
