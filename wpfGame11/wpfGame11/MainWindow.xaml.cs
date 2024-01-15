using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using System.Windows.Threading; // for timer


namespace wpfGame11
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        DispatcherTimer gameTimer = new DispatcherTimer(); // timer
        DispatcherTimer speedTimer = new DispatcherTimer(); // timer

        double score; // score
        int gravity = 8; // gravity
        bool gameOver; // game over
        Random random = new Random(); // random

        Rect catHitBox; // hitbox

        int randomNum; // random
        int gameSpeed = 0; // game speed    


        public MainWindow()
        {
            InitializeComponent();
            gameTimer.Tick += MainEventTimer; // timer
            gameTimer.Interval = TimeSpan.FromMilliseconds(20); // timer
            speedTimer.Tick += MainSpeedTimer; // timer
            speedTimer.Interval = TimeSpan.FromSeconds(5); // timer
            Width = 800;

            Start(); // start game

        }

        private void MainSpeedTimer(object? sender, EventArgs e)
        {
            gameSpeed += 1;
            gameTimer.Interval = TimeSpan.FromMilliseconds(20 - gameSpeed);
        }

        private void MainEventTimer(object? sender, EventArgs e)
        {
            scoreText.Content = "Score: " + score; // score
            

            catHitBox = new Rect(Canvas.GetLeft(cat) + 20, Canvas.GetTop(cat), cat.Width - 20, cat.Height - 5); // hitbox

            Canvas.SetTop(cat, Canvas.GetTop(cat) + gravity); // gravity

            if (Canvas.GetTop(cat) < -10 || Canvas.GetTop(cat) > 458) // game over
            {
                End();
            }



            foreach (var x in PlayingField.Children.OfType<Image>()) // obstacles
            {
                

                if ((string)x.Tag == "obs1")
                {
                    Canvas.SetLeft(x, Canvas.GetLeft(x) - 5);

                    if (Canvas.GetLeft(x) < -100)
                    {
                        randomNum = random.Next(-316, -124);

                        Canvas.SetTop(x, randomNum + 517);
                        Canvas.SetLeft(x, 800);
                        score += 0.5;
                    }

                    Rect pipeHitBox = new Rect(Canvas.GetLeft(x), Canvas.GetTop(x), x.Width, x.Height);

                    if (catHitBox.IntersectsWith(pipeHitBox))
                    {
                        End();
                    }
                }
                if ((string)x.Tag == "obs2")
                {
                    Canvas.SetLeft(x, Canvas.GetLeft(x) - 5);

                    if (Canvas.GetLeft(x) < -100)
                    {

                        Canvas.SetTop(x, randomNum);
                        Canvas.SetLeft(x, 800);
                        score += 0.5;
                    }

                    Rect pipeHitBox = new Rect(Canvas.GetLeft(x), Canvas.GetTop(x), x.Width, x.Height);

                    if (catHitBox.IntersectsWith(pipeHitBox))
                    {
                        End();
                    }
                }

            }


        }

        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                cat.RenderTransform = new RotateTransform(-20, cat.Width / 2, cat.Height / 2);
                gravity = -8;
            }
            if (e.Key == Key.R && gameOver == true)
            {
                Start();
            }



        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                cat.RenderTransform = new RotateTransform(5, cat.Width / 2, cat.Height / 2);
                gravity = 8;
            }

        }

        private void Start()
        {
            PlayingField.Focus();

            score = 0;

            gameOver = false;

            Canvas.SetTop(cat, 190);

            gameTimer.Start();
            speedTimer.Start();

            Canvas.SetLeft(firstTop, 186);
            Canvas.SetLeft(firstBottom, 186);
            Canvas.SetLeft(secondTop, 611);
            Canvas.SetLeft(secondBottom, 611);
        }

        private void End()
        {
            gameTimer.Stop();
            speedTimer.Stop();
            gameSpeed = 0;
            gameOver = true;
            scoreText.Content += " Press R to try again";

        }
    }
}