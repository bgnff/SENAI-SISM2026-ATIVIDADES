using System;
class Atividade02 : Atividade
{
    public override string Titulo => "Pares até o número informado";
    public override void Executar()
    {
        int numero = Entrada.LerPositivo("Digite um número inteiro positivo: ");
        for (long i = 0; i <= numero; i += 2) Console.WriteLine(i);
    }
}
