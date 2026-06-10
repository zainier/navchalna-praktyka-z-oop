namespace WinFormsApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void greetButton_Click(object sender, EventArgs e)
        {
            string name = nameTextBox.Text.Trim();

            MessageBox.Show(
                string.IsNullOrEmpty(name) ? "Вітаю!" : $"Вітаю, {name}!",
                "Привітання",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
