using System.ComponentModel;
using System.IO;
using tyuiu.denisovld.sprint5.Task2.V2.Lib;

Console.OutputEncoding = System.Text.Encoding.UTF8;
DataService ds = new DataService();

Console.Title = "Спринт 5 | Выполнено by Денисов Л. Д. | АСОиУб-26-1";
Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* Спринт #5                                                                                     *");
Console.WriteLine("* Тема: Класс File                                                                              *");
Console.WriteLine("* Задание #1                                                                                    *");
Console.WriteLine("* Вариант #28                                                                                   *");
Console.WriteLine("* Выполнено by Денисов Л. Д. | АСОиУб-26-1                                                      *");
Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                                      *");
Console.WriteLine("* Дана матрица 3 на 3 элемента, положительные заменить на 1 отрицательные на 0               *");
Console.WriteLine("*                                                                                               *");
Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                                              *");
Console.WriteLine("*************************************************************************************************");

int rows =  0;
int cols = 0;
Console.WriteLine("Введите количество строк массива");
rows = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите количество столбцов массива");
cols = Convert.ToInt32(Console.ReadLine());

int[,] matri = new int[rows, cols];
for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < cols; j++)
    {
        Console.WriteLine("Введите элемент матрицы под номером " + i + ", "+ j);
        matri[i,j] = Convert.ToInt32(Console.ReadLine()); 
    }    
}
Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                                                    *");
Console.WriteLine("*************************************************************************************************");

for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < cols; j++)
    {
        Console.WriteLine(matri[i, j] + "\t");
    }
}
string lol = ds.SaveToFileTextData(matri);

Console.WriteLine("Файл: " + lol);

Console.ReadKey();

