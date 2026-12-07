using System.ComponentModel;
using System.IO;
using tyuiu.denisovld.sprint5.Task7.V30.Lib;

Console.OutputEncoding = System.Text.Encoding.UTF8;
DataService ds = new DataService();

Console.Title = "Спринт 5 | Выполнено by Денисов Л. Д. | АСОиУб-26-1";
Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* Спринт #5                                                                                     *");
Console.WriteLine("* Тема: Класс File                                                                              *");
Console.WriteLine("* Задание #7                                                                                    *");
Console.WriteLine("* Вариант #30                                                                                   *");
Console.WriteLine("* Выполнено by Денисов Л. Д. | АСОиУб-26-1                                                      *");
Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                                      *");
Console.WriteLine("* Дан файл, вернуть файл                     *");
Console.WriteLine("*                                                                                               *");
Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                                              *");
Console.WriteLine("*************************************************************************************************");

string kelk = @"C:\DataSprint5\InPutDataFileTask7V30.txt";


Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                                                    *");
Console.WriteLine("*************************************************************************************************");

string res = ds.LoadDataAndSave(kelk);

Console.WriteLine("Ответ: " + res);

Console.ReadKey();

