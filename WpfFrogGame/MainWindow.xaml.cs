using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace WpfFrogGame;

public partial class MainWindow : Window
{
    DispatcherTimer gameLoop = new DispatcherTimer();
    Dictionary<Path, double> carSpeeds = new();

    public MainWindow()
    {
        InitializeComponent();

        gameLoop.Interval = TimeSpan.FromMilliseconds(16); // ~60 FPS
        gameLoop.Tick += GameLoop_Tick;

        Loaded += (_, __) => StartGame();
        SizeChanged += (_, __) => StartGame();
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        var pos = Grid.GetColumn(frog);
        if (e.Key == Key.Right && pos < 6)
            Grid.SetColumn(frog, ++pos);
        else if (e.Key == Key.Left && pos > 0)
            Grid.SetColumn(frog, --pos);
        if (pos == 6)
        {
            gameLoop.Stop();
            MessageBox.Show("You Win");
            StartGame();
        }
    }
    private void StartGame()
    {
        Grid.SetColumn(frog, 0);

        var baseSpeed = mainGrid.ActualHeight / 100;

        carSpeeds[car1] = baseSpeed * 1;
        carSpeeds[car2] = baseSpeed * 1.75;
        carSpeeds[car3] = baseSpeed * 1.5;
        carSpeeds[car4] = baseSpeed * 1.25;
        carSpeeds[car5] = baseSpeed * 2;

        foreach (var car in carSpeeds.Keys)
            car.RenderTransform = new TranslateTransform(0, -100);

        gameLoop.Start();
    }

    private void GameLoop_Tick(object sender, EventArgs e)
    {
        foreach (var (car, speed) in carSpeeds)
        {
            var tt = (TranslateTransform)car.RenderTransform;

            tt.Y += speed;

            if (tt.Y > mainGrid.ActualHeight)
                tt.Y = -car.ActualHeight;

            if (CheckCollision(car, frog))
            {
                gameLoop.Stop();
                MessageBox.Show("Game Over");
                StartGame();
            }
        }
    }

    private bool CheckCollision(FrameworkElement a, FrameworkElement b)
    {
        var rectA = new Rect(
            a.TranslatePoint(new Point(0, 0), mainGrid),
            new Size(a.ActualWidth, a.ActualHeight));

        var rectB = new Rect(
            b.TranslatePoint(new Point(0, 0), mainGrid),
            new Size(b.ActualWidth, b.ActualHeight));

        return rectA.IntersectsWith(rectB);
    }
}
