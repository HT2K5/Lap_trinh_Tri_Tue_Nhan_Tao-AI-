namespace AIGames2_Sudoku
{
    partial class SudokuForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle     = new System.Windows.Forms.Label();
            this.lblDesc      = new System.Windows.Forms.Label();
            this.pnlGrid      = new System.Windows.Forms.Panel();
            this.grpControls  = new System.Windows.Forms.GroupBox();
            this.lblPuzzle    = new System.Windows.Forms.Label();
            this.cmbPuzzle    = new System.Windows.Forms.ComboBox();
            this.btnLoad      = new System.Windows.Forms.Button();
            this.btnSolve     = new System.Windows.Forms.Button();
            this.btnValidate  = new System.Windows.Forms.Button();
            this.btnClear     = new System.Windows.Forms.Button();
            this.lblStatus    = new System.Windows.Forms.Label();
            this.grpStats     = new System.Windows.Forms.GroupBox();
            this.lblBacktrack = new System.Windows.Forms.Label();
            this.lblAssign    = new System.Windows.Forms.Label();
            this.lblNodes     = new System.Windows.Forms.Label();
            this.lblTime      = new System.Windows.Forms.Label();

            // ── 81 TextBoxes (r0c0 … r8c8) ───────────
            this.r0c0 = new System.Windows.Forms.TextBox(); this.r0c1 = new System.Windows.Forms.TextBox(); this.r0c2 = new System.Windows.Forms.TextBox();
            this.r0c3 = new System.Windows.Forms.TextBox(); this.r0c4 = new System.Windows.Forms.TextBox(); this.r0c5 = new System.Windows.Forms.TextBox();
            this.r0c6 = new System.Windows.Forms.TextBox(); this.r0c7 = new System.Windows.Forms.TextBox(); this.r0c8 = new System.Windows.Forms.TextBox();

            this.r1c0 = new System.Windows.Forms.TextBox(); this.r1c1 = new System.Windows.Forms.TextBox(); this.r1c2 = new System.Windows.Forms.TextBox();
            this.r1c3 = new System.Windows.Forms.TextBox(); this.r1c4 = new System.Windows.Forms.TextBox(); this.r1c5 = new System.Windows.Forms.TextBox();
            this.r1c6 = new System.Windows.Forms.TextBox(); this.r1c7 = new System.Windows.Forms.TextBox(); this.r1c8 = new System.Windows.Forms.TextBox();

            this.r2c0 = new System.Windows.Forms.TextBox(); this.r2c1 = new System.Windows.Forms.TextBox(); this.r2c2 = new System.Windows.Forms.TextBox();
            this.r2c3 = new System.Windows.Forms.TextBox(); this.r2c4 = new System.Windows.Forms.TextBox(); this.r2c5 = new System.Windows.Forms.TextBox();
            this.r2c6 = new System.Windows.Forms.TextBox(); this.r2c7 = new System.Windows.Forms.TextBox(); this.r2c8 = new System.Windows.Forms.TextBox();

            this.r3c0 = new System.Windows.Forms.TextBox(); this.r3c1 = new System.Windows.Forms.TextBox(); this.r3c2 = new System.Windows.Forms.TextBox();
            this.r3c3 = new System.Windows.Forms.TextBox(); this.r3c4 = new System.Windows.Forms.TextBox(); this.r3c5 = new System.Windows.Forms.TextBox();
            this.r3c6 = new System.Windows.Forms.TextBox(); this.r3c7 = new System.Windows.Forms.TextBox(); this.r3c8 = new System.Windows.Forms.TextBox();

            this.r4c0 = new System.Windows.Forms.TextBox(); this.r4c1 = new System.Windows.Forms.TextBox(); this.r4c2 = new System.Windows.Forms.TextBox();
            this.r4c3 = new System.Windows.Forms.TextBox(); this.r4c4 = new System.Windows.Forms.TextBox(); this.r4c5 = new System.Windows.Forms.TextBox();
            this.r4c6 = new System.Windows.Forms.TextBox(); this.r4c7 = new System.Windows.Forms.TextBox(); this.r4c8 = new System.Windows.Forms.TextBox();

            this.r5c0 = new System.Windows.Forms.TextBox(); this.r5c1 = new System.Windows.Forms.TextBox(); this.r5c2 = new System.Windows.Forms.TextBox();
            this.r5c3 = new System.Windows.Forms.TextBox(); this.r5c4 = new System.Windows.Forms.TextBox(); this.r5c5 = new System.Windows.Forms.TextBox();
            this.r5c6 = new System.Windows.Forms.TextBox(); this.r5c7 = new System.Windows.Forms.TextBox(); this.r5c8 = new System.Windows.Forms.TextBox();

            this.r6c0 = new System.Windows.Forms.TextBox(); this.r6c1 = new System.Windows.Forms.TextBox(); this.r6c2 = new System.Windows.Forms.TextBox();
            this.r6c3 = new System.Windows.Forms.TextBox(); this.r6c4 = new System.Windows.Forms.TextBox(); this.r6c5 = new System.Windows.Forms.TextBox();
            this.r6c6 = new System.Windows.Forms.TextBox(); this.r6c7 = new System.Windows.Forms.TextBox(); this.r6c8 = new System.Windows.Forms.TextBox();

            this.r7c0 = new System.Windows.Forms.TextBox(); this.r7c1 = new System.Windows.Forms.TextBox(); this.r7c2 = new System.Windows.Forms.TextBox();
            this.r7c3 = new System.Windows.Forms.TextBox(); this.r7c4 = new System.Windows.Forms.TextBox(); this.r7c5 = new System.Windows.Forms.TextBox();
            this.r7c6 = new System.Windows.Forms.TextBox(); this.r7c7 = new System.Windows.Forms.TextBox(); this.r7c8 = new System.Windows.Forms.TextBox();

            this.r8c0 = new System.Windows.Forms.TextBox(); this.r8c1 = new System.Windows.Forms.TextBox(); this.r8c2 = new System.Windows.Forms.TextBox();
            this.r8c3 = new System.Windows.Forms.TextBox(); this.r8c4 = new System.Windows.Forms.TextBox(); this.r8c5 = new System.Windows.Forms.TextBox();
            this.r8c6 = new System.Windows.Forms.TextBox(); this.r8c7 = new System.Windows.Forms.TextBox(); this.r8c8 = new System.Windows.Forms.TextBox();

            this.pnlGrid.SuspendLayout();
            this.grpControls.SuspendLayout();
            this.grpStats.SuspendLayout();
            this.SuspendLayout();

            // Form
            this.Text            = "Bài 2 – Sudoku: CSP + MRV + Forward Checking";
            this.ClientSize      = new System.Drawing.Size(840, 590);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor       = System.Drawing.Color.FromArgb(240, 244, 248);
            this.Font            = new System.Drawing.Font("Segoe UI", 9F);

            // lblTitle
            this.lblTitle.AutoSize  = true;
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(20, 100, 60);
            this.lblTitle.Location  = new System.Drawing.Point(12, 10);
            this.lblTitle.Text      = "SUDOKU  –  CSP + MRV + LCV + Forward Checking";

            // lblDesc
            this.lblDesc.AutoSize  = true;
            this.lblDesc.Font      = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblDesc.ForeColor = System.Drawing.Color.Gray;
            this.lblDesc.Location  = new System.Drawing.Point(14, 36);
            this.lblDesc.Text      = "MRV: ô ít lựa chọn nhất  |  LCV: giá trị ít ràng buộc nhất  |  Forward Checking: cập nhật domain sớm";

            // ── pnlGrid ───────────────────────────────
            this.pnlGrid.BackColor   = System.Drawing.Color.FromArgb(60, 60, 60);
            this.pnlGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGrid.Location    = new System.Drawing.Point(12, 58);
            this.pnlGrid.Name        = "pnlGrid";
            this.pnlGrid.Size        = new System.Drawing.Size(470, 470);

            // ── Position all 81 TextBoxes ─────────────
            // Each cell: 48×48.  Extra 3px gap between each 3×3 box.
            // x = 3 + col*(48+1) + (col/3)*3
            // y = 3 + row*(48+1) + (row/3)*3
            SetCell(this.r0c0, 0, 0); SetCell(this.r0c1, 0, 1); SetCell(this.r0c2, 0, 2);
            SetCell(this.r0c3, 0, 3); SetCell(this.r0c4, 0, 4); SetCell(this.r0c5, 0, 5);
            SetCell(this.r0c6, 0, 6); SetCell(this.r0c7, 0, 7); SetCell(this.r0c8, 0, 8);

            SetCell(this.r1c0, 1, 0); SetCell(this.r1c1, 1, 1); SetCell(this.r1c2, 1, 2);
            SetCell(this.r1c3, 1, 3); SetCell(this.r1c4, 1, 4); SetCell(this.r1c5, 1, 5);
            SetCell(this.r1c6, 1, 6); SetCell(this.r1c7, 1, 7); SetCell(this.r1c8, 1, 8);

            SetCell(this.r2c0, 2, 0); SetCell(this.r2c1, 2, 1); SetCell(this.r2c2, 2, 2);
            SetCell(this.r2c3, 2, 3); SetCell(this.r2c4, 2, 4); SetCell(this.r2c5, 2, 5);
            SetCell(this.r2c6, 2, 6); SetCell(this.r2c7, 2, 7); SetCell(this.r2c8, 2, 8);

            SetCell(this.r3c0, 3, 0); SetCell(this.r3c1, 3, 1); SetCell(this.r3c2, 3, 2);
            SetCell(this.r3c3, 3, 3); SetCell(this.r3c4, 3, 4); SetCell(this.r3c5, 3, 5);
            SetCell(this.r3c6, 3, 6); SetCell(this.r3c7, 3, 7); SetCell(this.r3c8, 3, 8);

            SetCell(this.r4c0, 4, 0); SetCell(this.r4c1, 4, 1); SetCell(this.r4c2, 4, 2);
            SetCell(this.r4c3, 4, 3); SetCell(this.r4c4, 4, 4); SetCell(this.r4c5, 4, 5);
            SetCell(this.r4c6, 4, 6); SetCell(this.r4c7, 4, 7); SetCell(this.r4c8, 4, 8);

            SetCell(this.r5c0, 5, 0); SetCell(this.r5c1, 5, 1); SetCell(this.r5c2, 5, 2);
            SetCell(this.r5c3, 5, 3); SetCell(this.r5c4, 5, 4); SetCell(this.r5c5, 5, 5);
            SetCell(this.r5c6, 5, 6); SetCell(this.r5c7, 5, 7); SetCell(this.r5c8, 5, 8);

            SetCell(this.r6c0, 6, 0); SetCell(this.r6c1, 6, 1); SetCell(this.r6c2, 6, 2);
            SetCell(this.r6c3, 6, 3); SetCell(this.r6c4, 6, 4); SetCell(this.r6c5, 6, 5);
            SetCell(this.r6c6, 6, 6); SetCell(this.r6c7, 6, 7); SetCell(this.r6c8, 6, 8);

            SetCell(this.r7c0, 7, 0); SetCell(this.r7c1, 7, 1); SetCell(this.r7c2, 7, 2);
            SetCell(this.r7c3, 7, 3); SetCell(this.r7c4, 7, 4); SetCell(this.r7c5, 7, 5);
            SetCell(this.r7c6, 7, 6); SetCell(this.r7c7, 7, 7); SetCell(this.r7c8, 7, 8);

            SetCell(this.r8c0, 8, 0); SetCell(this.r8c1, 8, 1); SetCell(this.r8c2, 8, 2);
            SetCell(this.r8c3, 8, 3); SetCell(this.r8c4, 8, 4); SetCell(this.r8c5, 8, 5);
            SetCell(this.r8c6, 8, 6); SetCell(this.r8c7, 8, 7); SetCell(this.r8c8, 8, 8);

            this.pnlGrid.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.r0c0, this.r0c1, this.r0c2, this.r0c3, this.r0c4, this.r0c5, this.r0c6, this.r0c7, this.r0c8,
                this.r1c0, this.r1c1, this.r1c2, this.r1c3, this.r1c4, this.r1c5, this.r1c6, this.r1c7, this.r1c8,
                this.r2c0, this.r2c1, this.r2c2, this.r2c3, this.r2c4, this.r2c5, this.r2c6, this.r2c7, this.r2c8,
                this.r3c0, this.r3c1, this.r3c2, this.r3c3, this.r3c4, this.r3c5, this.r3c6, this.r3c7, this.r3c8,
                this.r4c0, this.r4c1, this.r4c2, this.r4c3, this.r4c4, this.r4c5, this.r4c6, this.r4c7, this.r4c8,
                this.r5c0, this.r5c1, this.r5c2, this.r5c3, this.r5c4, this.r5c5, this.r5c6, this.r5c7, this.r5c8,
                this.r6c0, this.r6c1, this.r6c2, this.r6c3, this.r6c4, this.r6c5, this.r6c6, this.r6c7, this.r6c8,
                this.r7c0, this.r7c1, this.r7c2, this.r7c3, this.r7c4, this.r7c5, this.r7c6, this.r7c7, this.r7c8,
                this.r8c0, this.r8c1, this.r8c2, this.r8c3, this.r8c4, this.r8c5, this.r8c6, this.r8c7, this.r8c8 });

            // lblPuzzle
            this.lblPuzzle.AutoSize = true;
            this.lblPuzzle.Location = new System.Drawing.Point(10, 26);
            this.lblPuzzle.Text     = "Chọn puzzle mẫu:";

            // cmbPuzzle
            this.cmbPuzzle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPuzzle.Location      = new System.Drawing.Point(10, 46);
            this.cmbPuzzle.Name          = "cmbPuzzle";
            this.cmbPuzzle.Size          = new System.Drawing.Size(318, 24);
            this.cmbPuzzle.Items.AddRange(new object[] { "Easy – Puzzle 1", "Medium – Puzzle 2", "Hard – Arto Inkala" });
            this.cmbPuzzle.SelectedIndex = 0;

            // btnLoad
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(52, 120, 200);
            this.btnLoad.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLoad.ForeColor = System.Drawing.Color.White;
            this.btnLoad.Location  = new System.Drawing.Point(10, 82);
            this.btnLoad.Name      = "btnLoad";
            this.btnLoad.Size      = new System.Drawing.Size(148, 38);
            this.btnLoad.Text      = "📋  Tải puzzle";

            // btnSolve
            this.btnSolve.BackColor = System.Drawing.Color.FromArgb(34, 160, 80);
            this.btnSolve.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnSolve.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSolve.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSolve.ForeColor = System.Drawing.Color.White;
            this.btnSolve.Location  = new System.Drawing.Point(170, 82);
            this.btnSolve.Name      = "btnSolve";
            this.btnSolve.Size      = new System.Drawing.Size(148, 38);
            this.btnSolve.Text      = "▶  Giải (CSP)";

            // btnValidate
            this.btnValidate.BackColor = System.Drawing.Color.FromArgb(160, 100, 0);
            this.btnValidate.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnValidate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnValidate.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnValidate.ForeColor = System.Drawing.Color.White;
            this.btnValidate.Location  = new System.Drawing.Point(10, 130);
            this.btnValidate.Name      = "btnValidate";
            this.btnValidate.Size      = new System.Drawing.Size(148, 36);
            this.btnValidate.Text      = "✔  Kiểm tra";

            // btnClear
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(180, 60, 60);
            this.btnClear.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location  = new System.Drawing.Point(170, 130);
            this.btnClear.Name      = "btnClear";
            this.btnClear.Size      = new System.Drawing.Size(148, 36);
            this.btnClear.Text      = "↺  Xóa";

            // lblStatus
            this.lblStatus.Font      = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(60, 60, 80);
            this.lblStatus.Location  = new System.Drawing.Point(10, 175);
            this.lblStatus.Name      = "lblStatus";
            this.lblStatus.Size      = new System.Drawing.Size(318, 22);
            this.lblStatus.Text      = "Tải puzzle rồi nhấn Giải.";

            // grpControls
            this.grpControls.BackColor = System.Drawing.Color.White;
            this.grpControls.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpControls.Location  = new System.Drawing.Point(494, 58);
            this.grpControls.Name      = "grpControls";
            this.grpControls.Size      = new System.Drawing.Size(340, 210);
            this.grpControls.Text      = "Điều khiển";
            this.grpControls.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblPuzzle, this.cmbPuzzle,
                this.btnLoad, this.btnSolve, this.btnValidate, this.btnClear,
                this.lblStatus });

            // Stats labels
            this.lblBacktrack.AutoSize = true;
            this.lblBacktrack.Location = new System.Drawing.Point(10, 24);
            this.lblBacktrack.Text     = "Số lần backtrack:  –";

            this.lblAssign.AutoSize = true;
            this.lblAssign.Location = new System.Drawing.Point(10, 46);
            this.lblAssign.Text     = "Số lần gán biến:  –";

            this.lblNodes.AutoSize = true;
            this.lblNodes.Location = new System.Drawing.Point(10, 68);
            this.lblNodes.Text     = "Nodes đã duyệt:  –";

            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(10, 90);
            this.lblTime.Text     = "Thời gian giải:  –";

            // grpStats
            this.grpStats.BackColor = System.Drawing.Color.White;
            this.grpStats.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpStats.Location  = new System.Drawing.Point(494, 280);
            this.grpStats.Name      = "grpStats";
            this.grpStats.Size      = new System.Drawing.Size(340, 120);
            this.grpStats.Text      = "Thống kê CSP";
            this.grpStats.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblBacktrack, this.lblAssign, this.lblNodes, this.lblTime });

            // Add to form
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.lblDesc,
                this.pnlGrid, this.grpControls, this.grpStats });

            this.pnlGrid.ResumeLayout(false);
            this.grpControls.ResumeLayout(false);
            this.grpStats.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // Helper: set common TextBox properties + position
        private void SetCell(System.Windows.Forms.TextBox tb, int row, int col)
        {
            int cw = 48, ch = 48;
            int x = 3 + col * (cw + 1) + (col / 3) * 3;
            int y = 3 + row * (ch + 1) + (row / 3) * 3;
            tb.BackColor   = System.Drawing.Color.White;
            tb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            tb.Font        = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            tb.Location    = new System.Drawing.Point(x, y);
            tb.MaxLength   = 1;
            tb.Name        = $"r{row}c{col}";
            tb.Size        = new System.Drawing.Size(cw, ch);
            tb.TextAlign   = System.Windows.Forms.HorizontalAlignment.Center;
        }

        #endregion

        private System.Windows.Forms.Label    lblTitle, lblDesc;
        private System.Windows.Forms.Panel    pnlGrid;
        private System.Windows.Forms.GroupBox grpControls, grpStats;
        private System.Windows.Forms.Label    lblPuzzle, lblStatus;
        private System.Windows.Forms.ComboBox cmbPuzzle;
        private System.Windows.Forms.Button   btnLoad, btnSolve, btnValidate, btnClear;
        private System.Windows.Forms.Label    lblBacktrack, lblAssign, lblNodes, lblTime;

        // 81 TextBoxes
        private System.Windows.Forms.TextBox r0c0, r0c1, r0c2, r0c3, r0c4, r0c5, r0c6, r0c7, r0c8;
        private System.Windows.Forms.TextBox r1c0, r1c1, r1c2, r1c3, r1c4, r1c5, r1c6, r1c7, r1c8;
        private System.Windows.Forms.TextBox r2c0, r2c1, r2c2, r2c3, r2c4, r2c5, r2c6, r2c7, r2c8;
        private System.Windows.Forms.TextBox r3c0, r3c1, r3c2, r3c3, r3c4, r3c5, r3c6, r3c7, r3c8;
        private System.Windows.Forms.TextBox r4c0, r4c1, r4c2, r4c3, r4c4, r4c5, r4c6, r4c7, r4c8;
        private System.Windows.Forms.TextBox r5c0, r5c1, r5c2, r5c3, r5c4, r5c5, r5c6, r5c7, r5c8;
        private System.Windows.Forms.TextBox r6c0, r6c1, r6c2, r6c3, r6c4, r6c5, r6c6, r6c7, r6c8;
        private System.Windows.Forms.TextBox r7c0, r7c1, r7c2, r7c3, r7c4, r7c5, r7c6, r7c7, r7c8;
        private System.Windows.Forms.TextBox r8c0, r8c1, r8c2, r8c3, r8c4, r8c5, r8c6, r8c7, r8c8;
    }
}
