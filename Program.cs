using System;

namespace ExerciciosCSharp
{
    public class JogoDaVelha
    {
        private static char[,] tabuleiro = new char[3, 3];

        public static void Main(string[] args)
        {
            InicializarTabuleiro();
            char jogadorAtual = 'X';
            int jogadas = 0;
            bool venceu = false;

            while (jogadas < 9 && !venceu)
            {
                ImprimirTabuleiro();
                Console.WriteLine($"\nVez do jogador {jogadorAtual}");

                try
                {
                    Console.Write("Linha (0-2): ");
                    int linha = int.Parse(Console.ReadLine());
                    Console.Write("Coluna (0-2): ");
                    int coluna = int.Parse(Console.ReadLine());

                    if (linha < 0 || linha > 2 || coluna < 0 || coluna > 2)
                    {
                        Console.WriteLine("Posicao invalida.");
                        continue;
                    }

                    if (tabuleiro[linha, coluna] != ' ')
                    {
                        Console.WriteLine("Posicao ja ocupada.");
                        continue;
                    }

                    tabuleiro[linha, coluna] = jogadorAtual;
                    jogadas++;

                    if (VerificarVitoria(jogadorAtual))
                    {
                        ImprimirTabuleiro();
                        Console.WriteLine($"\nO jogador {jogadorAtual} venceu!");
                        venceu = true;
                    }
                    else
                    {
                        jogadorAtual = jogadorAtual == 'X' ? 'O' : 'X';
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Entrada invalida.");
                }
            }

            if (!venceu)
            {
                ImprimirTabuleiro();
                Console.WriteLine("\nO jogo acabou sem vencedores (velha).");
            }
        }

        static void InicializarTabuleiro()
        {
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    tabuleiro[i, j] = ' ';
        }

        static void ImprimirTabuleiro()
        {
            Console.WriteLine();
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($" {tabuleiro[i, 0]} | " +
                    $"{tabuleiro[i, 1]} | {tabuleiro[i, 2]} ");
                if (i < 2) Console.WriteLine("---+---+---");
            }
        }

        static bool VerificarVitoria(char jogador)
        {
            // Linhas e colunas
            for (int i = 0; i < 3; i++)
            {
                if (tabuleiro[i, 0] == jogador && tabuleiro[i, 1] == jogador
                    && tabuleiro[i, 2] == jogador) return true;
                if (tabuleiro[0, i] == jogador && tabuleiro[1, i] == jogador
                    && tabuleiro[2, i] == jogador) return true;
            }
            // Diagonais
            if (tabuleiro[0, 0] == jogador && tabuleiro[1, 1] == jogador
                && tabuleiro[2, 2] == jogador) return true;
            if (tabuleiro[0, 2] == jogador && tabuleiro[1, 1] == jogador
                && tabuleiro[2, 0] == jogador) return true;
            return false;
        }
    }
}
