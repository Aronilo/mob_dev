namespace wfaVar20
{
    public partial class Form1 : Form
    {
        int _difficulty =0;
        public Form1()
        {
            InitializeComponent();
            this.Text = "Выбор уровня";
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            _difficulty = 0;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            _difficulty = 1;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            _difficulty = 2;
        }

        private void startGameButton_Click(object sender, EventArgs e)
        {
            GameForm gameForm = new GameForm(_difficulty);
            gameForm.ShowDialog();
        }
    }
}