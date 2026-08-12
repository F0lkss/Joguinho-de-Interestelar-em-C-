using System;

class Iniciar
{
    public void EntrarInicio()
    {
        Inicio();
    }
    private void Inicio()
    {
        Console.WriteLine("Você deseja iniciar o jogo? (S/N): ");
        string resposta = Console.ReadLine() ?? "";
        if (resposta.ToUpper() == "S")
        {
            Console.WriteLine("Iniciando o jogo...");
            Menu t = new Menu();
            t.EntrarMenu();
        }
        else if (resposta.ToUpper() == "N")
        {
            Console.WriteLine("Saindo do jogo...");
        }
        else
        {
            Console.WriteLine("Resposta inválida. Por favor, digite S para sim ou N para não.");
            Inicio();
        }
    }
}