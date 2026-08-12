using System.Linq.Expressions;

class DrMann
{
    public void EntrarDrMenn()
    {
        MostrarDrMenn();
    }

    private void MostrarDrMenn()
    {
      Console.WriteLine("Você chegou ao planeta Dr. Mann!");
        Console.WriteLine("Você encontra o Dr. Mann, ele mostra os dados do planeta...");
        Console.WriteLine("O planeta é habitável e possui os recursos necessários para a sobrevivência humana!");
        Console.WriteLine("Você quer explorar o plante Dr. Mann? (S/N): ");
        string resposta = Console.ReadLine() ?? "";
        if (resposta.ToUpper() == "S")
        {
            Console.WriteLine("Você explora o planeta e o Dr. Mann vai com você!");
            Console.WriteLine("Ele começa a conversar sobre a missão...");
            Console.WriteLine("O Dr. Mann revela que mentiu sobre os  dados do planeta, o planeta é inabitável.");
            Console.WriteLine("O Dr. Mann tenta matar você e fugir com a nave!");
            Console.WriteLine("Ele não mata você, mas escapa com a nave e você fica preso no planeta Dr. Mann. FIM");
            Fim t = new Fim();
            t.EntrarFim();
        }
        else if (resposta.ToUpper() == "N")
        {
            Console.WriteLine("Você não explora o planeta...");
            Console.WriteLine("Após algum tempo no planeta, você encontra provas que o Dr. Mann mentiu!");
            Console.WriteLine("Você consegue escapar do planeta e voltar para o espaço");
            Jogo v = new Jogo();
            v.EntrarJogo();
        }
        else
        {
            Console.WriteLine("Resposta inválida. Por favor digite S para sim ou N para não.");
            MostrarDrMenn();
        }
    }
}