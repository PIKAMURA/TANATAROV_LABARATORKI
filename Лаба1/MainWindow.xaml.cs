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

namespace LABA1_TANATAROV
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private TIME vremya;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void buttonKOLSEC_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                vremya = new TIME
                    (
                    int.Parse(textboxHOURS.Text),
                    int.Parse(textboxMINUTES.Text),
                    int.Parse(textboxSECONDS.Text)
                    );
                textboxRSULT.Text = $"Всего секунд {vremya.VsegoSekund()}";
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonPLUS5_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (vremya == null)
                {
                    vremya = new TIME
                        (int.Parse(textboxHOURS.Text),
                        int.Parse(textboxMINUTES.Text),
                        int.Parse (textboxSECONDS.Text)
                        );
                }
                vremya.Plus5seconds();
                textboxHOURS.Text = vremya.Hours.ToString();
                textboxMINUTES.Text = vremya.Minutes.ToString();
                textboxSECONDS.Text = vremya.Seconds.ToString();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
