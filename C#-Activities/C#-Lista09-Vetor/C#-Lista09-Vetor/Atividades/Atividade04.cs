using System;
class Atividade04 : Atividade
{
    public override string Titulo => "Maior valor do vetor";
    public override void Executar()
    {
        int[] numeros = Entrada.LerVetorInteiro(Entrada.LerPositivo("Quantos números deseja informar? "));
        int maior = numeros[0];
        for (int i = 1; i < numeros.Length; i++) if (numeros[i] > maior) maior = numeros[i];
        Console.WriteLine("Maior valor: " + maior);
    }
}
