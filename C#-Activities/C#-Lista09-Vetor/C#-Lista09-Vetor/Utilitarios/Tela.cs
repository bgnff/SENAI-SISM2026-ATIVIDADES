using System;
using System.IO;
static class Tela
{
    public static void Limpar()
    {
        if (!Console.IsOutputRedirected) Console.Clear();
    }
    public static void Pausar()
    {
        Console.WriteLine("\nPressione Enter para continuar.");
        if (Console.ReadLine() == null) throw new EndOfStreamException();
    }
}
