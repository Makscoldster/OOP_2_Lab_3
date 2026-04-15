using System.Diagnostics;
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

namespace Lab_3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private readonly Random _rnd = new Random();

        private void Btn_Spc_MouseEnter(object sender, MouseEventArgs e)
        {
            double maxX = MainCanvas.ActualWidth - Btn_Spc.ActualWidth;
            double maxY = MainCanvas.ActualHeight - Btn_Spc.ActualHeight;

            double newX, newY;
            int attempts = 0;

            do
            {
                newX = _rnd.NextDouble() * maxX;
                newY = _rnd.NextDouble() * maxY;
                attempts++;
            }
            while (attempts < 100 && IsOverlappingBtn_Learn(newX, newY));

            Canvas.SetLeft(Btn_Spc, newX);
            Canvas.SetTop(Btn_Spc, newY);
        }

        private bool IsOverlappingBtn_Learn(double newX, double newY)
        {
            Rect newRect = new Rect(newX, newY, Btn_Spc.ActualWidth, Btn_Spc.ActualHeight);

            double learnX = Canvas.GetLeft(Btn_Learn);
            double learnY = Canvas.GetTop(Btn_Learn);

            if (double.IsNaN(learnX) || double.IsNaN(learnY)) return false;

            Rect learnRect = new Rect(learnX, learnY, Btn_Learn.ActualWidth, Btn_Learn.ActualHeight);

            return newRect.IntersectsWith(learnRect);
        }

        private void Btn_Spc_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Як ти це зробив?!");
            string url = "https://dota2.fandom.com/wiki/Pudge";
            // .NET Core / .NET 5+
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }

        private void Btn_Learn_Click(object sender, RoutedEventArgs e)
        {
            string url = "https://dota2.fandom.com/wiki/New_Player_Objectives";
            // .NET Core / .NET 5+
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
    }
}