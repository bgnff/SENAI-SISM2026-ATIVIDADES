using System;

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
                if (!Console.IsOutputRedirected) Console.Clear();
                Console.WriteLine("=== LISTA 08 - ESTRUTURA FOR ===");
                for (int i = 0; i < atividades.Length; i++)
                    Console.WriteLine((i + 1) + " - " + atividades[i].Titulo);
                Console.WriteLine("0 - Sair");
                int opcao = Entrada.LerInteiro("Escolha uma atividade: ");
                if (opcao == 0) return;
                if (opcao < 1 || opcao > atividades.Length)
                {
                    Console.WriteLine("Opção inválida. Pressione Enter para continuar.");
                    if (Console.ReadLine() == null) return;
                    continue;
                }

                if (!Console.IsOutputRedirected) Console.Clear();
                Console.WriteLine("=== " + atividades[opcao - 1].Titulo + " ===\n");
                atividades[opcao - 1].Executar();
                Console.WriteLine("\nPressione Enter para voltar ao menu.");
                if (Console.ReadLine() == null) return;
            }
        }
        catch (System.IO.EndOfStreamException)
        {
            // Encerra quando não há mais entrada disponível.
        }
    }
}

