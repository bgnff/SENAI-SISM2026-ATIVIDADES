using System;
class Atividade06 : Atividade
{
    public override string Titulo => "Soma de dois vetores";
    public override void Executar()
    {
        Console.WriteLine("Primeiro vetor:");
        int[] primeiro = Entrada.LerVetorInteiro(5);
        Console.WriteLine("Segundo vetor:");
        int[] segundo = Entrada.LerVetorInteiro(5);
        long[] soma = new long[5];
        for (int i = 0; i < soma.Length; i++) soma[i] = (long)primeiro[i] + segundo[i];
        Console.WriteLine("Vetor soma:");
        for (int i = 0; i < soma.Length; i++) Console.WriteLine(soma[i]);
    }
}
