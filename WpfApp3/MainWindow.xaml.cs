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

namespace WpfApp2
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
        private void button1_Click(object sender, RoutedEventArgs e)
        {
            int[,] a = new int[3, 3]; // Инициализируем массив
            int i, j;
            int sum = 0;
            int sum2 = 1;

            // Заполняем матрицу случайными числами
            Random rand = new Random();
            for (i = 0; i < 3; i++)
            {
                for (j = 0; j < 3; j++)
                {
                    a[i, j] = rand.Next(-100, 100);
                    if (i == 1)
                    {
                        sum += a[i, j];
                    }
                    if (j == 0)
                    {
                        sum2 *= a[i, j];
                    }
                }
            }

            // Выводим матрицу в dataGrid1
            dataGrid1.Columns.Clear();
            for (j = 0; j < 3; j++)
            {
                dataGrid1.Columns.Add(new DataGridTextColumn
                {
                    Binding = new Binding($"[{j}]"),
                    Width = new DataGridLength(1, DataGridLengthUnitType.Star)
                });
            }

            List<int[]> rows = new List<int[]>();
            for (i = 0; i < 3; i++)
            {
                int[] row = new int[3];
                for (j = 0; j < 3; j++)
                    row[j] = a[i, j];
                rows.Add(row);
            }
            dataGrid1.ItemsSource = rows;
            
            textBox1.Text = Convert.ToString($"{sum} {sum2}");


        }
    }
}