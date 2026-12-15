using System.Diagnostics.Eventing.Reader;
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
using System.Windows.Shell;
using System.Windows.Threading;

namespace FlappyBird
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private DispatcherTimer csoTimer;
        private bool space = false;
        private double speed = -4.5;
        private int csoTick = 101;
        private Dictionary<Rectangle,Rectangle> csovek = new Dictionary<Rectangle, Rectangle>();
        private int score = 0;
        private int highscore = 0;

        public MainWindow()
        {
            InitializeComponent();
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(20);
            timer.Tick += Timer_Tick;
            csoTimer = new DispatcherTimer();
            csoTimer.Interval = TimeSpan.FromMilliseconds(20);
            csoTimer.Tick += CsoTimer_Tick;
        }

        private void Normal()
        {
            cnv_menu.Visibility = Visibility.Hidden;
            cnv_normal.Visibility = Visibility.Visible;
            timer.Start();
            csoTimer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            double y = Canvas.GetTop(bird);
            double szorzo = 1;
            if (y < 160 && y > -220)
            {
                if (!space)
                {
                    if (speed < 0)
                    {
                        Canvas.SetTop(bird, y - ((speed * szorzo) * (speed * szorzo)));
                        speed += 0.5;
                    }
                    else
                    {
                        Canvas.SetTop(bird, y + ((speed * szorzo) * (speed * szorzo)));
                        speed += 0.3;
                    }
                }
                else
                {
                    timer.Stop();
                    JumpReset();
                }
            }
            else
            {
                timer.Stop();
                GameOver(y);
            }
        }

        private void CsoTimer_Tick(object sender, EventArgs e)
        {
            if (csoTick >= 100)
            {
                CsoCsinalo();
                csoTick = 0;

            }
            else
            {
                csoTick++;
                foreach (var item in csovek)
                {
                    double x = Canvas.GetLeft(item.Key);
                    if (x <= -450)
                    {
                        score++;
                        tb_score.Text = "Score: " + score;
                        cnv_normal.Children.Remove(item.Key);
                        cnv_normal.Children.Remove(item.Value);
                        csovek.Remove(item.Key);
                    }
                    else
                    {
                        Canvas.SetLeft(item.Key, x - 5);
                        Canvas.SetLeft(item.Value, x - 5);
                    }
                    Rect birdRect = new Rect(Canvas.GetLeft(bird), Canvas.GetTop(bird), bird.Width, bird.Height);
                    Rect cso1Rect = new Rect(Canvas.GetLeft(item.Key), Canvas.GetTop(item.Key), item.Key.Width, item.Key.Height);
                    Rect cso2Rect = new Rect(Canvas.GetLeft(item.Value), Canvas.GetTop(item.Value), item.Value.Width, item.Value.Height);
                    
                    if (birdRect.IntersectsWith(cso1Rect) || birdRect.IntersectsWith(cso2Rect))
                    {
                        GameOver(Canvas.GetTop(bird));
                    }
                }
            }
        }

        private void CsoCsinalo()
        {
            int y = new Random().Next(-100, 180);
            Rectangle cso1 = new Rectangle();
            cso1.Fill = new ImageBrush()
            {
                ImageSource = new BitmapImage(
                    new Uri("pack://application:,,,/cso.png", UriKind.Absolute)
                    ),
                Stretch = Stretch.Fill
            };
            cso1.Height = 400;
            cso1.Width = 75;
            Canvas.SetTop(cso1, y);
            Canvas.SetLeft(cso1, 450);

            Rectangle cso2 = new Rectangle();
            cso2.Fill = new ImageBrush()
            {
                ImageSource = new BitmapImage(
                    new Uri("pack://application:,,,/cso.png", UriKind.Absolute)
                    ),
                Stretch = Stretch.Fill
            };
            cso2.Height = 400;
            cso2.Width = 75;
            cso2.LayoutTransform = new RotateTransform(180);
            Canvas.SetTop(cso2, y-550);
            Canvas.SetLeft(cso2, 451);

            cnv_normal.Children.Add(cso1);
            cnv_normal.Children.Add(cso2);
            csovek.Add(cso1, cso2);
        }

        private void CsoTorlo()
        {
            foreach (var item in csovek)
            {
                cnv_normal.Children.Remove(item.Key);
                cnv_normal.Children.Remove(item.Value);
                csovek.Remove(item.Key);
            }
            csovek.Clear();
        }

        private void JumpReset()
        {
            speed = -4.5;
            space = false;
            timer.Start();
        }

        private void btn_normal_Click(object sender, RoutedEventArgs e)
        {
            Normal();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                space = true;
            }
        }

        private void GameOver(double y)
        {
            if (score > highscore)
            {
                highscore = score;
            }
            score = 0;
            tb_score.Text = "Score: 0";
            tb_highscore.Text = "Highscore: " + highscore;
            CsoTorlo();
            timer.Stop();
            csoTimer.Stop();
            //Canvas.SetTop(bird, y);
            Thread.Sleep(1000);
            speed = -4.5;
            Canvas.SetTop(bird, -100);
            cnv_normal.Visibility = Visibility.Hidden;
            cnv_menu.Visibility = Visibility.Visible;
        }
    }
}