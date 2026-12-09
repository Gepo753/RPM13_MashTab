using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPM13_MashTab
{
    public static class LibMas
    {
        // Метод заполнения матрицы случайными числами
        public static int[,] ZapolnitMatricu(int m, int n)
        {
            int[,] matrica = new int[m, n];
            Random rnd = new Random();
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    matrica[i, j] = rnd.Next(-10, 10); // Числа от -10 до 9
                }
            }
            return matrica;
        }

        // 12. Сохранение в файл
        public static void SaveToFile(int[,] matrica, string path)
        {
            int m = matrica.GetLength(0);
            int n = matrica.GetLength(1);

            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine($"{m} {n}"); // Первая строка: размеры
                for (int i = 0; i < m; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        sw.Write(matrica[i, j] + " ");
                    }
                    sw.WriteLine();
                }
            }
        }

        // 12. Чтение из файла
        public static int[,] LoadFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            string[] size = lines[0].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int m = int.Parse(size[0]);
            int n = int.Parse(size[1]);

            int[,] matrica = new int[m, n];
            for (int i = 0; i < m; i++)
            {
                string[] row = lines[i + 1].Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < n; j++)
                {
                    matrica[i, j] = int.Parse(row[j]);
                }
            }
            return matrica;
        }
    }
}
