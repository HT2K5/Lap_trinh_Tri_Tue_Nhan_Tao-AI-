namespace AIGames1_Puzzle
{
    partial class PuzzleForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components   = new System.ComponentModel.Container();
            this.lblTitle     = new System.Windows.Forms.Label();
            this.lblHeuristic = new System.Windows.Forms.Label();
            this.grpBoard     = new System.Windows.Forms.GroupBox();
            this.btn0         = new System.Windows.Forms.Button();
            this.btn1         = new System.Windows.Forms.Button();
            this.btn2         = new System.Windows.Forms.Button();
            this.btn3         = new System.Windows.Forms.Button();
            this.btn4         = new System.Windows.Forms.Button();
            this.btn5         = new System.Windows.Forms.Button();
            this.btn6         = new System.Windows.Forms.Button();
            this.btn7         = new System.Windows.Forms.Button();
            this.btn8         = new System.Windows.Forms.Button();
            this.grpControls  = new System.Windows.Forms.GroupBox();
            this.btnShuffle   = new System.Windows.Forms.Button();
            this.btnSolve     = new System.Windows.Forms.Button();
            this.btnStep      = new System.Windows.Forms.Button();
            this.btnReset     = new System.Windows.Forms.Button();
            this.lblSpeed     = new System.Windows.Forms.Label();
            this.trackSpeed   = new System.Windows.Forms.TrackBar();
            this.grpInfo      = new System.Windows.Forms.GroupBox();
            this.lblStepInfo  = new System.Windows.Forms.Label();
            this.lblGInfo     = new System.Windows.Forms.Label();
            this.lblHInfo     = new System.Windows.Forms.Label();
            this.lblFInfo     = new System.Windows.Forms.Label();
            this.lblMoveInfo  = new System.Windows.Forms.Label();
            this.lblNodesInfo = new System.Windows.Forms.Label();
            this.grpLog       = new System.Windows.Forms.GroupBox();
            this.lstLog       = new System.Windows.Forms.ListBox();
            this.animTimer    = new System.Windows.Forms.Timer(this.components);

            this.grpBoard.SuspendLayout();
            this.grpControls.SuspendLayout();
            this.grpInfo.SuspendLayout();
            this.grpLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackSpeed)).BeginInit();
            this.SuspendLayout();

            // Form
            this.Text            = "Bài 1 – 8-Puzzle: A* với Heuristic Manhattan";
            this.ClientSize      = new System.Drawing.Size(760, 570);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor       = System.Drawing.Color.FromArgb(240, 244, 248);
            this.Font            = new System.Drawing.Font("Segoe UI", 9F);

            // lblTitle
            this.lblTitle.AutoSize  = true;
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 80, 160);
            this.lblTitle.Location  = new System.Drawing.Point(12, 12);
            this.lblTitle.Name      = "lblTitle";
            this.lblTitle.Text      = "8-PUZZLE  –  Thuật toán A* (Heuristic: Manhattan Distance)";

            // lblHeuristic
            this.lblHeuristic.AutoSize  = true;
            this.lblHeuristic.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblHeuristic.ForeColor = System.Drawing.Color.Gray;
            this.lblHeuristic.Location  = new System.Drawing.Point(14, 40);
            this.lblHeuristic.Name      = "lblHeuristic";
            this.lblHeuristic.Text      = "h(n) = Σ |row_i - goalRow_i| + |col_i - goalCol_i|   |   f(n) = g(n) + h(n)";

            // ── btn0 (row0,col0) ──
            this.btn0.BackColor = System.Drawing.Color.FromArgb(220, 235, 255);
            this.btn0.Enabled   = false;
            this.btn0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn0.Font      = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.btn0.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.btn0.Location  = new System.Drawing.Point(15, 25);
            this.btn0.Name      = "btn0";
            this.btn0.Size      = new System.Drawing.Size(100, 100);
            this.btn0.TabStop   = false;
            this.btn0.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 200, 230);

            // ── btn1 (row0,col1) ──
            this.btn1.BackColor = System.Drawing.Color.FromArgb(220, 235, 255);
            this.btn1.Enabled   = false;
            this.btn1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn1.Font      = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.btn1.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.btn1.Location  = new System.Drawing.Point(120, 25);
            this.btn1.Name      = "btn1";
            this.btn1.Size      = new System.Drawing.Size(100, 100);
            this.btn1.TabStop   = false;
            this.btn1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 200, 230);

            // ── btn2 (row0,col2) ──
            this.btn2.BackColor = System.Drawing.Color.FromArgb(220, 235, 255);
            this.btn2.Enabled   = false;
            this.btn2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn2.Font      = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.btn2.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.btn2.Location  = new System.Drawing.Point(225, 25);
            this.btn2.Name      = "btn2";
            this.btn2.Size      = new System.Drawing.Size(100, 100);
            this.btn2.TabStop   = false;
            this.btn2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 200, 230);

            // ── btn3 (row1,col0) ──
            this.btn3.BackColor = System.Drawing.Color.FromArgb(220, 235, 255);
            this.btn3.Enabled   = false;
            this.btn3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn3.Font      = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.btn3.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.btn3.Location  = new System.Drawing.Point(15, 130);
            this.btn3.Name      = "btn3";
            this.btn3.Size      = new System.Drawing.Size(100, 100);
            this.btn3.TabStop   = false;
            this.btn3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 200, 230);

            // ── btn4 (row1,col1) ──
            this.btn4.BackColor = System.Drawing.Color.FromArgb(220, 235, 255);
            this.btn4.Enabled   = false;
            this.btn4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn4.Font      = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.btn4.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.btn4.Location  = new System.Drawing.Point(120, 130);
            this.btn4.Name      = "btn4";
            this.btn4.Size      = new System.Drawing.Size(100, 100);
            this.btn4.TabStop   = false;
            this.btn4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 200, 230);

            // ── btn5 (row1,col2) ──
            this.btn5.BackColor = System.Drawing.Color.FromArgb(220, 235, 255);
            this.btn5.Enabled   = false;
            this.btn5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn5.Font      = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.btn5.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.btn5.Location  = new System.Drawing.Point(225, 130);
            this.btn5.Name      = "btn5";
            this.btn5.Size      = new System.Drawing.Size(100, 100);
            this.btn5.TabStop   = false;
            this.btn5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 200, 230);

            // ── btn6 (row2,col0) ──
            this.btn6.BackColor = System.Drawing.Color.FromArgb(220, 235, 255);
            this.btn6.Enabled   = false;
            this.btn6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn6.Font      = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.btn6.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.btn6.Location  = new System.Drawing.Point(15, 235);
            this.btn6.Name      = "btn6";
            this.btn6.Size      = new System.Drawing.Size(100, 100);
            this.btn6.TabStop   = false;
            this.btn6.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 200, 230);

            // ── btn7 (row2,col1) ──
            this.btn7.BackColor = System.Drawing.Color.FromArgb(220, 235, 255);
            this.btn7.Enabled   = false;
            this.btn7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn7.Font      = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.btn7.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.btn7.Location  = new System.Drawing.Point(120, 235);
            this.btn7.Name      = "btn7";
            this.btn7.Size      = new System.Drawing.Size(100, 100);
            this.btn7.TabStop   = false;
            this.btn7.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 200, 230);

            // ── btn8 (row2,col2) ──
            this.btn8.BackColor = System.Drawing.Color.FromArgb(220, 235, 255);
            this.btn8.Enabled   = false;
            this.btn8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn8.Font      = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.btn8.ForeColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.btn8.Location  = new System.Drawing.Point(225, 235);
            this.btn8.Name      = "btn8";
            this.btn8.Size      = new System.Drawing.Size(100, 100);
            this.btn8.TabStop   = false;
            this.btn8.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(180, 200, 230);

            // grpBoard
            this.grpBoard.BackColor = System.Drawing.Color.White;
            this.grpBoard.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpBoard.Location  = new System.Drawing.Point(12, 65);
            this.grpBoard.Name      = "grpBoard";
            this.grpBoard.Size      = new System.Drawing.Size(355, 365);
            this.grpBoard.Text      = "Trạng thái bảng";
            this.grpBoard.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btn0, this.btn1, this.btn2,
                this.btn3, this.btn4, this.btn5,
                this.btn6, this.btn7, this.btn8 });

            // btnShuffle
            this.btnShuffle.BackColor = System.Drawing.Color.FromArgb(52, 120, 200);
            this.btnShuffle.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnShuffle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShuffle.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnShuffle.ForeColor = System.Drawing.Color.White;
            this.btnShuffle.Location  = new System.Drawing.Point(12, 28);
            this.btnShuffle.Name      = "btnShuffle";
            this.btnShuffle.Size      = new System.Drawing.Size(160, 40);
            this.btnShuffle.Text      = "🔀  Xáo trộn";

            // btnSolve
            this.btnSolve.BackColor = System.Drawing.Color.FromArgb(34, 160, 80);
            this.btnSolve.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnSolve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSolve.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSolve.ForeColor = System.Drawing.Color.White;
            this.btnSolve.Location  = new System.Drawing.Point(185, 28);
            this.btnSolve.Name      = "btnSolve";
            this.btnSolve.Size      = new System.Drawing.Size(160, 40);
            this.btnSolve.Text      = "▶  Giải tự động (A*)";

            // btnStep
            this.btnStep.BackColor = System.Drawing.Color.FromArgb(200, 140, 0);
            this.btnStep.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnStep.Enabled   = false;
            this.btnStep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStep.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnStep.ForeColor = System.Drawing.Color.White;
            this.btnStep.Location  = new System.Drawing.Point(12, 78);
            this.btnStep.Name      = "btnStep";
            this.btnStep.Size      = new System.Drawing.Size(160, 36);
            this.btnStep.Text      = "⏭  Bước tiếp theo";

            // btnReset
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(180, 60, 60);
            this.btnReset.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location  = new System.Drawing.Point(185, 78);
            this.btnReset.Name      = "btnReset";
            this.btnReset.Size      = new System.Drawing.Size(160, 36);
            this.btnReset.Text      = "↺  Reset";

            // grpControls
            this.grpControls.BackColor = System.Drawing.Color.White;
            this.grpControls.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpControls.Location  = new System.Drawing.Point(380, 65);
            this.grpControls.Name      = "grpControls";
            this.grpControls.Size      = new System.Drawing.Size(368, 125);
            this.grpControls.Text      = "Điều khiển";
            this.grpControls.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnShuffle, this.btnSolve, this.btnStep, this.btnReset });

            // lblSpeed
            this.lblSpeed.AutoSize = true;
            this.lblSpeed.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSpeed.Location = new System.Drawing.Point(380, 200);
            this.lblSpeed.Name     = "lblSpeed";
            this.lblSpeed.Text     = "Tốc độ hoạt ảnh:";

            // trackSpeed
            this.trackSpeed.LargeChange   = 1;
            this.trackSpeed.Location      = new System.Drawing.Point(380, 220);
            this.trackSpeed.Maximum       = 10;
            this.trackSpeed.Minimum       = 1;
            this.trackSpeed.Name          = "trackSpeed";
            this.trackSpeed.Size          = new System.Drawing.Size(368, 30);
            this.trackSpeed.TickFrequency = 1;
            this.trackSpeed.Value         = 5;

            // Info labels
            this.lblStepInfo.AutoSize  = true;
            this.lblStepInfo.Location  = new System.Drawing.Point(10, 25);
            this.lblStepInfo.Name      = "lblStepInfo";
            this.lblStepInfo.Text      = "Bước hiện tại:  –";

            this.lblGInfo.AutoSize = true;
            this.lblGInfo.Location = new System.Drawing.Point(10, 47);
            this.lblGInfo.Name     = "lblGInfo";
            this.lblGInfo.Text     = "g(n) – Chi phí đã đi:  –";

            this.lblHInfo.AutoSize = true;
            this.lblHInfo.Location = new System.Drawing.Point(10, 69);
            this.lblHInfo.Name     = "lblHInfo";
            this.lblHInfo.Text     = "h(n) – Manhattan heuristic:  –";

            this.lblFInfo.AutoSize = true;
            this.lblFInfo.Location = new System.Drawing.Point(10, 91);
            this.lblFInfo.Name     = "lblFInfo";
            this.lblFInfo.Text     = "f(n) = g+h:  –";

            this.lblMoveInfo.AutoSize = true;
            this.lblMoveInfo.Location = new System.Drawing.Point(10, 113);
            this.lblMoveInfo.Name     = "lblMoveInfo";
            this.lblMoveInfo.Text     = "Hướng di chuyển:  –";

            this.lblNodesInfo.AutoSize = true;
            this.lblNodesInfo.Location = new System.Drawing.Point(10, 135);
            this.lblNodesInfo.Name     = "lblNodesInfo";
            this.lblNodesInfo.Text     = "Nodes đã mở rộng:  –";

            // grpInfo
            this.grpInfo.BackColor = System.Drawing.Color.White;
            this.grpInfo.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpInfo.Location  = new System.Drawing.Point(380, 260);
            this.grpInfo.Name      = "grpInfo";
            this.grpInfo.Size      = new System.Drawing.Size(368, 170);
            this.grpInfo.Text      = "Thông tin A*";
            this.grpInfo.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblStepInfo, this.lblGInfo, this.lblHInfo,
                this.lblFInfo, this.lblMoveInfo, this.lblNodesInfo });

            // lstLog
            this.lstLog.Font                = new System.Drawing.Font("Consolas", 8.5F);
            this.lstLog.HorizontalScrollbar = true;
            this.lstLog.Location            = new System.Drawing.Point(8, 20);
            this.lstLog.Name                = "lstLog";
            this.lstLog.Size                = new System.Drawing.Size(715, 82);

            // grpLog
            this.grpLog.BackColor = System.Drawing.Color.White;
            this.grpLog.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpLog.Location  = new System.Drawing.Point(12, 443);
            this.grpLog.Name      = "grpLog";
            this.grpLog.Size      = new System.Drawing.Size(736, 112);
            this.grpLog.Text      = "Lịch sử bước đi";
            this.grpLog.Controls.Add(this.lstLog);

            // animTimer
            this.animTimer.Interval = 400;

            // Add to Form
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.lblHeuristic,
                this.grpBoard, this.grpControls,
                this.lblSpeed, this.trackSpeed,
                this.grpInfo, this.grpLog });

            this.grpBoard.ResumeLayout(false);
            this.grpControls.ResumeLayout(false);
            this.grpInfo.ResumeLayout(false);
            this.grpLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.trackSpeed)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label    lblTitle;
        private System.Windows.Forms.Label    lblHeuristic;
        private System.Windows.Forms.GroupBox grpBoard;
        private System.Windows.Forms.Button   btn0;
        private System.Windows.Forms.Button   btn1;
        private System.Windows.Forms.Button   btn2;
        private System.Windows.Forms.Button   btn3;
        private System.Windows.Forms.Button   btn4;
        private System.Windows.Forms.Button   btn5;
        private System.Windows.Forms.Button   btn6;
        private System.Windows.Forms.Button   btn7;
        private System.Windows.Forms.Button   btn8;
        private System.Windows.Forms.GroupBox grpControls;
        private System.Windows.Forms.Button   btnShuffle;
        private System.Windows.Forms.Button   btnSolve;
        private System.Windows.Forms.Button   btnStep;
        private System.Windows.Forms.Button   btnReset;
        private System.Windows.Forms.Label    lblSpeed;
        private System.Windows.Forms.TrackBar trackSpeed;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.Label    lblStepInfo;
        private System.Windows.Forms.Label    lblGInfo;
        private System.Windows.Forms.Label    lblHInfo;
        private System.Windows.Forms.Label    lblFInfo;
        private System.Windows.Forms.Label    lblMoveInfo;
        private System.Windows.Forms.Label    lblNodesInfo;
        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.ListBox  lstLog;
        private System.Windows.Forms.Timer    animTimer;
    }
}
