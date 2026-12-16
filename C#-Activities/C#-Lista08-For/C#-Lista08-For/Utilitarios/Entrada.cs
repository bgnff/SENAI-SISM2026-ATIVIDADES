using System;
using System.IO;

static class Entrada
{
    public static string LerTexto(string mensagem)
    {
        Console.Write(mensagem);
        string? texto = Console.ReadLine();
        if (texto == null) throw new EndOfStreamException();
        return texto;
    }

    public static int LerInteiro(string mensagem)
    {
        while (true)
        {
            if (int.TryParse(LerTexto(mensagem), out int numero)) return numero;
            Console.WriteLine("Digite um número inteiro válido.");
        }
    }

    public static int LerPositivo(string mensagem)
    {
        while (true)
        {
            int numero = LerInteiro(mensagem);
            if (numero > 0) return numero;
            Console.WriteLine("Digite um número inteiro positivo.");
        }
    }
}
