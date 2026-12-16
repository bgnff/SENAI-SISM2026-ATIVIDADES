using System;
class Atividade10 : Atividade
{
    public override string Titulo => "Controle de estoque";
    // Os dados permanecem enquanto o programa estiver aberto.
    private Mercadoria[] mercadorias = new Mercadoria[40];
    private int cadastradas = 0;

    public override void Executar()
    {
        while (true)
        {
            Tela.Limpar();
            Console.WriteLine("=== CONTROLE DE ESTOQUE ===");
            Console.WriteLine("Mercadorias cadastradas: " + cadastradas + " de 40");
            Console.WriteLine("1 - Cadastrar mercadoria");
            Console.WriteLine("2 - Exibir valor total em mercadorias");
            Console.WriteLine("0 - Voltar ao menu de atividades");
            int opcao = Entrada.LerInteiro("Escolha uma opção: ");
            if (opcao == 0) return;
            Tela.Limpar();
            if (opcao == 1)
            {
                if (cadastradas == mercadorias.Length)
                    Console.WriteLine("O estoque já possui 40 mercadorias cadastradas.");
                else
                {
                    Mercadoria mercadoria = new Mercadoria();
                    mercadoria.Nome = Entrada.LerTexto("Nome da mercadoria: ");
                    mercadoria.Quantidade = Entrada.LerNaoNegativo("Quantidade em estoque: ");
                    mercadoria.Preco = Entrada.LerDecimalNaoNegativo("Preço unitário: ");
                    mercadorias[cadastradas] = mercadoria;
                    cadastradas++;
                    Console.WriteLine("Mercadoria cadastrada!");
                }
            }
            else if (opcao == 2)
            {
                decimal total = 0;
                for (int i = 0; i < cadastradas; i++) total += mercadorias[i].ValorTotal();
                Console.WriteLine("Valor total em mercadorias: " + total.ToString("F2"));
            }
            else Console.WriteLine("Opção inválida.");
            Tela.Pausar();
        }
    }
}
