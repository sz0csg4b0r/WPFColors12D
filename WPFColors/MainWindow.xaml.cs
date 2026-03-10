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

namespace WPFColors
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            NormalSzinbeallitas();
            AtmenetesSzinbeallitas();

        }

        private void AtmenetesSzinbeallitas()
        {
            //szinátmenet iránya és kiindulópontja, végpontja
            LinearGradientBrush linearGradientBrush = new LinearGradientBrush();
            linearGradientBrush.StartPoint = new Point(0, 0);
            linearGradientBrush.EndPoint = new Point(1, 1);

            // szinátmenet
            linearGradientBrush.GradientStops.Add(new GradientStop(Colors.DarkBlue, 0.0));
            linearGradientBrush.GradientStops.Add(new GradientStop(Colors.LimeGreen, 1.0));

            kod02.Fill = linearGradientBrush;

            //keret - fekete 
            kod02.Stroke = new SolidColorBrush(Colors.Black);
            kod02.StrokeThickness = 3;
        }

        private void NormalSzinbeallitas()
        {
            SolidColorBrush solidColorBrush = new SolidColorBrush(Colors.CornflowerBlue);
            kod01.Fill = solidColorBrush;
        }




    }
}