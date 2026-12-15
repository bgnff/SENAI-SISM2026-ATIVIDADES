using System;

namespace ListaOperadoresLogicos
{
    class Program
    {
        // Lê um número inteiro e solicita novamente se a entrada for inválida.
        static int LerInteiro(string mensagem)
        {
            int numero;
            Console.Write(mensagem);
            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Valor inválido. Digite um número inteiro: ");
            }
            return numero;
        }

        // Transforma respostas sim/não em valores verdadeiros ou falsos.
        static bool LerSimNao(string pergunta)
        {
            while (true)
            {
                Console.Write(pergunta + " (sim/não): ");
                string resposta = (Console.ReadLine() ?? "").Trim().ToLower();
                if (resposta == "sim" || resposta == "s") return true;
                if (resposta == "não" || resposta == "nao" || resposta == "n") return false;
                Console.WriteLine("Digite sim ou não.");
            }
        }

        static void Main(string[] args)
        {
            int opcao;
            do
            {
                
                // O menu aparece novamente depois de cada atividade.
                Console.WriteLine("\n===== LISTA DE OPERADORES LÓGICOS =====");
                Console.WriteLine(" 1 - Carteira de motorista       (E)");
                Console.WriteLine(" 2 - Comprar um carro            (E)");
                Console.WriteLine(" 3 - Qualificação para vaga      (E)");
                Console.WriteLine(" 4 - Serviço de streaming        (E)");
                Console.WriteLine(" 5 - Verificar acesso            (E)");
                Console.WriteLine(" 6 - Adicional no café           (OU)");
                Console.WriteLine(" 7 - Divisível por 3 ou 5        (OU)");
                Console.WriteLine(" 8 - Comprar produto             (OU)");
                Console.WriteLine(" 9 - Verificar nome              (OU)");
                Console.WriteLine("10 - Verificar intervalo         (OU)");
                Console.WriteLine("11 - Verificação de robô         (NÃO)");
                Console.WriteLine("12 - Número diferente de zero    (NÃO)");
                Console.WriteLine("13 - Situação no clube           (NÃO)");
                Console.WriteLine("14 - Verificar palavra           (NÃO)");
                Console.WriteLine("15 - Cancelar operação           (NÃO)");
                Console.WriteLine(" 0 - Sair");
                opcao = LerInteiro("Escolha uma atividade: ");
                Console.WriteLine();

                Console.Clear();

                // Cada opção chama o método correspondente à atividade.
                switch (opcao)
                {
                    case 1: Atividade1(); break;
                    case 2: Atividade2(); break;
                    case 3: Atividade3(); break;
                    case 4: Atividade4(); break;
                    case 5: Atividade5(); break;
                    case 6: Atividade6(); break;
                    case 7: Atividade7(); break;
                    case 8: Atividade8(); break;
                    case 9: Atividade9(); break;
                    case 10: Atividade10(); break;
                    case 11: Atividade11(); break;
                    case 12: Atividade12(); break;
                    case 13: Atividade13(); break;
                    case 14: Atividade14(); break;
                    case 15: Atividade15(); break;
                    case 0: Console.WriteLine("Programa encerrado."); break;
                    default: Console.WriteLine("Opção inválida. Escolha de 0 a 15."); break;
                }
            } while (opcao != 0);
        }

        static void Atividade1()
        {
            int idade = LerInteiro("Qual é a sua idade? ");
            bool carteira = LerSimNao("Você possui carteira de motorista?");
            // && (E) exige que as duas condições sejam verdadeiras.
            if (idade > 18 && carteira)
                Console.WriteLine("Você pode dirigir");
            else
                Console.WriteLine("Você não pode dirigir.");


        }

        static void Atividade2()
        {
            bool deseja = LerSimNao("Você deseja comprar um carro novo?");
            bool dinheiro = LerSimNao("Você tem dinheiro suficiente?");
            if (deseja && dinheiro)
                Console.WriteLine("Parabéns, você pode comprar um carro novo!");
            else
                Console.WriteLine("Trabalhe mais que você vai conseguir.");
        }

        static void Atividade3()
        {
            bool diploma = LerSimNao("Você possui diploma de ensino superior?");
            int idade = LerInteiro("Qual é a sua idade? ");
            if (diploma && idade > 21)
                Console.WriteLine("Parabéns, você está qualificado para a vaga!");
            else
                Console.WriteLine("Você não pode concorrer a essa vaga.");
        }

        static void Atividade4()
        {
            bool assinante = LerSimNao("Você é assinante do serviço de streaming?");
            bool assistiu = LerSimNao("Você já assistiu à série la casa de papel?");
            if (assinante && assistiu)
                Console.WriteLine("Ótimo, agora você pode assistir à nova temporada!");
            else
                Console.WriteLine("Então você não pode assistir a nova temporada.");
        }

        static void Atividade5()
        {
            Console.Write("Digite seu nome: ");
            string nome = (Console.ReadLine() ?? "").Trim();
            int idade = LerInteiro("Digite sua idade: ");
            // Length informa a quantidade de caracteres do nome.
            if (nome.Length > 3 && idade >= 18)
                Console.WriteLine("Acesso permitido");
            else
                Console.WriteLine("Acesso negado");
        }

        static void Atividade6()
        {
            bool acucar = LerSimNao("Deseja adicionar açúcar?");
            bool leite = LerSimNao("Deseja adicionar leite?");
            // || (OU) exige pelo menos uma condição verdadeira.
            if (acucar || leite)
                Console.WriteLine("Café com adicional preparado!");
            else
                Console.WriteLine("Café sem adicional preparado.");
        }

        static void Atividade7()
        {
            int numero = LerInteiro("Digite um número inteiro: ");
            // % calcula o resto da divisão; resto zero indica divisibilidade.
            if (numero % 3 == 0 || numero % 5 == 0)
                Console.WriteLine("O número é divisível por 3 ou por 5!");
            else
                Console.WriteLine("O número não é divisível por 3 nem por 5.");
        }

        static void Atividade8()
        {
            Console.Write("Deseja comprar o produto? (sim/s): ");
            string resposta = (Console.ReadLine() ?? "").Trim().ToLower();
            if (resposta == "sim" || resposta == "s")
                Console.WriteLine("Obrigado pela compra!");
            else
                Console.WriteLine("A Compra não foi realizada.");
        }

        static void Atividade9()
        {
            Console.Write("Digite seu nome: ");
            string nome = (Console.ReadLine() ?? "").Trim().ToLower();
            if (nome == "wilson" || nome == "gloria")
                Console.WriteLine("Olá, bem-vindo(a) de volta!");
            else
                Console.WriteLine("Nome diferente de Wilson e Gloria.");
        }

        static void Atividade10()
        {
            int numero = LerInteiro("Digite um número inteiro: ");
            if (numero > 10 || numero < 0)
                Console.WriteLine("Número inválido!");
            else
                Console.WriteLine("Número válido.");
        }

        static void Atividade11()
        {
            bool naoERobo = LerSimNao("Você não é um robô?");
            // ! (NÃO) inverte o valor lógico da resposta.
            if (!naoERobo)
                Console.WriteLine("Por favor, prove que você não é um robô");
            else
                Console.WriteLine("Resposta registrada.");
        }

        static void Atividade12()
        {
            int numero = LerInteiro("Digite um número inteiro: ");
            // != significa diferente de.
            if (numero != 0)
                Console.WriteLine("O número é diferente de zero");
            else
                Console.WriteLine("O número é zero.");
        }

        static void Atividade13()
        {
            bool naoEstaInativo = LerSimNao("Você não é um membro inativo do clube?");
            if (!naoEstaInativo)
                Console.WriteLine("Por favor, atualize sua inscrição para continuar usufruindo dos benefícios do clube");
            else
                Console.WriteLine("Resposta registrada.");
        }

        static void Atividade14()
        {
            Console.Write("Digite uma palavra: ");
            string palavra = (Console.ReadLine() ?? "").Trim();
            if (palavra != "")
                Console.WriteLine("A palavra não é vazia");
            else
                Console.WriteLine("A palavra está vazia.");
        }

        static void Atividade15()
        {
            bool naoDesejaCancelar = LerSimNao("Você não deseja cancelar a operação?");
            if (!naoDesejaCancelar)
                Console.WriteLine("Por favor, confirme o cancelamento da operação");
            else
                Console.WriteLine("A operação continua.");
        }
    }
}
