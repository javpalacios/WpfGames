using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace WpfFrogAnimations;

public partial class MainWindow : Window
{
    private Storyboard trafficStoryboard = new Storyboard();

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, __) => StartGame();
        SizeChanged += (_, __) => StartGame();
    }

    private void StartGame()
    {
        trafficStoryboard?.Stop();

        Grid.SetColumn(frog, 0);

        AddCarAnimation(car1, 2.0);
        AddCarAnimation(car2, 3.2);
        AddCarAnimation(car3, 1.5);
        AddCarAnimation(car4, 2.7);
        AddCarAnimation(car5, 4.0);

        trafficStoryboard?.Begin();
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        var pos = Grid.GetColumn(frog);
        if (e.Key == Key.Right && pos < 6)
            Grid.SetColumn(frog, pos + 1);
        else if (e.Key == Key.Left && pos > 0)
            Grid.SetColumn(frog, pos - 1);
    }

    private void AddCarAnimation(Path car, double seconds)
    {
        car.RenderTransform = new TranslateTransform();

        double startY = -car.ActualHeight;
        double endY = mainGrid.ActualHeight + car.ActualHeight;

        var anim = new DoubleAnimation
        {
            From = startY,
            To = endY,
            Duration = TimeSpan.FromSeconds(seconds),
            RepeatBehavior = RepeatBehavior.Forever
        };

        Storyboard.SetTarget(anim, car);
        Storyboard.SetTargetProperty(anim, new PropertyPath("(UIElement.RenderTransform).(TranslateTransform.Y)"));

        trafficStoryboard.Children.Add(anim);
    }
}
