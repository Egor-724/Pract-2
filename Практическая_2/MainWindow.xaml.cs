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
using Microsoft.Win32;
using Lib_7;
using LibMas;

namespace Практическая_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int[,] matrix;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void btn_Close_Click(object sender, RoutedEventArgs e) => Close();

        private void btn_inf_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Анисимов Егор ИСП-21\nСоздать матрицу n×m.\nВ каждой строке найти минимальный элемент.");
        }

        private void btnFull_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbColumnCount.Text, out int rows) || rows <= 0)
            {
                MessageBox.Show("Введите корректное количество строк.");
                return;
            }
            if (!int.TryParse(tbDiapozon.Text, out int cols) || cols <= 0)
            {
                MessageBox.Show("Введите корректное количество столбцов.");
                return;
            }

            matrix = new int[rows, cols];
            ArrayManager.Fill(matrix, -50, 50);
            DataGrid.ItemsSource = matrix.ToDataTable().DefaultView;
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(tbColumnCount.Text, out int rows) || rows <= 0)
            {
                MessageBox.Show("Введите корректное количество строк.");
                return;
            }
            if (!int.TryParse(tbDiapozon.Text, out int cols) || cols <= 0)
            {
                MessageBox.Show("Введите корректное количество столбцов.");
                return;
            }

            matrix = new int[rows, cols];
            DataGrid.ItemsSource = matrix.ToDataTable().DefaultView;
        }

        private void tbcalc_Click(object sender, RoutedEventArgs e)
        {
            if (matrix == null || matrix.Length == 0)
            {
                MessageBox.Show("Матрица пуста.");
                return;
            }

            int[] result = Calculator.FindMinInRows(matrix);

            tb_rez.Clear();
            for (int i = 0; i < result.Length; i++)
                tb_rez.Text += $"Строка {i + 1}: {result[i]}" + Environment.NewLine;
        }

        private void btn_Clearrez_Click_1(object sender, RoutedEventArgs e) => tb_rez.Clear();

        private void miCleanAll_Click(object sender, RoutedEventArgs e)
        {
            DataGrid.ItemsSource = null;
            matrix = null;
            tbColumnCount.Clear();
            tbDiapozon.Clear();
            tb_rez.Clear();
        }

        private void miCleanLB_Click(object sender, RoutedEventArgs e)
        {
            DataGrid.ItemsSource = null;
            matrix = null;
        }

        private void btn_save_Click(object sender, RoutedEventArgs e)
        {
            if (matrix == null)
            {
                MessageBox.Show("Матрица пуста.");
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                DefaultExt = "txt",
                FileName = "matrix"
            };

            bool? result = saveDialog.ShowDialog();
            if (result == true)
            {
                ArrayManager.SaveToFile(matrix, saveDialog.FileName);
            }
        }

        private void btn_open_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                DefaultExt = "txt"
            };

            bool? result = openDialog.ShowDialog();
            if (result == true)
            {
                matrix = ArrayManager.LoadFromFile(openDialog.FileName);
                if (matrix != null)
                    DataGrid.ItemsSource = ArrayManager.ToDataTable(matrix).DefaultView;
            }
        }
        private void DataGrid_CellEditEnding(object sender, System.Windows.Controls.DataGridCellEditEndingEventArgs e)
        {
            if (matrix == null) return;

            // Получаем строку и столбец
            int rowIndex = e.Row.GetIndex();
            int colIndex = e.Column.DisplayIndex;

            // Новое значение из редактируемой ячейки
            string newValue = ((System.Windows.Controls.TextBox)e.EditingElement).Text;

            if (int.TryParse(newValue, out int value))
            {
                matrix[rowIndex, colIndex] = value;
            }
            else
            {
                MessageBox.Show("Введите корректное число!");
                e.Cancel = true; // отмена, если введено не число
            }
        }
    }
}

    