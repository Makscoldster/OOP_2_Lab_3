using System;
using System.Windows;
using System.Windows.Controls;

namespace Lab_3_Task1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            TxtError.Text = "";

            if (!long.TryParse(TxtFrom.Text, out long from) ||
                !long.TryParse(TxtTo.Text, out long to) ||
                !long.TryParse(TxtStep.Text, out long step))
            {
                TxtError.Text = "Введіть коректні числа в усі поля.";
                return;
            }

            if (step <= 0)
            {
                TxtError.Text = "Крок повинен бути більше нуля.";
                return;
            }

            if (from > to)
            {
                TxtError.Text = "«Від» не може бути більше ніж «До».";
                return;
            }

            long count = (to - from) / step + 1; ;
            if (count > 3001)
            {
                TxtError.Text = "Забагато кнопок (максимум 3000). Збільш крок.";
                return;
            }


            for (long i = from; i <= to; i += step)
            {
                long value = i;
                Button btn = new Button
                {
                    Content = value.ToString(),
                    Width = 75,
                    Height = 30,
                    Margin = new Thickness(2),
                    FontSize = 12,
                    Tag = (value, false)
                };
                btn.Click += GeneratedBtn_Click;
                ButtonPanel.Children.Add(btn);
            }
        }

        private void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            TxtError.Text = "";

            if (!long.TryParse(TxtFilter.Text, out long divisor) || divisor == 0)
            {
                TxtError.Text = "Введіть ненульове ціле число.";
                return;
            }

            // divisor може бути від'ємним — % працює коректно
            long absDivisor = Math.Abs(divisor);

            var toRemove = new System.Collections.Generic.List<UIElement>();

            foreach (UIElement el in ButtonPanel.Children)
                if (el is Button btn && btn.Tag is (long val, bool _) && val % divisor == 0)
                    toRemove.Add(el);

            foreach (var el in toRemove)
                ButtonPanel.Children.Remove(el);
        }

        private void BtnFilterAll_Click(object sender, RoutedEventArgs e)
        {
            ButtonPanel.Children.Clear();
        }


        private void GeneratedBtn_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            var (value, clicked) = ((long, bool))btn.Tag;

            if (clicked)
            {
                MessageBox.Show($"Ти вже натискав на кнопку {value}");
                return;
            }

            btn.Tag = (value, true); 
            MessageBox.Show($"Ти натиснув: {value}");
        }
    }
}