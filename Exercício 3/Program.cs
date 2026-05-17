using System;
using System.Collections.Generic;

class Program
{
    static int Prioridade(char operador)
    {
        if (operador == '+' || operador == '-')
        {
            return 1;
        }

        if (operador == '*' || operador == '/')
        {
            return 2;
        }

        return 0;
    }

    static int Calcular(int a, int b, char operador)
    {
        if (operador == '+')
        {
            return a + b;
        }

        if (operador == '-')
        {
            return a - b;
        }

        if (operador == '*')
        {
            return a * b;
        }

        return a / b;
    }

    static void Main()
    {
        Stack<int> operandos = new Stack<int>();
        Stack<char> operadores = new Stack<char>();

        Console.Write("Digite a expressão: ");
        string expressao = Console.ReadLine();

        string[] tokens = expressao.Split(' ');

        for (int i = 0; i < tokens.Length; i++)
        {
            if (char.IsDigit(tokens[i][0]))
            {
                operandos.Push(int.Parse(tokens[i]));
            }
            else
            {
                char operadorAtual = tokens[i][0];

                while (
                    operadores.Count > 0 &&
                    Prioridade(operadores.Peek()) >= Prioridade(operadorAtual)
                )
                {
                    int b = operandos.Pop();
                    int a = operandos.Pop();

                    char operador = operadores.Pop();

                    int resultado = Calcular(a, b, operador);

                    operandos.Push(resultado);
                }

                operadores.Push(operadorAtual);
            }
        }

        while (operadores.Count > 0)
        {
            int b = operandos.Pop();
            int a = operandos.Pop();

            char operador = operadores.Pop();

            int resultado = Calcular(a, b, operador);

            operandos.Push(resultado);
        }

        Console.WriteLine("Resultado: " + operandos.Pop());
    }
}