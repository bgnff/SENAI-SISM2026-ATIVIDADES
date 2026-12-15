using System;
using System.Collections.Generic;

namespace ListaOperadoresTernarios
{
    class Program
    {
        // Lê um número inteiro e repete a pergunta se o valor for inválido.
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

        static void Main(string[] args)
        {
            int opcao;

            // O menu se repete até a pessoa escolher a opção 0.
            do
            {
                Console.WriteLine("\n===== OPERADORES TERNÁRIOS =====");
                Console.WriteLine("1 - Par ou ímpar");
                Console.WriteLine("2 - Maior de dois números");
                Console.WriteLine("3 - Verificar lista vazia");
                Console.WriteLine("4 - Verificar texto vazio");
                Console.WriteLine("5 - Verificar condição");
                Console.WriteLine("6 - Valor absoluto");
                Console.WriteLine("7 - Positivo, negativo ou zero");
                Console.WriteLine("8 - Converter texto em número");
                Console.WriteLine("9 - Verificar divisibilidade");
                Console.WriteLine("10 - Verificar variável nula");
                Console.WriteLine("0 - Sair");
                opcao = LerInteiro("Escolha uma atividade: ");
                Console.WriteLine();

                // Cada número do menu chama a atividade correspondente.
                switch (opcao)
                {
                    case 1: ParOuImpar(); break;
                    case 2: MaiorNumero(); break;
                    case 3: ListaVazia(); break;
                    case 4: TextoVazio(); break;
                    case 5: VerificarCondicao(); break;
                    case 6: ValorAbsoluto(); break;
                    case 7: SinalNumero(); break;
                    case 8: ConverterNumero(); break;
                    case 9: Divisibilidade(); break;
                    case 10: VariavelNula(); break;
                    case 0: Console.WriteLine("Programa encerrado."); break;
                    default: Console.WriteLine("Opção inválida. Escolha de 0 a 10."); break;
                }
            } while (opcao != 0);
        }

        static void ParOuImpar()
        {
            int numero = LerInteiro("Digite um número inteiro: ");
            // O ternário segue a forma: condição ? valor verdadeiro : valor falso.
            // Se o resto da divisão por 2 for zero, o número é par.
            string resultado = numero % 2 == 0 ? "Par" : "Ímpar";
            Console.WriteLine("Resultado: " + resultado);
        }

        static void MaiorNumero()
        {
            int primeiro = LerInteiro("Digite o primeiro número: ");
            int segundo = LerInteiro("Digite o segundo número: ");
            // Se forem iguais, qualquer um dos dois representa o maior valor.
            int maior = primeiro > segundo ? primeiro : segundo;
            Console.WriteLine("Maior valor: " + maior);
        }

        static void ListaVazia()
        {
            List<string> nomes = new List<string>();
            Console.Write("Digite um nome para adicionar ou pressione Enter para deixar a lista vazia: ");
            string nome = (Console.ReadLine() ?? "").Trim();

            // Adiciona um item somente quando um nome foi informado.
            if (nome != "") nomes.Add(nome);

            // Count mostra a quantidade de itens na lista.
            string resultado = nomes.Count == 0 ? "A lista está vazia." : "A lista não está vazia.";
            Console.WriteLine(resultado);
        }

        static void TextoVazio()
        {
            Console.Write("Digite um texto ou pressione Enter: ");
            string texto = Console.ReadLine() ?? "";
            // Uma string vazia tem zero caracteres.
            string resultado = texto.Length == 0 ? "A string está vazia." : "A string não está vazia.";
            Console.WriteLine(resultado);
        }

        static void VerificarCondicao()
        {
            int numero = LerInteiro("Digite um número inteiro: ");
            // Para este exemplo, a condição escolhida é: o número é maior que 10?
            bool condicao = numero > 10;
            string resultado = condicao ? "A condição é verdadeira." : "A condição é falsa.";
            Console.WriteLine("Condição: o número é maior que 10?");
            Console.WriteLine(resultado);
        }

        static void ValorAbsoluto()
        {
            int numero = LerInteiro("Digite um número inteiro: ");
            // Usa long para suportar também o valor absoluto do menor int.
            long valor = numero;
            long absoluto = valor < 0 ? -valor : valor;
            Console.WriteLine("Valor absoluto: " + absoluto);
        }

        static void SinalNumero()
        {
            int numero = LerInteiro("Digite um número inteiro: ");
            // Se não for positivo, outro ternário verifica se é negativo ou zero.
            string resultado = numero > 0 ? "Positivo" : (numero < 0 ? "Negativo" : "Zero");
            Console.WriteLine("Resultado: " + resultado);
        }

        static void ConverterNumero()
        {
            Console.Write("Digite um número inteiro em texto: ");
            string texto = Console.ReadLine();
            int numero;
            // TryParse tenta converter o texto sem causar erro se ele for inválido.
            bool convertido = int.TryParse(texto, out numero);
            string resultado = convertido ? "Número convertido: " + numero : "Não foi possível converter o texto.";
            Console.WriteLine(resultado);
        }

        static void Divisibilidade()
        {
            int numero = LerInteiro("Digite o número: ");
            int divisor = LerInteiro("Digite o divisor: ");
            // O primeiro ternário impede uma divisão por zero.
            // Quando o divisor é válido, o resto zero indica divisibilidade.
            string resultado = divisor == 0 ? "Não é possível dividir por zero." :
                (numero % divisor == 0 ? "O número é divisível pelo divisor." : "O número não é divisível pelo divisor.");
            Console.WriteLine(resultado);
        }

        static void VariavelNula()
        {
            Console.Write("Digite um texto ou pressione Enter para usar uma variável nula: ");
            string entrada = Console.ReadLine();
            // Neste exemplo, Enter cria um valor null para demonstrar a comparação.
            string texto = entrada == "" ? null : entrada;
            string resultado = texto == null ? "A variável é nula." : "A variável não é nula.";
            Console.WriteLine(resultado);
        }
    }
}
