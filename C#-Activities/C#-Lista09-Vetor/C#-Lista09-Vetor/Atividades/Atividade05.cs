using System;
class Atividade05 : Atividade
{
    public override string Titulo => "Menor valor do vetor";
    public override void Executar()
    {
        int[] numeros = Entrada.LerVetorInteiro(Entrada.LerPositivo("Quantos números deseja informar? "));
        int menor = numeros[0];
        for (int i = 1; i < numeros.Length; i++) if (numeros[i] < menor) menor = numeros[i];
        Console.WriteLine("Menor valor: " + menor);
    }
}
