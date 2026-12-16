using System;
class Atividade08 : Atividade
{
    public override string Titulo => "Divisores de um número";
    public override void Executar()
    {
        int numero = Entrada.LerPositivo("Digite um número inteiro positivo: ");
        for (long i = 1; i <= numero; i++)
            if (numero % i == 0) Console.WriteLine(i);
    }
}
