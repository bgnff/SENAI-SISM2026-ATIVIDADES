using System;
class Atividade05 : Atividade
{
    public override string Titulo => "Verificar número primo";
    public override void Executar()
    {
        int numero = Entrada.LerInteiro("Digite um número inteiro: ");
        bool primo = numero >= 2;
        for (int divisor = 2; (long)divisor * divisor <= numero; divisor++)
        {
            if (numero % divisor == 0) { primo = false; break; }
        }
        Console.WriteLine(primo ? "O número é primo." : "O número não é primo.");
    }
}
