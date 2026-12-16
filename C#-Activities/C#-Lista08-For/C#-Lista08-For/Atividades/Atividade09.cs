using System;
class Atividade09 : Atividade
{
    public override string Titulo => "Números primos de 1 a 100";
    public override void Executar()
    {
        for (int numero = 2; numero <= 100; numero++)
        {
            bool primo = true;
            for (int divisor = 2; divisor * divisor <= numero; divisor++)
            {
                if (numero % divisor == 0) { primo = false; break; }
            }
            if (primo) Console.WriteLine(numero);
        }
    }
}
