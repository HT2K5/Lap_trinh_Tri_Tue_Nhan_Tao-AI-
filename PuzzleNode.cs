using System;
using System.Collections.Generic;

namespace AIGames1_Puzzle
{
    /// <summary>
    /// Đại diện một trạng thái bảng trong thuật toán A*.
    /// </summary>
    public class PuzzleNode : IComparable<PuzzleNode>
    {
        // Trạng thái bảng 3x3, chỉ số 0-8 (0 = ô trống)
        public int[] Board { get; private set; }

        // g(n): chi phí từ trạng thái ban đầu đến node này
        public int G { get; set; }

        // h(n): heuristic ước lượng chi phí đến đích
        public int H { get; private set; }

        // f(n) = g(n) + h(n)
        public int F => G + H;

        // Node cha để truy vết đường đi
        public PuzzleNode Parent { get; set; }

        // Hướng di chuyển tạo ra node này (dùng để hiển thị)
        public string Move { get; set; }

        public PuzzleNode(int[] board, int g, PuzzleNode parent, string move)
        {
            Board = (int[])board.Clone();
            G = g;
            Parent = parent;
            Move = move;
            H = CalculateManhattan();
        }

        /// <summary>
        /// Heuristic: Tổng khoảng cách Manhattan của tất cả các ô đến vị trí đích.
        /// </summary>
        private int CalculateManhattan()
        {
            int distance = 0;
            for (int i = 0; i < 9; i++)
            {
                if (Board[i] == 0) continue; // Bỏ qua ô trống

                int value = Board[i];
                // Vị trí đích của giá trị này (goal: 1,2,3,4,5,6,7,8,0)
                int goalIndex = value - 1; // value=1 -> index=0, value=8 -> index=7

                int currentRow = i / 3;
                int currentCol = i % 3;
                int goalRow    = goalIndex / 3;
                int goalCol    = goalIndex % 3;

                distance += Math.Abs(currentRow - goalRow) + Math.Abs(currentCol - goalCol);
            }
            return distance;
        }

        /// <summary>
        /// Tạo key duy nhất cho trạng thái (dùng để kiểm tra đã thăm chưa).
        /// </summary>
        public string GetKey()
        {
            return string.Join(",", Board);
        }

        /// <summary>
        /// So sánh theo f(n) để dùng trong SortedSet / priority queue.
        /// </summary>
        public int CompareTo(PuzzleNode other)
        {
            int cmp = this.F.CompareTo(other.F);
            if (cmp != 0) return cmp;
            // Tie-breaking: ưu tiên h nhỏ hơn (gần đích hơn)
            cmp = this.H.CompareTo(other.H);
            if (cmp != 0) return cmp;
            // Tie-breaking cuối: so sánh key để tránh trùng trong SortedSet
            return string.Compare(this.GetKey(), other.GetKey(), StringComparison.Ordinal);
        }

        /// <summary>
        /// Sinh tất cả các trạng thái kế tiếp hợp lệ.
        /// </summary>
        public List<PuzzleNode> GetNeighbors()
        {
            var neighbors = new List<PuzzleNode>();
            int zeroIndex = Array.IndexOf(Board, 0);
            int row = zeroIndex / 3;
            int col = zeroIndex % 3;

            // (deltaRow, deltaCol, tên hướng)
            var directions = new (int dr, int dc, string name)[]
            {
                (-1,  0, "Lên"),
                ( 1,  0, "Xuống"),
                ( 0, -1, "Trái"),
                ( 0,  1, "Phải")
            };

            foreach (var (dr, dc, name) in directions)
            {
                int newRow = row + dr;
                int newCol = col + dc;

                if (newRow < 0 || newRow > 2 || newCol < 0 || newCol > 2)
                    continue;

                int swapIndex = newRow * 3 + newCol;
                int[] newBoard = (int[])Board.Clone();
                // Hoán đổi ô trống với ô kề
                newBoard[zeroIndex] = newBoard[swapIndex];
                newBoard[swapIndex] = 0;

                neighbors.Add(new PuzzleNode(newBoard, G + 1, this, name));
            }

            return neighbors;
        }
    }
}
