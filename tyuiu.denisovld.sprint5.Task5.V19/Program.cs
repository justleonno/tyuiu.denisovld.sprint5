using System.ComponentModel;
using System.IO;
using tyuiu.denisovld.sprint5.Task5.V19.Lib;

Console.OutputEncoding = System.Text.Encoding.UTF8;
DataService ds = new DataService();

Console.Title = "Спринт 5 | Выполнено by Денисов Л. Д. | АСОиУб-26-1";
Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* Спринт #5                                                                                     *");
Console.WriteLine("* Тема: Класс File                                                                              *");
Console.WriteLine("* Задание #5                                                                                    *");
Console.WriteLine("* Вариант #19                                                                                   *");
Console.WriteLine("* Выполнено by Денисов Л. Д. | АСОиУб-26-1                                                      *");
Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                                      *");
Console.WriteLine("* Дан файл, найти разницу максимального и минимального однозначного чисел                          *");
Console.WriteLine("*                                                                                               *");
Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                                              *");
Console.WriteLine("*************************************************************************************************");



Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                                                    *");
Console.WriteLine("*************************************************************************************************");

double res = ds.LoadFromDataFile(@"C:\DataSprint5\InPutDataFileTask5V19.txt");

Console.WriteLine("Разница: " + res);

Console.ReadKey();

