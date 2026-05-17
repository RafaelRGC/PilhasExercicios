Stack<int> pilha = new Stack<int>();
Stack<int> auxiliar = new Stack<int>();

Console.Write("Quantos números deseja inserir? ");
int quantidade = int.Parse(Console.ReadLine());

for (int i = 0; i < quantidade; i++)
{
    Console.Write("Digite um número: ");
    int numero = int.Parse(Console.ReadLine());

    pilha.Push(numero);
}

while (pilha.Count > 0)
{
    int topo = pilha.Pop();

    while (auxiliar.Count > 0 && auxiliar.Peek() < topo)
    {
        pilha.Push(auxiliar.Pop());
    }

    auxiliar.Push(topo);
}

Console.WriteLine("\nPilha ordenada:");

while (auxiliar.Count > 0)
{
    Console.WriteLine(auxiliar.Pop());
}