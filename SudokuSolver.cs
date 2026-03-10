using System;
using System.Collections.Generic;

namespace AIGames2_Sudoku
{
    /// <summary>
    /// Giải Sudoku bằng CSP Backtracking với:
    ///  - MRV  (Minimum Remaining Values): chọn ô có ít giá trị hợp lệ nhất
    ///  - LCV  (Least Constraining Value): thử giá trị ít ràng buộc nhất trước
    ///  - Forward Checking: loại sớm domain sau mỗi lần gán
    /// </summary>
    public class SudokuSolver
    {
        // Thống kê
        public int BacktrackCount { get; private set; }
        public int AssignCount    { get; private set; }
        public int NodeCount      { get; private set; }

        // Callback để UI cập nhật từng bước (optional, có thể null)
        public Action<int, int, int> OnAssign { get; set; }  // (row, col, value)
        public Action<int, int>      OnUndo   { get; set; }  // (row, col)

        private int[,] grid;
        // domains[r,c] = tập các giá trị còn hợp lệ cho ô (r,c)
        private HashSet<int>[,] domains;

        public bool Solve(int[,] inputGrid)
        {
            BacktrackCount = 0;
            AssignCount    = 0;
            NodeCount      = 0;

            grid    = (int[,])inputGrid.Clone();
            domains = new HashSet<int>[9, 9];

            // Khởi tạo domain cho mỗi ô
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    if (grid[r, c] == 0)
                        domains[r, c] = ComputeDomain(r, c);
                    else
                        domains[r, c] = new HashSet<int> { grid[r, c] };

            return Backtrack();
        }

        private bool Backtrack()
        {
            NodeCount++;

            // Chọn ô chưa gán bằng MRV
            var cell = SelectMRV();
            if (cell == null)
                return true; // Tất cả ô đã gán → lời giải tìm được

            int row = cell.Value.r, col = cell.Value.c;

            // Thử từng giá trị theo thứ tự LCV
            foreach (int value in GetLCVOrder(row, col))
            {
                if (!IsValid(row, col, value)) continue;

                AssignCount++;
                grid[row, col] = value;
                OnAssign?.Invoke(row, col, value);

                // Forward Checking: lưu các domain bị ảnh hưởng
                var removals = ForwardCheck(row, col, value);
                if (removals != null) // không có domain rỗng
                {
                    if (Backtrack()) return true;
                }

                // Backtrack: khôi phục domain
                BacktrackCount++;
                grid[row, col] = 0;
                OnUndo?.Invoke(row, col);
                RestoreDomains(removals);
            }

            return false;
        }

        /// <summary>
        /// MRV: chọn ô chưa gán có domain nhỏ nhất.
        /// </summary>
        private (int r, int c)? SelectMRV()
        {
            int minSize = int.MaxValue;
            (int r, int c)? best = null;

            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    if (grid[r, c] == 0)
                    {
                        int sz = domains[r, c].Count;
                        if (sz == 0) return null; // domain rỗng → thất bại sớm
                        if (sz < minSize)
                        {
                            minSize = sz;
                            best    = (r, c);
                        }
                    }

            return best;
        }

        /// <summary>
        /// LCV: sắp xếp giá trị theo số ràng buộc tăng dần
        /// (giá trị làm mất ít lựa chọn nhất của các ô lân cận → thử trước).
        /// </summary>
        private List<int> GetLCVOrder(int row, int col)
        {
            var values = new List<int>(domains[row, col]);
            values.Sort((a, b) =>
            {
                int ca = CountConstraints(row, col, a);
                int cb = CountConstraints(row, col, b);
                return ca.CompareTo(cb); // tăng dần: ít ràng buộc → trước
            });
            return values;
        }

        /// <summary>
        /// Đếm số ô lân cận mà việc gán value sẽ loại giá trị đó khỏi domain.
        /// </summary>
        private int CountConstraints(int row, int col, int value)
        {
            int count = 0;
            // Hàng
            for (int c = 0; c < 9; c++)
                if (c != col && grid[row, c] == 0 && domains[row, c].Contains(value)) count++;
            // Cột
            for (int r = 0; r < 9; r++)
                if (r != row && grid[r, col] == 0 && domains[r, col].Contains(value)) count++;
            // Box 3×3
            int br = (row / 3) * 3, bc = (col / 3) * 3;
            for (int dr = 0; dr < 3; dr++)
                for (int dc = 0; dc < 3; dc++)
                {
                    int nr = br + dr, nc = bc + dc;
                    if ((nr != row || nc != col) && grid[nr, nc] == 0 && domains[nr, nc].Contains(value))
                        count++;
                }
            return count;
        }

        /// <summary>
        /// Forward Checking: sau khi gán (row,col)=value,
        /// loại value khỏi domain các ô cùng hàng/cột/box.
        /// Trả về danh sách các (r,c,v) đã xóa để có thể khôi phục,
        /// hoặc null nếu phát hiện domain nào đó trở nên rỗng.
        /// </summary>
        private List<(int r, int c, int v)> ForwardCheck(int row, int col, int value)
        {
            var removals = new List<(int, int, int)>();

            bool Remove(int r, int c)
            {
                if (grid[r, c] != 0) return true;
                if (domains[r, c].Remove(value))
                {
                    removals.Add((r, c, value));
                    if (domains[r, c].Count == 0) return false; // domain rỗng
                }
                return true;
            }

            // Hàng
            for (int c = 0; c < 9; c++)
                if (c != col && !Remove(row, c)) { RestoreDomains(removals); return null; }
            // Cột
            for (int r = 0; r < 9; r++)
                if (r != row && !Remove(r, col)) { RestoreDomains(removals); return null; }
            // Box
            int br = (row / 3) * 3, bc = (col / 3) * 3;
            for (int dr = 0; dr < 3; dr++)
                for (int dc = 0; dc < 3; dc++)
                {
                    int nr = br + dr, nc = bc + dc;
                    if ((nr != row || nc != col) && !Remove(nr, nc))
                    { RestoreDomains(removals); return null; }
                }

            return removals;
        }

        private void RestoreDomains(List<(int r, int c, int v)> removals)
        {
            if (removals == null) return;
            foreach (var (r, c, v) in removals)
                domains[r, c].Add(v);
        }

        private HashSet<int> ComputeDomain(int r, int c)
        {
            var used = new HashSet<int>();
            for (int i = 0; i < 9; i++) { used.Add(grid[r, i]); used.Add(grid[i, c]); }
            int br = (r / 3) * 3, bc = (c / 3) * 3;
            for (int dr = 0; dr < 3; dr++)
                for (int dc = 0; dc < 3; dc++)
                    used.Add(grid[br + dr, bc + dc]);
            var dom = new HashSet<int>();
            for (int v = 1; v <= 9; v++) if (!used.Contains(v)) dom.Add(v);
            return dom;
        }

        private bool IsValid(int r, int c, int v)
        {
            for (int i = 0; i < 9; i++)
                if (grid[r, i] == v || grid[i, c] == v) return false;
            int br = (r / 3) * 3, bc = (c / 3) * 3;
            for (int dr = 0; dr < 3; dr++)
                for (int dc = 0; dc < 3; dc++)
                    if (grid[br + dr, bc + dc] == v) return false;
            return true;
        }

        /// <summary>
        /// Trả về bảng kết quả sau khi Solve().
        /// </summary>
        public int[,] GetResult() => (int[,])grid.Clone();
    }
}
