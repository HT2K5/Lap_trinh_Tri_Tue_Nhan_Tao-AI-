using System;
using System.Linq;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace TRITUENHANTAO.BAI_8_Puzzle
{
    public partial class Form1 : Form
    {
        TextBox[] boxes;

        public Form1()
        {
            InitializeComponent();
            boxes = new TextBox[]
            {
                textBox1, textBox2, textBox3,
                textBox4, textBox5, textBox8,
                textBox6, textBox7, textBox9
            };

            comboBox1.Items.Add("BFS");
            comboBox1.Items.Add("DFS");
            comboBox1.Items.Add("Greedy");
            comboBox1.Items.Add("A*");
            comboBox1.SelectedIndex = 0;
        }

        private async void button1_Click_1(object sender, EventArgs e)
        {
            button1.Enabled = false;
            label1.Text = "Đang tìm kiếm...";

            int[] board = new int[9];
            for (int i = 0; i < boxes.Length; i++)
            {
                if (!int.TryParse(boxes[i].Text.Trim(), out board[i]))
                {
                    label1.Text = $"Ô số {i + 1} không hợp lệ! Nhập số từ 0-8.";
                    button1.Enabled = true;
                    return;
                }
            }

            var sorted = board.OrderBy(x => x).ToArray();
            if (!sorted.SequenceEqual(new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8 }))
            {
                label1.Text = "Phải nhập đủ các số từ 0 đến 8, không trùng!";
                button1.Enabled = true;
                return;
            }

            PuzzleState start = new PuzzleState(board);

            if (!start.IsSolvable())
            {
                label1.Text = "Puzzle không giải được!";
                button1.Enabled = true;
                return;
            }

            // ✅ Đọc giá trị comboBox TRƯỚC khi vào Task.Run
            string selectedAlgorithm = comboBox1.SelectedItem.ToString();

            PuzzleState result = null;
            long nodes = 0;
            long time = 0;
            await Task.Run(() =>
            {
                switch (selectedAlgorithm)
                {
                    case "BFS":
                        (result, nodes, time) =
                            TRITUENHANTAO.BAI_8_Puzzle.Search.BFS(start);
                        break;

                    case "DFS":
                        (result, nodes, time) =
                            TRITUENHANTAO.BAI_8_Puzzle.Search.DFS(start);
                        break;

                    case "Greedy":
                        (result, nodes, time) =
                            TRITUENHANTAO.BAI_8_Puzzle.Search.Greedy(start);
                        break;

                    case "A*":
                        (result, nodes, time) =
                            TRITUENHANTAO.BAI_8_Puzzle.Search.AStar(start);
                        break;
                }
        });

            if (result != null)
            {
                int steps = 0;
                var temp = result;
                while (temp.Parent != null)
                {
                    steps++;
                    temp = temp.Parent;
                }
                label1.Text = $"Số bước: {steps} | Node: {nodes} | Thời gian: {time} ms";
            }
            else
            {
                label1.Text = "Không tìm thấy lời giải!";
            }

            button1.Enabled = true;
        }

        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox9_TextChanged(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}