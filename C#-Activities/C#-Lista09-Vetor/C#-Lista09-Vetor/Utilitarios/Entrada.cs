using System;
using System.IO;
static class Entrada
{
    public static string LerTexto(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? texto = Console.ReadLine();
            if (texto == null) throw new EndOfStreamException();
            if (!string.IsNullOrWhiteSpace(texto)) return texto.Trim();
            Console.WriteLine("Digite um texto.");
        }
    }
    public static int LerInteiro(string mensagem)
    {
        while (true)
        {
            if (int.TryParse(LerTexto(mensagem), out int valor)) return valor;
            Console.WriteLine("Digite um número inteiro válido.");
        }
    }
    public static int LerNaoNegativo(string mensagem)
    {
        while (true)
        {
            int valor = LerInteiro(mensagem);
            if (valor >= 0) return valor;
            Console.WriteLine("Digite um número igual ou maior que zero.");
        }
    }
    public static int LerPositivo(string mensagem)
    {
        while (true)
        {
            int valor = LerInteiro(mensagem);
            if (valor > 0) return valor;
            Console.WriteLine("Digite um número maior que zero.");
        }
    }
    public static decimal LerDecimal(string mensagem)
    {
        while (true)
        {
            if (decimal.TryParse(LerTexto(mensagem), out decimal valor)) return valor;
            Console.WriteLine("Digite um número válido usando o separador decimal do sistema.");
        }
    }
    public static decimal LerDecimalNaoNegativo(string mensagem)
    {
        while (true)
        {
            decimal valor = LerDecimal(mensagem);
            if (valor >= 0) return valor;
            Console.WriteLine("Digite um valor igual ou maior que zero.");
        }
    }
    public static int[] LerVetorInteiro(int tamanho)
    {
        int[] valores = new int[tamanho];
        for (int i = 0; i < valores.Length; i++)
            valores[i] = LerInteiro("Valor " + (i + 1) + ": ");
        return valores;
    }
}
