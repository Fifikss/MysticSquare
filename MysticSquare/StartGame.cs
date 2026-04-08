using System;
using System.Windows.Forms;
namespace MysticSquare
{
    public partial class StartGame : Form
    {
        public string playerName;
        public StartGame() { InitializeComponent(); }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (textBoxName.Text.Trim().Length < 6)
            {
                MessageBox.Show("Имя должно содержать хотя бы 6 символов");
                return;
            }
            playerName = textBoxName.Text.Trim();
            new GameForm(this).Show();
            Hide();
        }

        private void textBoxName_TextChanged(object sender, EventArgs e) =>
            buttonStart.Enabled = textBoxName.Text.Length > 0;
    }
}