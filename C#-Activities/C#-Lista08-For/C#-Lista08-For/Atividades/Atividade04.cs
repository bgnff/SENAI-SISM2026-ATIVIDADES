using System;
class Atividade04 : Atividade
{
    public override string Titulo => "Soma de 1 até o número informado";
    public override void Executar()
    {
        int numero = Entrada.LerPositivo("Digite um número inteiro positivo: ");
        long soma = 0;
        for (long i = 1; i <= numero; i++) soma += i;
        Console.WriteLine("Soma: " + soma);
    }
}
