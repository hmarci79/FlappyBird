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
        private DispatcherTimer esoTimer;
        private DispatcherTimer kodTimer;
        private bool space = false;
        private double speed = -4.5;
        private int csoTick = 21;
        private int csoTickTick = 0;
        private int csoTav = 20;
        private int esoTick = 0;
        private int esorandom = 0;
        private int kodTick = 0;
        private Dictionary<Rectangle,Rectangle> csovek = new Dictionary<Rectangle, Rectangle>();
        private List<Rectangle> esok = new List<Rectangle>();
        private int score = 0;
        private int highscore = 0;

        public MainWindow()
        {
            InitializeComponent();
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(20);
            timer.Tick += Timer_Tick;
            csoTimer = new DispatcherTimer();
            csoTimer.Interval = TimeSpan.FromMilliseconds(100);
            csoTimer.Tick += CsoTimer_Tick;
        }

        private void Normal()
        {
            cnv_menu.Visibility = Visibility.Hidden;
            cnv_normal.Visibility = Visibility.Visible;
            timer.Start();
            csoTimer.Start();
        }
        private void btn_normal_Click(object sender, RoutedEventArgs e)
        {
            speed = -4.25;
            Normal();
        }
        private void btn_esos_Click(object sender, RoutedEventArgs e)
        {
            speed = -4;
            esoTimer = new DispatcherTimer();
            esoTimer.Interval = TimeSpan.FromMilliseconds(100);
            esoTimer.Tick += EsoTimer_Tick;
            esoTimer.Start();
            Normal();
        }
        private void btn_kod_Click(object sender, RoutedEventArgs e)
        {
            speed = -4.25;
            Normal();
            kod.Visibility = Visibility.Visible;
            kodTimer = new DispatcherTimer();
            kodTimer.Interval = TimeSpan.FromMilliseconds(500);
            kodTimer.Tick += KodTimer_Tick;
            kodTimer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            double y = Canvas.GetTop(bird);
            if (y < 160 && y > -220)
            {
                if (!space)
                {
                    if (speed < 0)
                    {
                        Canvas.SetTop(bird, y - (speed * speed));
                        speed += 0.5;
                    }
                    else
                    {
                        Canvas.SetTop(bird, y + (speed * speed));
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
        private void JumpReset()
        {
            speed = -4.5;
            space = false;
            timer.Start();
        }
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                space = true;
            }
        }

        private void CsoTimer_Tick(object sender, EventArgs e)
        {
            if (csoTick >= 20)
            {
                CsoCsinalo();
                csoTick = 0;
                if (csoTickTick >= 5)
                {
                    if (csoTav >= 10)
                    {
                        csoTav--;
                    }
                }
                csoTickTick++;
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
                        Canvas.SetLeft(item.Key, x - 20);
                        Canvas.SetLeft(item.Value, x - 20);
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

        private void EsoTimer_Tick(object sender, EventArgs e)
        {
            Random rnd = new Random();
            for (int i = 0; i < rnd.Next(1, 4); i++)
            {
                EsoCsinalo();
            }
            for (int i = 0; i < esok.Count; i++)
            {
                if (Canvas.GetTop(esok[i]) > 250)
                {
                    cnv_normal.Children.Remove(esok[i]);
                    esok.RemoveAt(i);

                }
                else
                {
                    Canvas.SetTop(esok[i], Canvas.GetTop(esok[i]) + 50);
                }
            }
        }


        private void KodTimer_Tick(object sender, EventArgs e)
        {
            if (kodTick == 0)
            {
                Canvas.SetLeft(kod, Canvas.GetLeft(kod) + 25);
            }
            else if (kodTick == 1)
            {
                Canvas.SetTop(kod, Canvas.GetTop(kod) + 25);
            }
            else if (kodTick == 2)
            {
                Canvas.SetLeft(kod, Canvas.GetLeft(kod) - 25);
            }
            else if (kodTick == 3)
            {
                Canvas.SetTop(kod, Canvas.GetTop(kod) - 25);
                kodTick = -1;
            }
            kodTick++;
        }

        private void EsoCsinalo()
        {
            int x = new Random().Next(-400, 400);
            Rectangle eso = new Rectangle();
            eso.Fill = new ImageBrush()
            {
                ImageSource = new BitmapImage(
                    new Uri("pack://application:,,,/eso.png", UriKind.Absolute)
                    ),
                Stretch = Stretch.Fill
            };
            eso.Height = 20;
            eso.Width = 20;
            Canvas.SetTop(eso, -250);
            Canvas.SetLeft(eso, x);
            cnv_normal.Children.Add(eso);
            esok.Add(eso);
        }

        private void EsoTorlo()
        {
            foreach (var item in esok)
            {
                cnv_normal.Children.Remove(item);
            }
            esok = new List<Rectangle>();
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
            EsoTorlo();
            timer.Stop();
            csoTimer.Stop();
            esoTimer?.Stop();
            kodTimer?.Stop();
            //Canvas.SetTop(bird, y);
            Thread.Sleep(1000);
            speed = -4.5;
            Canvas.SetTop(bird, -100);
            cnv_normal.Visibility = Visibility.Hidden;
            cnv_menu.Visibility = Visibility.Visible;
            kod.Visibility = Visibility.Hidden;
        }
    }
}