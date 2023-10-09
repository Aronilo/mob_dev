namespace wfaControlCreate
{
    public partial class Form1 : Form
    {
        private Random rnd = new();
        public Form1()
        {
            InitializeComponent();

            this.MouseDown += Form1_MouseDown;
        }

        private void Form1_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                //Label myLabel = new Label();
                //var myLabel = new Label();
                Label myLabel = new();
                myLabel.Location = e.Location;
                myLabel.Text = $"{(e.X, e.Y)}";
                myLabel.BackColor = Color.FromArgb(192, 192, 255);
                this.Controls.Add(myLabel);
            }

            if (e.Button == MouseButtons.Right)
            {
                for (int i = 0; i < 10; i++)
                {
                    Label myLabel = new();
                    myLabel.Location = new Point(rnd.Next(this.ClientSize.Width), rnd.Next(this.ClientSize.Height));
                    myLabel.Text = $"{(myLabel.Location.X, myLabel.Location.Y)}";
                    myLabel.BackColor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
                    this.Controls.Add(myLabel);
                }
            }

            if (e.Button == MouseButtons.Middle)
            {
                this.Controls.Clear();
            }
            this.Text = $"{Application.ProductName}: count {this.Controls.Count}";
        }
    }
}