class Fim
{
    public void EntrarFim()
    {
        MostrarFim();
    }

    private void MostrarFim()
    {
        Console.WriteLine("Obrigado por jogar! Fim do jogo.");
        Console.WriteLine("Deseja jogar novamente? (S/N): ");
        string resposta = Console.ReadLine() ?? "";
        if (resposta.ToUpper() == "S")
        {
            Iniciar t = new Iniciar();
            t.EntrarInicio();
        }
        else if (resposta.ToUpper() == "N")
        {
            Console.WriteLine("Saindo do jogo...");
        }
        else
        {
            Console.WriteLine("Resposta inválida. Por favor digite S para sim ou N para não.");
            MostrarFim();
        }
    }
}