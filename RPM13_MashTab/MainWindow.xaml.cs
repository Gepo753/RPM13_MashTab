using Microsoft.Win32;
using System.Data;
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

namespace RPM13_MashTab
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int[,] matrica;

        public MainWindow()
        {
            InitializeComponent();
            RunModularTest();
        }

        private void RunModularTest()
        {
            int[,] testMatrica = new int[,] { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } };
            int k = 2;
            CalculateColumn(testMatrica, k, out long sum, out long prod);

            if (sum == 15 && prod == 80)
            {
            }
            else
            {
                MessageBox.Show("Тест не пройден", "Ошибка");
            }
        }

        private void Input_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (tbSumma != null && tbProizvedenie != null)
            {
                tbSumma.Text = "";
                tbProizvedenie.Text = "";
            }
        }

        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbM.Text, out int m) || !int.TryParse(tbN.Text, out int n) || m <= 0 || n <= 0)
            {
                MessageBox.Show("Введите корректные размеры для матрицы", "Ошибка");
                return;
            }

            if (m > 1000 || n > 1000)
            {
                MessageBox.Show("Слишком большой размер.", "Ограничитель", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            matrica = LibMas.ZapolnitMatricu(m, n);
            dgMatrica.ItemsSource = matrica.ToDataTable().DefaultView;

            tbSize.Text = $"Размер таблицы: {m} на {n}";
        }

        private void CalculateColumn(int[,] matrix, int k, out long sum, out long prod)
        {
            int colIndex = k - 1;
            int m = matrix.GetLength(0);

            sum = 0;
            prod = 1;

            for (int i = 0; i < m; i++)
            {
                sum += matrix[i, colIndex];
                prod *= matrix[i, colIndex];
            }
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            if (matrica == null)
            {
                MessageBox.Show("Сначала матрицу загрузите", "Ошибка");
                return;
            }

            if (!int.TryParse(tbK.Text, out int k))
            {
                MessageBox.Show("Введите корректную К", "Ошибка");
                return;
            }

            int n = matrica.GetLength(1);

            if (k <= 1 || k >= n)
            {
                MessageBox.Show($"Число K должно быть больше 1 и меньше {n}", "Ошибка");
                return;
            }

            CalculateColumn(matrica, k, out long sum, out long prod);

            tbSumma.Text = sum.ToString();
            tbProizvedenie.Text = prod.ToString();
        }

        private void dgMatrica_CurrentCellChanged(object sender, EventArgs e)
        {
            if (dgMatrica.CurrentCell != null && dgMatrica.CurrentItem != null)
            {
                int colIndex = dgMatrica.CurrentCell.Column.DisplayIndex;
                int rowIndex = dgMatrica.Items.IndexOf(dgMatrica.CurrentItem);

            }
        }

        private void dgMatrica_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            if (matrica == null) return;

            int rowIndex = e.Row.GetIndex();
            int columnIndex = e.Column.DisplayIndex;

            if (rowIndex < 0 || rowIndex >= matrica.GetLength(0)) return;
            if (columnIndex < 0 || columnIndex >= matrica.GetLength(1)) return;

            var textBox = e.EditingElement as TextBox;
            if (textBox != null)
            {
                if (int.TryParse(textBox.Text, out int novValue))
                {
                    matrica[rowIndex, columnIndex] = novValue;
                    tbSumma.Text = "";
                    tbProizvedenie.Text = "";
                }
                else
                {
                    MessageBox.Show("Введите целое число", "Ошибка");
                    dgMatrica.ItemsSource = matrica.ToDataTable().DefaultView;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (matrica == null) { MessageBox.Show("Нет данных для сохранения!"); return; }

            SaveFileDialog sohran = new SaveFileDialog();
            sohran.DefaultExt = ".txt";
            sohran.Filter = "Все файлы (*.*)|*.*|Текстовые файлы|*.txt";
            sohran.FilterIndex = 2;
            sohran.Title = "Сохранение матрицы";

            if (sohran.ShowDialog() == true)
            {
                LibMas.SaveToFile(matrica, sohran.FileName);
                MessageBox.Show("Матрица сохранена!");
            }
        }

        private void Load_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog otkrit = new OpenFileDialog();
            otkrit.DefaultExt = ".txt";
            otkrit.Filter = "Все файлы (*.*)|*.*|Текстовые файлы|*.txt";
            otkrit.FilterIndex = 2;
            otkrit.Title = "Открытие матрицы";

            if (otkrit.ShowDialog() == true)
            {
                try
                {
                    matrica = LibMas.LoadFromFile(otkrit.FileName);
                    dgMatrica.ItemsSource = matrica.ToDataTable().DefaultView;

                    tbM.Text = matrica.GetLength(0).ToString();
                    tbN.Text = matrica.GetLength(1).ToString();
                    tbSize.Text = $"Размер таблицы: {tbM.Text} на {tbN.Text}";

                    tbSumma.Text = "";
                    tbProizvedenie.Text = "";
                }
                catch
                {
                    MessageBox.Show("В файле то ошибка оказывается", "Ошибка");
                    return;
                }
            }
        }

        private void ClearMatrix_Click(object sender, RoutedEventArgs e)
        {
            matrica = null;
            dgMatrica.ItemsSource = null;
            tbSumma.Text = "";
            tbProizvedenie.Text = "";
            tbSize.Text = "Размер таблицы: 0x0";
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) Calculate_Click(sender, e);
        }

        private void Exit_Click(object sender, RoutedEventArgs e) => Close();

        private void Infa_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("ПР 13. Вариант 12.\nРазработал: [Ваше ФИО]\nСумма и произведение K-го столбца матрицы.\n\n(Максимальный размер матрицы: 1000x1000)", "О программе");
        }
    }
}
