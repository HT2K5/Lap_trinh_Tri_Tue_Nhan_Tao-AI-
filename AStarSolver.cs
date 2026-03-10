using System;
using System.Collections.Generic;

namespace AIGames1_Puzzle
{
    /// <summary>
    /// Thuật toán A* giải 8-Puzzle.
    /// Trạng thái đích: { 1, 2, 3, 4, 5, 6, 7, 8, 0 }
    /// </summary>
    public class AStarSolver
    {
        private static readonly int[] GOAL_STATE = { 1, 2, 3, 4, 5, 6, 7, 8, 0 };

        // Thống kê để hiển thị
        public int NodesExplored  { get; private set; }
        public int MaxOpenSize    { get; private set; }

        /// <summary>
        /// Chạy A* từ trạng thái ban đầu.
        /// Trả về danh sách các node từ start đến goal (bao gồm cả hai đầu),
        /// hoặc null nếu không có lời giải.
        /// </summary>
        public List<PuzzleNode> Solve(int[] startBoard)
        {
            NodesExplored = 0;
            MaxOpenSize   = 0;

            var startNode = new PuzzleNode(startBoard, 0, null, "Start");

            // Open list: priority queue dùng SortedSet
            var openSet = new SortedSet<PuzzleNode>();
            // Dùng Dictionary để tra nhanh node tốt nhất theo key
            var openDict = new Dictionary<string, PuzzleNode>();

            // Closed list: tập các trạng thái đã mở rộng
            var closedSet = new HashSet<string>();

            openSet.Add(startNode);
            openDict[startNode.GetKey()] = startNode;

            while (openSet.Count > 0)
            {
                // Lấy node có f(n) nhỏ nhất
                var current = openSet.Min;
                openSet.Remove(current);
                openDict.Remove(current.GetKey());

                NodesExplored++;
                if (openSet.Count + 1 > MaxOpenSize)
                    MaxOpenSize = openSet.Count + 1;

                // Kiểm tra đích
                if (IsGoal(current.Board))
                    return ReconstructPath(current);

                closedSet.Add(current.GetKey());

                // Mở rộng các node kề
                foreach (var neighbor in current.GetNeighbors())
                {
                    string key = neighbor.GetKey();

                    if (closedSet.Contains(key))
                        continue;

                    // Nếu đã có trong open với chi phí cao hơn thì thay thế
                    if (openDict.TryGetValue(key, out PuzzleNode existing))
                    {
                        if (neighbor.G < existing.G)
                        {
                            openSet.Remove(existing);
                            openDict.Remove(key);
                            // Thêm node mới tốt hơn
                            openSet.Add(neighbor);
                            openDict[key] = neighbor;
                        }
                    }
                    else
                    {
                        openSet.Add(neighbor);
                        openDict[key] = neighbor;
                    }
                }
            }

            return null; // Không tìm thấy lời giải
        }

        private bool IsGoal(int[] board)
        {
            for (int i = 0; i < 9; i++)
                if (board[i] != GOAL_STATE[i]) return false;
            return true;
        }

        /// <summary>
        /// Truy vết đường đi từ goal về start rồi đảo ngược.
        /// </summary>
        private List<PuzzleNode> ReconstructPath(PuzzleNode goalNode)
        {
            var path = new List<PuzzleNode>();
            var current = goalNode;
            while (current != null)
            {
                path.Add(current);
                current = current.Parent;
            }
            path.Reverse();
            return path;
        }

        /// <summary>
        /// Kiểm tra bảng có thể giải được không.
        /// 8-Puzzle có lời giải khi số nghịch thế (inversion) là số chẵn.
        /// </summary>
        public static bool IsSolvable(int[] board)
        {
            int inversions = 0;
            for (int i = 0; i < 9; i++)
            {
                if (board[i] == 0) continue;
                for (int j = i + 1; j < 9; j++)
                {
                    if (board[j] == 0) continue;
                    if (board[i] > board[j]) inversions++;
                }
            }
            return inversions % 2 == 0;
        }
    }
}
