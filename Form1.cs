using System;
using System.Linq;
using System.Windows.Forms;

namespace LuckyDrawApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRandomize_Click(object sender, EventArgs e)
        {
            string[] names = textBoxNames.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)
                                              .Where(n => !string.IsNullOrWhiteSpace(n))
                                              .ToArray();

            if (names.Length == 0)
            {
                MessageBox.Show("กรุณากรอกรายชื่อก่อนสุ่ม", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Random rnd = new Random();
            int index = rnd.Next(names.Length);
            string winner = names[index];

            lblWinner.Text = "ผู้โชคดีคือ:\n" + winner;
            MessageBox.Show($"ยินดีด้วย! ผู้โชคดีคือ: {winner}", "ผลการสุ่ม", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textBoxNames.Clear();
            lblWinner.Text = "";
        }
    }
}
