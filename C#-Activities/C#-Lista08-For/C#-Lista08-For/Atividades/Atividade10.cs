using System;
class Atividade10 : Atividade
{
    public override string Titulo => "Soma dos pares de 1 a 100";
    public override void Executar()
    {
        int soma = 0;
        for (int i = 2; i <= 100; i += 2) soma += i;
        Console.WriteLine("Soma: " + soma);
    }
}
