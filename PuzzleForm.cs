using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AIGames1_Puzzle
{
    public partial class PuzzleForm : Form
    {
        private static readonly int[] GOAL = { 1, 2, 3, 4, 5, 6, 7, 8, 0 };

        private static readonly Color COLOR_EMPTY   = Color.FromArgb(240, 244, 248);
        private static readonly Color COLOR_CORRECT = Color.FromArgb(180, 240, 200);
        private static readonly Color COLOR_WRONG   = Color.FromArgb(255, 220, 210);
        private static readonly Color COLOR_MOVED   = Color.FromArgb(255, 250, 180);

        private List<PuzzleNode> solutionPath;
        private int currentStep = 0;
        private bool isSolving  = false;

        private readonly AStarSolver solver = new AStarSolver();
        private readonly Random rng = new Random();
        private int[] initialBoard;

        // Map index → button, để code-behind không cần biết tên btn0..btn8
        private Button[] btnCells;

        public PuzzleForm()
        {
            InitializeComponent();

            // Sau InitializeComponent mới gán mảng
            btnCells = new Button[] { btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8 };

            btnShuffle.Click        += BtnShuffle_Click;
            btnSolve.Click          += BtnSolve_Click;
            btnStep.Click           += BtnStep_Click;
            btnReset.Click          += BtnReset_Click;
            trackSpeed.ValueChanged += TrackSpeed_ValueChanged;
            animTimer.Tick          += AnimTimer_Tick;

            LoadBoard(new int[] { 1, 2, 3, 4, 0, 6, 7, 5, 8 });
        }

        // ── Event Handlers ────────────────────────────

        private void BtnShuffle_Click(object sender, EventArgs e)
        {
            StopAnimation();
            LoadBoard(GenerateSolvableBoard());
            ClearLog();
            AddLog("🔀 Đã xáo trộn bảng mới.");
        }

        private async void BtnSolve_Click(object sender, EventArgs e)
        {
            if (isSolving) return;
            StopAnimation();

            if (!AStarSolver.IsSolvable(initialBoard))
            {
                MessageBox.Show("Bảng hiện tại không có lời giải!",
                    "Không giải được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isSolving = true;
            SetButtons(false);
            AddLog("⏳ Đang chạy A*...");

            solutionPath = await Task.Run(() => solver.Solve(initialBoard));
            isSolving    = false;

            if (solutionPath == null)
            {
                AddLog("❌ Không tìm thấy lời giải.");
                SetButtons(true);
                return;
            }

            AddLog($"✅ Tìm thấy lời giải: {solutionPath.Count - 1} bước");
            AddLog($"   Nodes đã mở rộng: {solver.NodesExplored}");

            currentStep = 0;
            UpdateAnimSpeed();
            animTimer.Start();
            btnStep.Enabled = true;
        }

        private void BtnStep_Click(object sender, EventArgs e)
        {
            if (solutionPath == null || currentStep >= solutionPath.Count) return;
            animTimer.Stop();
            ShowStep(currentStep++);
            if (currentStep >= solutionPath.Count)
            {
                btnStep.Enabled = false;
                AddLog("🏁 Đã hiển thị hết lời giải.");
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            StopAnimation();
            if (initialBoard != null) LoadBoard(initialBoard);
            ClearLog();
            AddLog("↺ Đã reset.");
        }

        private void TrackSpeed_ValueChanged(object sender, EventArgs e)
        {
            if (animTimer.Enabled) UpdateAnimSpeed();
        }

        private void AnimTimer_Tick(object sender, EventArgs e)
        {
            if (solutionPath == null || currentStep >= solutionPath.Count)
            {
                animTimer.Stop();
                btnStep.Enabled = false;
                SetButtons(true);
                AddLog("🏁 Hoạt ảnh hoàn thành!");
                return;
            }
            ShowStep(currentStep++);
        }

        // ── Core ─────────────────────────────────────

        private void LoadBoard(int[] board)
        {
            initialBoard = (int[])board.Clone();
            solutionPath = null;
            currentStep  = 0;
            RenderBoard(board, -1);
            UpdateInfoPanel(null);
            SetButtons(true);
            btnStep.Enabled = false;
        }

        private void ShowStep(int stepIndex)
        {
            var node    = solutionPath[stepIndex];
            int movedIdx = -1;
            if (stepIndex > 0)
            {
                var prev = solutionPath[stepIndex - 1].Board;
                for (int i = 0; i < 9; i++)
                    if (node.Board[i] != prev[i] && node.Board[i] != 0) { movedIdx = i; break; }
            }
            RenderBoard(node.Board, movedIdx);
            UpdateInfoPanel(node);
            AddLog($"  Bước {stepIndex}/{solutionPath.Count - 1}  [{node.Move}]" +
                   $"  g={node.G}  h={node.H}  f={node.F}");
        }

        private void RenderBoard(int[] board, int highlightIdx)
        {
            for (int i = 0; i < 9; i++)
            {
                int val = board[i];
                if (val == 0)
                {
                    btnCells[i].Text      = "";
                    btnCells[i].BackColor = COLOR_EMPTY;
                }
                else
                {
                    btnCells[i].Text = val.ToString();
                    if (i == highlightIdx)
                        btnCells[i].BackColor = COLOR_MOVED;
                    else if (val == GOAL[i])
                        btnCells[i].BackColor = COLOR_CORRECT;
                    else
                        btnCells[i].BackColor = COLOR_WRONG;
                }
            }
        }

        private void UpdateInfoPanel(PuzzleNode node)
        {
            if (node == null || solutionPath == null)
            {
                lblStepInfo.Text  = "Bước hiện tại:  –";
                lblGInfo.Text     = "g(n) – Chi phí đã đi:  –";
                lblHInfo.Text     = "h(n) – Manhattan heuristic:  –";
                lblFInfo.Text     = "f(n) = g+h:  –";
                lblMoveInfo.Text  = "Hướng di chuyển:  –";
                lblNodesInfo.Text = "Nodes đã mở rộng:  –";
                return;
            }
            int total = solutionPath.Count - 1;
            lblStepInfo.Text  = $"Bước hiện tại:  {node.G} / {total}";
            lblGInfo.Text     = $"g(n) – Chi phí đã đi:  {node.G}";
            lblHInfo.Text     = $"h(n) – Manhattan heuristic:  {node.H}";
            lblFInfo.Text     = $"f(n) = g+h:  {node.F}";
            lblMoveInfo.Text  = $"Hướng di chuyển:  {node.Move}";
            lblNodesInfo.Text = $"Nodes đã mở rộng:  {solver.NodesExplored}";
        }

        // ── Helpers ───────────────────────────────────

        private int[] GenerateSolvableBoard()
        {
            int[] board;
            do
            {
                board = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8 };
                for (int i = 8; i > 0; i--)
                {
                    int j = rng.Next(i + 1);
                    int tmp = board[i]; board[i] = board[j]; board[j] = tmp;
                }
            } while (!AStarSolver.IsSolvable(board) || IsGoal(board));
            return board;
        }

        private bool IsGoal(int[] board)
        {
            for (int i = 0; i < 9; i++)
                if (board[i] != GOAL[i]) return false;
            return true;
        }

        private void StopAnimation()
        {
            animTimer.Stop();
            isSolving = false;
            SetButtons(true);
        }

        private void SetButtons(bool enabled)
        {
            btnShuffle.Enabled = enabled;
            btnSolve.Enabled   = enabled;
            btnReset.Enabled   = enabled;
        }

        private void UpdateAnimSpeed() =>
            animTimer.Interval = 1100 - trackSpeed.Value * 100;

        private void AddLog(string msg)
        {
            lstLog.Items.Add(msg);
            lstLog.SelectedIndex = lstLog.Items.Count - 1;
            lstLog.SelectedIndex = -1;
        }

        private void ClearLog() => lstLog.Items.Clear();
    }
}
