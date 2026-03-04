using System;
using System.Collections.Generic;
using System.Linq;

namespace TRITUENHANTAO.BAI_8_Puzzle
{
    public class PuzzleState
    {
        public int[] Board;
        public PuzzleState Parent;
        public int G;
        public int H;

        public PuzzleState(int[] board)
        {
            Board = (int[])board.Clone();
        }

        public bool IsGoal()
        {
            return Board.SequenceEqual(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 0 });
        }

        public int Manhattan()
        {
            int distance = 0;

            for (int i = 0; i < 9; i++)
            {
                if (Board[i] == 0) continue;

                int targetRow = (Board[i] - 1) / 3;
                int targetCol = (Board[i] - 1) % 3;

                int currentRow = i / 3;
                int currentCol = i % 3;

                distance += Math.Abs(targetRow - currentRow) +
                            Math.Abs(targetCol - currentCol);
            }

            return distance;
        }

        public IEnumerable<PuzzleState> GetNeighbors()
        {
            int zeroIndex = Array.IndexOf(Board, 0);
            int row = zeroIndex / 3;
            int col = zeroIndex % 3;

            int[][] directions = new int[][]
            {
                new int[]{-1,0},
                new int[]{1,0},
                new int[]{0,-1},
                new int[]{0,1}
            };

            foreach (var d in directions)
            {
                int newRow = row + d[0];
                int newCol = col + d[1];

                if (newRow >= 0 && newRow < 3 &&
                    newCol >= 0 && newCol < 3)
                {
                    int[] newBoard = (int[])Board.Clone();
                    int newIndex = newRow * 3 + newCol;

                    newBoard[zeroIndex] = newBoard[newIndex];
                    newBoard[newIndex] = 0;

                    yield return new PuzzleState(newBoard);
                }
            }
        }

        public bool IsSolvable()
        {
            int inversions = 0;

            for (int i = 0; i < Board.Length; i++)
            {
                for (int j = i + 1; j < Board.Length; j++)
                {
                    if (Board[i] != 0 &&
                        Board[j] != 0 &&
                        Board[i] > Board[j])
                        inversions++;
                }
            }

            return inversions % 2 == 0;
        }
        public int MisplacedTiles()
        {
            int count = 0;
            int[] goal = { 1, 2, 3, 4, 5, 6, 7, 8, 0 };

            for (int i = 0; i < 9; i++)
            {
                if (Board[i] != 0 && Board[i] != goal[i])
                    count++;
            }

            return count;
        }

        public override bool Equals(object obj)
        {
            if (obj is not PuzzleState other)
                return false;

            return Board.SequenceEqual(other.Board);
        }

        public override int GetHashCode()
        {
            return string.Join(",", Board).GetHashCode();
        }
    }
}