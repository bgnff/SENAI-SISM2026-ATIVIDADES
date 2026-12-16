using System;
class Atividade01 : Atividade
{
    public override string Titulo => "Números pares de 0 a 100";
    public override void Executar()
    {
        for (int i = 0; i <= 100; i += 2) Console.WriteLine(i);
    }
}
