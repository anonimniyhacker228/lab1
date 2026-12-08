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

namespace WpfApp6
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            MainCanvas.Children.Clear();
            Random rand = new Random();

            int count = rand.Next(5, 16);
            double x = 15;
            double y = 15;

            for (int i = 0; i < count; i++)
            {
                int type = rand.Next(0, 3);
                FrameworkElement ctrl = null;

                if (type == 0)
                {
                    ctrl = new Button { Content = $"Кнопка {i + 1}", Width = 100, Height = 30 };
                }
                else if (type == 1)
                {
                    ctrl = new TextBox { Text = $"Поле {i + 1}", Width = 100, Height = 30 };
                }
                else
                {
                    ctrl = new Label { Content = $"Метка {i + 1}", Width = 100, Height = 30 };
                }

                if (x + 110 > MainCanvas.ActualWidth && MainCanvas.ActualWidth > 0)
                {
                    x = 15;
                    y += 45;
                }

                Canvas.SetLeft(ctrl, x);
                Canvas.SetTop(ctrl, y);
                MainCanvas.Children.Add(ctrl);

                x += 115;
            }
        }

        private void BtnCount_Click(object sender, RoutedEventArgs e)
        {
            int buttons = 0;
            int textBoxes = 0;
            int labels = 0;

            foreach (UIElement element in MainCanvas.Children)
            {
                if (element is Button) buttons++;
                else if (element is TextBox) textBoxes++;
                else if (element is Label) labels++;
            }

            MessageBox.Show($"Кнопок (Button): {buttons}\n" +
                            $"Полей ввода (TextBox): {textBoxes}\n" +
                            $"Меток (Label): {labels}",
                            "Статистика элементов");
        }
    }
}
