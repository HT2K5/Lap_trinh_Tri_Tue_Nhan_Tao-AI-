using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AIGames2_Sudoku
{
    public partial class SudokuForm : Form
    {
        private static readonly Color COLOR_GIVEN    = Color.FromArgb(220, 235, 255);
        private static readonly Color COLOR_SOLVED   = Color.FromArgb(200, 245, 215);
        private static readonly Color COLOR_CONFLICT = Color.FromArgb(255, 200, 200);
        private static readonly Color COLOR_EMPTY    = Color.White;

        private bool[,] isGiven = new bool[9, 9];

        // Built after InitializeComponent – safe to use loops here
        private TextBox[,] cells;

        private static readonly int[][,] PUZZLES = new int[][,]
        {
            // Easy
            new int[,] {
                {5,3,0,0,7,0,0,0,0},{6,0,0,1,9,5,0,0,0},{0,9,8,0,0,0,0,6,0},
                {8,0,0,0,6,0,0,0,3},{4,0,0,8,0,3,0,0,1},{7,0,0,0,2,0,0,0,6},
                {0,6,0,0,0,0,2,8,0},{0,0,0,4,1,9,0,0,5},{0,0,0,0,8,0,0,7,9}
            },
            // Medium
            new int[,] {
                {0,0,0,2,6,0,7,0,1},{6,8,0,0,7,0,0,9,0},{1,9,0,0,0,4,5,0,0},
                {8,2,0,1,0,0,0,4,0},{0,0,4,6,0,2,9,0,0},{0,5,0,0,0,3,0,2,8},
                {0,0,9,3,0,0,0,7,4},{0,4,0,0,5,0,0,3,6},{7,0,3,0,1,8,0,0,0}
            },
            // Hard – Arto Inkala
            new int[,] {
                {8,0,0,0,0,0,0,0,0},{0,0,3,6,0,0,0,0,0},{0,7,0,0,9,0,2,0,0},
                {0,5,0,0,0,7,0,0,0},{0,0,0,0,4,5,7,0,0},{0,0,0,1,0,0,0,3,0},
                {0,0,1,0,0,0,0,6,8},{0,0,8,5,0,0,0,1,0},{0,9,0,0,0,0,4,0,0}
            }
        };

        public SudokuForm()
        {
            InitializeComponent();

            // Build the 9×9 array from the 81 named controls
            cells = new TextBox[9, 9];
            cells[0, 0] = r0c0; cells[0, 1] = r0c1; cells[0, 2] = r0c2; cells[0, 3] = r0c3; cells[0, 4] = r0c4; cells[0, 5] = r0c5; cells[0, 6] = r0c6; cells[0, 7] = r0c7; cells[0, 8] = r0c8;
            cells[1, 0] = r1c0; cells[1, 1] = r1c1; cells[1, 2] = r1c2; cells[1, 3] = r1c3; cells[1, 4] = r1c4; cells[1, 5] = r1c5; cells[1, 6] = r1c6; cells[1, 7] = r1c7; cells[1, 8] = r1c8;
            cells[2, 0] = r2c0; cells[2, 1] = r2c1; cells[2, 2] = r2c2; cells[2, 3] = r2c3; cells[2, 4] = r2c4; cells[2, 5] = r2c5; cells[2, 6] = r2c6; cells[2, 7] = r2c7; cells[2, 8] = r2c8;
            cells[3, 0] = r3c0; cells[3, 1] = r3c1; cells[3, 2] = r3c2; cells[3, 3] = r3c3; cells[3, 4] = r3c4; cells[3, 5] = r3c5; cells[3, 6] = r3c6; cells[3, 7] = r3c7; cells[3, 8] = r3c8;
            cells[4, 0] = r4c0; cells[4, 1] = r4c1; cells[4, 2] = r4c2; cells[4, 3] = r4c3; cells[4, 4] = r4c4; cells[4, 5] = r4c5; cells[4, 6] = r4c6; cells[4, 7] = r4c7; cells[4, 8] = r4c8;
            cells[5, 0] = r5c0; cells[5, 1] = r5c1; cells[5, 2] = r5c2; cells[5, 3] = r5c3; cells[5, 4] = r5c4; cells[5, 5] = r5c5; cells[5, 6] = r5c6; cells[5, 7] = r5c7; cells[5, 8] = r5c8;
            cells[6, 0] = r6c0; cells[6, 1] = r6c1; cells[6, 2] = r6c2; cells[6, 3] = r6c3; cells[6, 4] = r6c4; cells[6, 5] = r6c5; cells[6, 6] = r6c6; cells[6, 7] = r6c7; cells[6, 8] = r6c8;
            cells[7, 0] = r7c0; cells[7, 1] = r7c1; cells[7, 2] = r7c2; cells[7, 3] = r7c3; cells[7, 4] = r7c4; cells[7, 5] = r7c5; cells[7, 6] = r7c6; cells[7, 7] = r7c7; cells[7, 8] = r7c8;
            cells[8, 0] = r8c0; cells[8, 1] = r8c1; cells[8, 2] = r8c2; cells[8, 3] = r8c3; cells[8, 4] = r8c4; cells[8, 5] = r8c5; cells[8, 6] = r8c6; cells[8, 7] = r8c7; cells[8, 8] = r8c8;

            // Wire up events
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                {
                    int lr = r, lc = c;
                    cells[r, c].KeyPress    += (s, e) => { if (!char.IsDigit(e.KeyChar) || e.KeyChar == '0') e.Handled = (e.KeyChar != (char)8); };
                    cells[r, c].TextChanged += (s, e) => ClearConflict(lr, lc);
                }

            btnLoad.Click     += BtnLoad_Click;
            btnSolve.Click    += BtnSolve_Click;
            btnClear.Click    += BtnClear_Click;
            btnValidate.Click += BtnValidate_Click;

            LoadPuzzle(0);
        }

        private void BtnLoad_Click(object sender, EventArgs e) => LoadPuzzle(cmbPuzzle.SelectedIndex);

        private async void BtnSolve_Click(object sender, EventArgs e)
        {
            int[,] input = ReadGrid();
            if (input == null) return;
            SetButtons(false);
            lblStatus.Text = "⏳ Đang giải...";
            ResetStats();

            var solver = new SudokuSolver();
            var sw = Stopwatch.StartNew();
            bool solved = await Task.Run(() => solver.Solve(input));
            sw.Stop();

            if (solved) { WriteResult(solver.GetResult()); lblStatus.Text = "✅ Đã giải xong!"; }
            else          lblStatus.Text = "❌ Không có lời giải.";

            lblBacktrack.Text = $"Số lần backtrack:  {solver.BacktrackCount:N0}";
            lblAssign.Text    = $"Số lần gán biến:  {solver.AssignCount:N0}";
            lblNodes.Text     = $"Nodes đã duyệt:  {solver.NodeCount:N0}";
            lblTime.Text      = $"Thời gian giải:  {sw.ElapsedMilliseconds} ms";
            SetButtons(true);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            isGiven = new bool[9, 9];
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                { cells[r, c].Text = ""; cells[r, c].ReadOnly = false; cells[r, c].BackColor = COLOR_EMPTY; cells[r, c].ForeColor = Color.Black; }
            ResetStats();
            lblStatus.Text = "Board đã xóa.";
        }

        private void BtnValidate_Click(object sender, EventArgs e)
        {
            bool ok = ValidateBoard();
            lblStatus.Text = ok ? "✅ Hợp lệ, không có xung đột." : "⚠️ Phát hiện xung đột!";
        }

        private void LoadPuzzle(int idx)
        {
            isGiven = new bool[9, 9];
            var puzzle = PUZZLES[idx];
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                {
                    int v = puzzle[r, c];
                    if (v != 0)
                    {
                        cells[r, c].Text      = v.ToString();
                        cells[r, c].ReadOnly  = true;
                        cells[r, c].BackColor = COLOR_GIVEN;
                        cells[r, c].ForeColor = Color.FromArgb(20, 60, 140);
                        isGiven[r, c] = true;
                    }
                    else
                    {
                        cells[r, c].Text      = "";
                        cells[r, c].ReadOnly  = false;
                        cells[r, c].BackColor = COLOR_EMPTY;
                        cells[r, c].ForeColor = Color.Black;
                        isGiven[r, c] = false;
                    }
                }
            ResetStats();
            lblStatus.Text = $"Đã tải: {cmbPuzzle.SelectedItem}. Nhấn Giải.";
        }

        private int[,] ReadGrid()
        {
            var g = new int[9, 9];
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                {
                    if (string.IsNullOrWhiteSpace(cells[r, c].Text)) { g[r, c] = 0; continue; }
                    if (!int.TryParse(cells[r, c].Text, out int v) || v < 1 || v > 9)
                    { MessageBox.Show($"Giá trị không hợp lệ tại ô ({r + 1},{c + 1})"); return null; }
                    g[r, c] = v;
                }
            return g;
        }

        private void WriteResult(int[,] result)
        {
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    if (!isGiven[r, c])
                    { cells[r, c].Text = result[r, c].ToString(); cells[r, c].BackColor = COLOR_SOLVED; cells[r, c].ForeColor = Color.FromArgb(0, 100, 40); }
        }

        private bool ValidateBoard()
        {
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    cells[r, c].BackColor = isGiven[r, c] ? COLOR_GIVEN : COLOR_EMPTY;

            bool valid = true;
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                {
                    if (!int.TryParse(cells[r, c].Text, out int v) || v == 0) continue;
                    if (HasConflict(r, c, v)) { cells[r, c].BackColor = COLOR_CONFLICT; valid = false; }
                }
            return valid;
        }

        private bool HasConflict(int row, int col, int v)
        {
            for (int c = 0; c < 9; c++) if (c != col && cells[row, c].Text == v.ToString()) return true;
            for (int r = 0; r < 9; r++) if (r != row && cells[r, col].Text == v.ToString()) return true;
            int br = (row / 3) * 3, bc = (col / 3) * 3;
            for (int dr = 0; dr < 3; dr++)
                for (int dc = 0; dc < 3; dc++)
                    if ((br + dr != row || bc + dc != col) && cells[br + dr, bc + dc].Text == v.ToString()) return true;
            return false;
        }

        private void ClearConflict(int r, int c)
        { if (!isGiven[r, c] && cells[r, c].BackColor == COLOR_CONFLICT) cells[r, c].BackColor = COLOR_EMPTY; }

        private void SetButtons(bool en) { btnLoad.Enabled = en; btnSolve.Enabled = en; btnClear.Enabled = en; btnValidate.Enabled = en; }

        private void ResetStats()
        { lblBacktrack.Text = "Số lần backtrack:  –"; lblAssign.Text = "Số lần gán biến:  –"; lblNodes.Text = "Nodes đã duyệt:  –"; lblTime.Text = "Thời gian giải:  –"; }
    }
}
