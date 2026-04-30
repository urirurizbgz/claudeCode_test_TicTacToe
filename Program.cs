using System;

class TicTacToe
{
    static char[] board = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
    static char[] players = { 'X', 'O' };
    static int currentPlayer = 0;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== マルバツゲーム ===");
        Console.WriteLine("プレイヤー1: X  |  プレイヤー2: O\n");

        while (true)
        {
            DrawBoard();
            int move = GetMove();
            board[move - 1] = players[currentPlayer];

            if (CheckWin())
            {
                DrawBoard();
                Console.WriteLine($"プレイヤー{currentPlayer + 1} ({players[currentPlayer]}) の勝ちです！");
                break;
            }

            if (CheckDraw())
            {
                DrawBoard();
                Console.WriteLine("引き分けです！");
                break;
            }

            currentPlayer = 1 - currentPlayer;
        }

        Console.WriteLine("\nゲーム終了。Enterキーで終了します...");
        Console.ReadLine();
    }

    static void DrawBoard()
    {
        Console.WriteLine();
        Console.WriteLine($" {board[0]} | {board[1]} | {board[2]} ");
        Console.WriteLine("---+---+---");
        Console.WriteLine($" {board[3]} | {board[4]} | {board[5]} ");
        Console.WriteLine("---+---+---");
        Console.WriteLine($" {board[6]} | {board[7]} | {board[8]} ");
        Console.WriteLine();
    }

    static int GetMove()
    {
        while (true)
        {
            Console.Write($"プレイヤー{currentPlayer + 1} ({players[currentPlayer]}) の番 (1-9): ");
            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int move) && move >= 1 && move <= 9)
            {
                if (board[move - 1] != 'X' && board[move - 1] != 'O')
                    return move;
                Console.WriteLine("そのマスはすでに使われています。別のマスを選んでください。");
            }
            else
            {
                Console.WriteLine("1から9の数字を入力してください。");
            }
        }
    }

    static bool CheckWin()
    {
        int[][] lines = {
            new[] { 0, 1, 2 }, new[] { 3, 4, 5 }, new[] { 6, 7, 8 },
            new[] { 0, 3, 6 }, new[] { 1, 4, 7 }, new[] { 2, 5, 8 },
            new[] { 0, 4, 8 }, new[] { 2, 4, 6 }
        };

        char p = players[currentPlayer];
        foreach (var line in lines)
        {
            if (board[line[0]] == p && board[line[1]] == p && board[line[2]] == p)
                return true;
        }
        return false;
    }

    static bool CheckDraw()
    {
        foreach (char c in board)
            if (c != 'X' && c != 'O') return false;
        return true;
    }
}
