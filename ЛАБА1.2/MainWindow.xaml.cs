using System;
using System.Collections.Generic;

using System.Windows;



namespace LABA1._1_TANATARROV
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private FUNCTION funk;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void butCOS_Click(object sender, RoutedEventArgs e)
        {
            double k, x;
            if (double.TryParse(textboxK.Text, out k) && double.TryParse(textboxX.Text, out x))
            {
                funk = new COS(k);
                REZULTAT.Text = funk.Vichislit(x).ToString();
            }
            else
            {
                MessageBox.Show("Введите числа в поля k и x!");
            }

        }

        private void butSINUS_Click(object sender, RoutedEventArgs e)
        {
            double k, x;
            if (double.TryParse(textboxK.Text, out k) && double.TryParse(textboxX.Text, out x))
            {
                funk = new SIN(k);
                REZULTAT.Text = funk.Vichislit(x).ToString();
            }
            else
            {
                MessageBox.Show("Введите числа в поля k и x!");
            }
        }

        private void butTAN_Click(object sender, RoutedEventArgs e)
        {
            double k, x;
            if (double.TryParse(textboxK.Text, out k) && double.TryParse(textboxX.Text, out x))
            {
                funk = new TAN(k);
                REZULTAT.Text = funk.Vichislit(x).ToString();
            }
            else
            {
                MessageBox.Show("Введите числа в поля k и x!");
            }
        }

        private void butPRO_Click(object sender, RoutedEventArgs e)
        {
            double k, x;
            if (funk == null)
            {
                MessageBox.Show("сначала нужно определиться с функцией");
                return;
            }
            else if (!double.TryParse(textboxK.Text, out k) && !double.TryParse(textboxX.Text, out x))
            {
                MessageBox.Show("Введите числа в поля k и x!");
            }
            else
            {
                double result = funk.GetProizv().Vichislit(double.Parse(textboxX.Text));
                REZULTAT.Text = result.ToString();
            }
        }
    }
}
