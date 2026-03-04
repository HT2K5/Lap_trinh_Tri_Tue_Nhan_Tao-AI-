using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace TRITUENHANTAO.NGUOIANTHIT
{
    public partial class Form1 : Form
    {
        MissionariesCannibalsProblem problem;

        public Form1()
        {
            InitializeComponent();

            comboAlgo.Items.AddRange(new string[]
            {
                "BFS","DFS","A*","Greedy"
            });

            comboAlgo.SelectedIndex = 0;

            problem = new MissionariesCannibalsProblem();
        }
        private void btnRun_Click(object sender, EventArgs e)
        {
            string algo = comboAlgo.SelectedItem.ToString();
            (List<string> path, int expanded, int generated, long time) result;

            switch (algo)
            {
                case "BFS": result = Search.BFS(problem); break;
                case "DFS": result = Search.DFS(problem); break;
                case "A*": result = Search.AStar(problem); break;
                case "Greedy": result = Search.Greedy(problem); break;
                default: result = Search.BFS(problem); break;
            }

            if (result.path == null)
            {
                MessageBox.Show("Không tìm được lời giải!");
                return;
            }

            // Hiển thị thống kê
            MessageBox.Show(
                $"Số bước: {result.path.Count}\n" +
                $"Expanded: {result.expanded}\n" +
                $"Generated: {result.generated}\n" +
                $"Time: {result.time} ms\n\n" +
                $"Các bước:\n{string.Join("\n", result.path)}");

            // Vẽ trạng thái cuối
            DrawState(problem.InitialState);
        }

        void DrawState(State s)
        {
            panelDraw.Invalidate();
            panelDraw.Paint += (sender, e) =>
            {
                var g = e.Graphics;

                g.DrawString(
                    $"Left: M={s.MLeft} C={s.CLeft}",
                    Font, Brushes.Black, 50, 50);

                g.DrawString(
                    $"Right: M={s.MRight} C={s.CRight}",
                    Font, Brushes.Black, 300, 50);

                g.DrawString(
                    $"Boat: {s.BoatSide}",
                    Font, Brushes.Blue, 200, 100);
            };
        }
    }
}