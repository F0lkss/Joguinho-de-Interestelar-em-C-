using System;

class Menu
{

    public void EntrarMenu()
    {
        MostrarMenu();
    }
    private void MostrarMenu()
    {
        Console.WriteLine("Menu do jogo!");
        Console.WriteLine("1. Iniciar Jogo");
        Console.WriteLine("2. Configurações");
        Console.WriteLine("3. Sair");

        Console.WriteLine("Escolha uma opção: ");
        string opcao = Console.ReadLine() ?? "";
        switch (opcao)
        {
            case "1":
                Console.WriteLine("Bem-vindo a Interestelar!");
                Jogo v = new Jogo();
                v.EntrarJogo();
                break;
            case "2":
                Console.WriteLine("Configurações do jogo.");
                Configuracoes u = new Configuracoes();
                u.EntrarConfiguracoes();
                break;
            case "3":
                Console.WriteLine("Saindo do jogo...");
                Iniciar t = new Iniciar();
                t.EntrarInicio();
                break;
            default:
                Console.WriteLine("Opção inválida. Tente novamente.");
                MostrarMenu();
                break;
        }
    }
}