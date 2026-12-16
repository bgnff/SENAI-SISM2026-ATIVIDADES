using System;
class Atividade02 : Atividade
{
    public override string Titulo => "Notas e médias de 5 alunos";
    public override void Executar()
    {
        Aluno[] alunos = new Aluno[5];
        for (int i = 0; i < alunos.Length; i++)
        {
            Console.WriteLine("\nAluno " + (i + 1));
            alunos[i] = new Aluno();
            alunos[i].Nome = Entrada.LerTexto("Nome: ");
            alunos[i].Nota1 = Entrada.LerDecimal("Primeira nota: ");
            alunos[i].Nota2 = Entrada.LerDecimal("Segunda nota: ");
        }
        Console.WriteLine("\nNome | Nota 1 | Nota 2 | Média");
        for (int i = 0; i < alunos.Length; i++)
            Console.WriteLine(alunos[i].Nome + " | " + alunos[i].Nota1 + " | " + alunos[i].Nota2 + " | " + alunos[i].Media().ToString("F2"));
    }
}
