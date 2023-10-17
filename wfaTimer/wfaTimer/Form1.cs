using Timer = System.Windows.Forms.Timer;

namespace wfaTimer
{
    public partial class Form1 : Form
    {
        private const int SEC_MAX = 10;
        private Timer tmUp = new();
        private DateTime startTimerUp;
        private DateTime pauseTimerUp;

        public Form1()
        {
            InitializeComponent();

            tmUp.Interval = 100; // 1sec = 1000 ms
            tmUp.Tick += TmUp_Tick;
            buUp.Click += BuUp_Click;
            buUpPause.Click += BuUpPause_Click;
            pbUpSec.Maximum = SEC_MAX;
            pbUpMs.Maximum = SEC_MAX * 1000;
        }

        private void BuUpPause_Click(object? sender, EventArgs e)
        {
            if (tmUp.Enabled)
            {
                pauseTimerUp = DateTime.Now;
                tmUp.Stop();
            }
            else
            {
                startTimerUp = startTimerUp + (DateTime.Now - pauseTimerUp);
                tmUp.Start();
            }
        }

        private void BuUp_Click(object? sender, EventArgs e)
        {
            tmUp.Enabled = !tmUp.Enabled;
            startTimerUp = DateTime.Now;
            
        }

        private void TmUp_Tick(object? sender, EventArgs e)
        {
            // 1 вариант
            //buUp.Text = (DateTime.Now - startTimerUp).ToString(@"hh\:mm\:ss\.fff");

            var x = (DateTime.Now - startTimerUp);
            if (x.TotalSeconds > SEC_MAX)
            {
                tmUp.Stop();
                x = TimeSpan.FromSeconds(SEC_MAX);
                
            }
            //else
            //{
            //    pbUpSec.Value = x.Seconds;
            //    pbUpMs.Value = x.Milliseconds;
            //}
            buUp.Text = x.ToString(@"hh\:mm\:ss\.fff");
            pbUpSec.Value = (int)x.TotalSeconds;
            pbUpMs.Value = (int)x.TotalMilliseconds;
        }
    }
}