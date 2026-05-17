Stack<string> historico = new Stack<string>();
Stack<string> avancar = new Stack<string>();

string paginaAtual = "Página Inicial";

while (true)
{
    Console.WriteLine("\nPágina atual: " + paginaAtual);

    Console.WriteLine("1 - Visitar URL");
    Console.WriteLine("2 - Voltar");
    Console.WriteLine("3 - Avançar");
    Console.WriteLine("4 - Sair");

    int opcao = int.Parse(Console.ReadLine());

    if (opcao == 1)
    {
        Console.Write("Digite a URL: ");
        string url = Console.ReadLine();

        historico.Push(paginaAtual);

        paginaAtual = url;

        avancar.Clear();
    }
    else if (opcao == 2)
    {
        if (historico.Count > 0)
        {
            avancar.Push(paginaAtual);

            paginaAtual = historico.Pop();
        }
        else
        {
            Console.WriteLine("Não há páginas anteriores.");
        }
    }
    else if (opcao == 3)
    {
        if (avancar.Count > 0)
        {
            historico.Push(paginaAtual);

            paginaAtual = avancar.Pop();
        }
        else
        {
            Console.WriteLine("Não há páginas para avançar.");
        }
    }
    else if (opcao == 4)
    {
        break;
    }
}
