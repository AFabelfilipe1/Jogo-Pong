using System;

class Program
{
    // arrays unidimensionais
    static void Main()
    {
        int[] valores = { 10, 20, 30, 40, 50};

        for (int i = 0; i < valores.Length; i++)
        {
            Console.WriteLine($"Valor na posicao {i}: {valores[i]}");
        }

        int primeiro = valores[0];
        int terceiro = valores[2];
        int ultimo = valores[valores.Length - 1];
        Console.WriteLine($"Primeiro: {primeiro}, Terceiro: {terceiro}, Ultimo: {ultimo}");

        // Modificando valores
        valores[2] = 99;
        for (int i = 0; i < valores.Length; i++)
        {
            Console.WriteLine($"Valor na posicao {i}: {valores[i]}");
        }
        
        int[] scores = new int[10];
        string[] playerNames = new string[5];

        // arrays multidimensionais
        // Matriz 2D
        int[,] grid = new int[3, 4]; // 3 linhas, 4 colunas

        // inicializando matriz
        int[,] map =
        {
            {1, 0, 0, 1},
            {0, 1, 1, 0},
            {1, 1, 0, 0}
        };

        // printar elementos da matriz
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                Console.Write(map[row, col] + " ");
            }
        }

        int tile = map[1, 2]; // Acessando elemento na linha 1, coluna 2
        map[2, 3] = 5; // Modificando elemento na linha 2, coluna 3

        // printando depois de modificar o elemento
        Console.WriteLine("\nMatriz apos modificacao:");
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                Console.Write(map[row, col] + " ");
            }
        }

        // APLICACOES DE ARRAYS
        // mapas de tilemaps
        // matriz de transformação
        // tabuleiro de jogos

        // Crie um sistema que armazena as 10 melhores pontuações de um jogo
        /* 
        class HighScores
        {
            private int[] scores = new int[10];
        }
        */
    }
}