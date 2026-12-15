using System;
using System.Collections.Generic;
using System.Globalization;

namespace SimuladorCupomFiscal
{
    // Guarda as informações de um produto e calcula seu desconto.
    class Produto
    {
        public string Nome;
        public decimal Preco;
        public decimal Desconto;

        public Produto(string nome, decimal preco, decimal desconto)
        {
            Nome = nome;
            Preco = preco;
            Desconto = desconto;
        }

        // Arredonda valores em dinheiro para duas casas decimais.
        public decimal ValorDesconto()
        {
            return Math.Round(Preco * Desconto / 100, 2, MidpointRounding.AwayFromZero);
        }

        public decimal PrecoComDesconto()
        {
            return Preco - ValorDesconto();
        }
    }

    // Reúne os produtos da compra e mostra o cupom.
    class CupomFiscal
    {
        public List<Produto> Produtos = new List<Produto>();
        public decimal TaxaImposto;
        public bool ClienteVip;
        public bool CupomPromocional;
        public int Parcelas;

        public void Exibir()
        {
            decimal subtotal = 0;
            Console.WriteLine("\n========== CUPOM FISCAL ==========");
            Console.WriteLine("Data e hora: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
            Console.WriteLine("----------------------------------");

            // Mostra os dados de cada produto e soma seus preços com desconto.
            foreach (Produto produto in Produtos)
            {
                Console.WriteLine("Produto: " + produto.Nome);
                Console.WriteLine("Preço original: R$ " + produto.Preco.ToString("F2"));
                Console.WriteLine("Desconto: " + produto.Desconto.ToString("F2") + "%");
                Console.WriteLine("Valor do desconto: R$ " + produto.ValorDesconto().ToString("F2"));
                Console.WriteLine("Preço com desconto: R$ " + produto.PrecoComDesconto().ToString("F2"));
                Console.WriteLine("----------------------------------");
                subtotal += produto.PrecoComDesconto();
            }

            // O desconto VIP é de 5% sobre o subtotal dos produtos.
            decimal descontoVip = 0;
            if (ClienteVip)
                descontoVip = Math.Round(subtotal * 0.05m, 2, MidpointRounding.AwayFromZero);

            // O cupom PROMO10 dá 10% sobre o valor após o desconto VIP.
            decimal descontoCupom = 0;
            if (CupomPromocional)
                descontoCupom = Math.Round((subtotal - descontoVip) * 0.10m, 2, MidpointRounding.AwayFromZero);

            // O imposto é calculado depois dos descontos adicionais.
            decimal baseImposto = subtotal - descontoVip - descontoCupom;
            decimal imposto = Math.Round(baseImposto * TaxaImposto / 100, 2, MidpointRounding.AwayFromZero);
            decimal total = baseImposto + imposto;

            Console.WriteLine("Subtotal: R$ " + subtotal.ToString("F2"));
            Console.WriteLine("Desconto VIP: R$ " + descontoVip.ToString("F2"));
            Console.WriteLine("Desconto do cupom: R$ " + descontoCupom.ToString("F2"));
            Console.WriteLine("Imposto (" + TaxaImposto.ToString("F2") + "%): R$ " + imposto.ToString("F2"));
            Console.WriteLine("TOTAL: R$ " + total.ToString("F2"));

            // A última parcela recebe a diferença de centavos, quando houver.
            if (Parcelas == 1)
            {
                Console.WriteLine("Pagamento: à vista");
            }
            else
            {
                decimal parcela = Math.Floor(total * 100 / Parcelas) / 100;
                decimal ultimaParcela = total - parcela * (Parcelas - 1);
                Console.WriteLine("Pagamento: " + Parcelas + " parcelas sem juros");
                Console.WriteLine("Primeiras " + (Parcelas - 1) + " parcela(s): R$ " + parcela.ToString("F2") + " cada");
                Console.WriteLine("Última parcela: R$ " + ultimaParcela.ToString("F2"));
            }
            Console.WriteLine("==================================");
            Console.WriteLine("Obrigado por comprar conosco!");
        }
    }

    class Program
    {
        // Lê um número dentro dos limites informados e repete em caso de erro.
        static decimal LerNumero(string mensagem, decimal minimo, decimal maximo)
        {
            decimal numero;
            while (true)
            {
                Console.Write(mensagem);
                string texto = Console.ReadLine();
                if (decimal.TryParse(texto, out numero) && numero >= minimo && numero <= maximo)
                    return numero;
                Console.WriteLine("Valor inválido. Digite um número entre " + minimo + " e " + maximo + ".");
            }
        }

        // Aceita apenas S ou N para as perguntas de sim ou não.
        static bool LerSimNao(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string resposta = (Console.ReadLine() ?? "").Trim().ToUpper();
                if (resposta == "S") return true;
                if (resposta == "N") return false;
                Console.WriteLine("Digite S para sim ou N para não.");
            }
        }

        static void Main(string[] args)
        {
            // Usa o padrão brasileiro para ler e mostrar valores com vírgula.
            CultureInfo cultura = new CultureInfo("pt-BR");
            System.Threading.Thread.CurrentThread.CurrentCulture = cultura;
            System.Threading.Thread.CurrentThread.CurrentUICulture = cultura;

            CupomFiscal cupom = new CupomFiscal();
            Console.WriteLine("=== SIMULADOR DE CUPOM FISCAL ===");

            // O laço permite cadastrar um ou mais produtos.
            bool adicionarOutro;
            do
            {
                string nome;
                do
                {
                    Console.Write("\nNome do produto: ");
                    nome = (Console.ReadLine() ?? "").Trim();
                    if (nome == "") Console.WriteLine("Digite o nome do produto.");
                } while (nome == "");

                decimal preco = LerNumero("Preço do produto (ex.: 20,50): R$ ", 0, 1000000);
                // O preço é arredondado antes de calcular os descontos.
                preco = Math.Round(preco, 2, MidpointRounding.AwayFromZero);
                decimal desconto = LerNumero("Desconto do produto (%): ", 0, 100);
                cupom.Produtos.Add(new Produto(nome, preco, desconto));
                adicionarOutro = LerSimNao("Adicionar outro produto? (S/N): ");
            } while (adicionarOutro);

            cupom.ClienteVip = LerSimNao("Cliente VIP? Desconto extra de 5% (S/N): ");
            Console.Write("Código promocional (ou Enter para continuar): ");
            string codigo = (Console.ReadLine() ?? "").Trim().ToUpper();
            cupom.CupomPromocional = codigo == "PROMO10";
            if (codigo != "" && !cupom.CupomPromocional)
                Console.WriteLine("Código inválido. A compra continuará sem esse desconto.");

            cupom.TaxaImposto = LerNumero("Taxa de imposto em % (0 para nenhuma): ", 0, 100);

            // Uma parcela representa pagamento à vista; as demais são sem juros.
            int parcelas;
            while (true)
            {
                Console.Write("Quantidade de parcelas (1 a 12; 1 = à vista): ");
                if (int.TryParse(Console.ReadLine(), out parcelas) && parcelas >= 1 && parcelas <= 12)
                    break;
                Console.WriteLine("Digite um número inteiro entre 1 e 12.");
            }
            cupom.Parcelas = parcelas;
            cupom.Exibir();

            // Mantém o console aberto ao executar pelo SharpDevelop.
            Console.WriteLine("\nPressione Enter para sair.");
            Console.ReadLine();
        }
    }
}
