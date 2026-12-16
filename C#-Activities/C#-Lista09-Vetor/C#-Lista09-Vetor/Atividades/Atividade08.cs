using System;
class Atividade08 : Atividade
{
    public override string Titulo => "Ordenar vetor em ordem decrescente";
    public override void Executar()
    {
        int[] numeros = Entrada.LerVetorInteiro(Entrada.LerPositivo("Quantos números deseja informar? "));
        for (int i = 0; i < numeros.Length - 1; i++)
        {
            for (int j = i + 1; j < numeros.Length; j++)
            {
                if (numeros[i] < numeros[j])
                {
                    int auxiliar = numeros[i];
                    numeros[i] = numeros[j];
                    numeros[j] = auxiliar;
                }
            }
        }
        Console.WriteLine("Ordem decrescente:");
        for (int i = 0; i < numeros.Length; i++) Console.WriteLine(numeros[i]);
    }
}
