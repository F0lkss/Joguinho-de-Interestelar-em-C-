class Edmunds
{
    public void EntrarEdmunds()
    {
        MostrarEdmunds();
    }

    private void MostrarEdmunds()
    {
        Console.WriteLine("Você chegou ao planeta Edmunds!");
        Console.WriteLine("Você encontra o Dr. Edmunds, ele mostra os dados do planeta...");
        Console.WriteLine("O planeta é habitável e possui os recursos necessários para a sobrevivência humana!");
        Fim t = new Fim();
        t.EntrarFim();
    }
}