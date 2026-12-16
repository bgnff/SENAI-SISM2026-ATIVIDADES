using System;
class Atividade07 : Atividade
{
    public override string Titulo => "Tabuada do 5 até 10";
    public override void Executar()
    {
        for (int i = 1; i <= 10; i++) Console.WriteLine("5 x " + i + " = " + (5 * i));
    }
}
