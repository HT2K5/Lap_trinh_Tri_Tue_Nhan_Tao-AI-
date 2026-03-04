namespace TRITUENHANTAO.NGUOIANTHIT
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            comboAlgo = new ComboBox();
            btnRun = new Button();
            lblSteps = new Label();
            lblExpanded = new Label();
            lblGenerated = new Label();
            lblTime = new Label();
            panelDraw = new Panel();
            SuspendLayout();
            // 
            // comboAlgo
            // 
            comboAlgo.FormattingEnabled = true;
            comboAlgo.Location = new Point(520, 129);
            comboAlgo.Name = "comboAlgo";
            comboAlgo.Size = new Size(151, 28);
            comboAlgo.TabIndex = 0;
            // 
            // btnRun
            // 
            btnRun.Location = new Point(582, 270);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(94, 29);
            btnRun.TabIndex = 1;
            btnRun.Text = "button1";
            btnRun.UseVisualStyleBackColor = true;
            btnRun.Click += btnRun_Click;
            // 
            // lblSteps
            // 
            lblSteps.AutoSize = true;
            lblSteps.Location = new Point(851, 163);
            lblSteps.Name = "lblSteps";
            lblSteps.Size = new Size(50, 20);
            lblSteps.TabIndex = 3;
            lblSteps.Text = "label1";
            // 
            // lblExpanded
            // 
            lblExpanded.AutoSize = true;
            lblExpanded.Location = new Point(740, 358);
            lblExpanded.Name = "lblExpanded";
            lblExpanded.Size = new Size(50, 20);
            lblExpanded.TabIndex = 4;
            lblExpanded.Text = "label2";
            // 
            // lblGenerated
            // 
            lblGenerated.AutoSize = true;
            lblGenerated.Location = new Point(1048, 181);
            lblGenerated.Name = "lblGenerated";
            lblGenerated.Size = new Size(50, 20);
            lblGenerated.TabIndex = 5;
            lblGenerated.Text = "label3";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(1013, 378);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(50, 20);
            lblTime.TabIndex = 6;
            lblTime.Text = "label4";
            // 
            // panelDraw
            // 
            panelDraw.Location = new Point(67, 228);
            panelDraw.Name = "panelDraw";
            panelDraw.Size = new Size(474, 301);
            panelDraw.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1531, 737);
            Controls.Add(panelDraw);
            Controls.Add(lblTime);
            Controls.Add(lblGenerated);
            Controls.Add(lblExpanded);
            Controls.Add(lblSteps);
            Controls.Add(btnRun);
            Controls.Add(comboAlgo);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox comboAlgo;
        private Button btnRun;
        private Label lblSteps;
        private Label lblExpanded;
        private Label lblGenerated;
        private Label lblTime;
        private Panel panelDraw;
    }
}