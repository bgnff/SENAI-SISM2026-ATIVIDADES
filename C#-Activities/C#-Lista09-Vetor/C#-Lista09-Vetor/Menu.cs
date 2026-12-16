using System;
using System.IO;
class Menu
{
    public void Iniciar()
    {
        Atividade[] atividades = {
            new Atividade01(), new Atividade02(), new Atividade03(), new Atividade04(),
            new Atividade05(), new Atividade06(), new Atividade07(), new Atividade08(),
            new Atividade09(), new Atividade10()
        };
        try
        {
            while (true)
            {
                Tela.Limpar();
                Console.WriteLine("=== LISTA 09 - VETORES ===");
                for (int i = 0; i < atividades.Length; i++)
                    Console.WriteLine((i + 1) + " - " + atividades[i].Titulo);
                Console.WriteLine("0 - Sair");
                int opcao = Entrada.LerInteiro("Escolha uma atividade: ");
                if (opcao == 0) return;
                if (opcao < 1 || opcao > atividades.Length)
                {
                    Console.WriteLine("Opção inválida.");
                    Tela.Pausar();
                    continue;
                }
                Tela.Limpar();
                Console.WriteLine("=== " + atividades[opcao - 1].Titulo + " ===\n");
                atividades[opcao - 1].Executar();
                Tela.Pausar();
            }
        }
        catch (EndOfStreamException) { }
    }
}
