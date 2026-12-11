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
                MessageBox.Show("Тест не пройден", "Ошибка ");
            }
        }
        public MainWindow()
        {
            InitializeComponent();
            RunModularTest();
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
            if (dgMatrica.CurrentCell != null && dgMatrica.SelectedCells.Count > 0)
            {
                int colIndex = dgMatrica.CurrentCell.Column.DisplayIndex;

                int rowIndex = dgMatrica.Items.IndexOf(dgMatrica.CurrentCell.Item);

                if (dgMatrica.CurrentCell.Item is DataRowView rowView)
                {
                    string value = rowView[colIndex].ToString();
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (matrica == null) { MessageBox.Show("Нет данных для сохранения!"); return; }

            SaveFileDialog sfd = new SaveFileDialog { Filter = "Текстовые файлы|*.txt" };
            if (sfd.ShowDialog() == true)
            {
                LibMas.SaveToFile(matrica, sfd.FileName);
                MessageBox.Show("Матрица сохранена!");
            }
        }

        private void Load_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Текстовые файлы|*.txt" };
            if (ofd.ShowDialog() == true)
            {
                matrica = LibMas.LoadFromFile(ofd.FileName);

                dgMatrica.ItemsSource = matrica.ToDataTable().DefaultView;

                tbM.Text = matrica.GetLength(0).ToString();
                tbN.Text = matrica.GetLength(1).ToString();
                tbSize.Text = $"Размер таблицы: {tbM.Text}x{tbN.Text}";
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