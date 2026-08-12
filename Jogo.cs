class Jogo
{
    public void EntrarJogo()
    {
        IniciarJogo();
    }
    private void IniciarJogo()
    {
        Console.WriteLine("Você tem uma missão importante! Explore 3 planetas para SALVAR a humanidade!");
      Console.WriteLine("Você tem 3 escolhas de planetas para explorar: ");
      Console.WriteLine("1. Planeta de Miller");
      Console.WriteLine("2. Planeta de Dr. Mann");
      Console.WriteLine("3. Planeta de Edmunds");  
      Console.Write("Escolha um planeta para explorar (1, 2 ou 3): ");
        string escolha = Console.ReadLine() ?? "";
        switch (escolha)
        {
            case "1":
                Console.WriteLine("Você escolheu explorar o Planeta de Miller!");
                Miller t = new Miller();
                t.EntrarMiller();
                break;
            case "2":
                Console.WriteLine("Você escolheu explorar o Planeta de Dr. Mann!");
                DrMann u = new DrMann();
                u.EntrarDrMenn();
                break;
            case "3":
                Console.WriteLine("Você escolheu explorar o Planeta de Edmunds!");
                Edmunds v = new Edmunds();
                v.EntrarEdmunds();
                break;
            default:
                Console.WriteLine("Escolha inválida. Por favor, escolha 1, 2 ou 3.");
                IniciarJogo();
                break;
        }
    }
}