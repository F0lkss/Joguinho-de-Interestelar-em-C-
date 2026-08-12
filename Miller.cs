class Miller
{
    public void EntrarMiller()
    {
        MostrarMiller();
    }

    private void MostrarMiller()
    {
       Console.WriteLine("Você chega no planeta de Miller...");
         Console.WriteLine("O planeta é coberto por água e possui ondas gigantescas!");
          Console.WriteLine("Você não encontra o Dr. Miller, todos estão mortos");
          Console.WriteLine("Você é pego por uma onda gigante e morre afogado. FIM");
          Fim t = new Fim();
          t.EntrarFim(); 
    }
}