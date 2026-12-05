using System.ComponentModel;
using System.IO;
using tyuiu.denisovld.sprint5.Task1.V28.Lib;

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
Console.WriteLine("* Дана функция. произвести табулирование и сохранить результат в текстовый файл                 *");
Console.WriteLine("*                                                                                               *");
Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                                              *");
Console.WriteLine("*************************************************************************************************");


Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                                                    *");
Console.WriteLine("*************************************************************************************************");

string lol = ds.SaveToFileTextData(-5, 5);

Console.WriteLine("Файл: " + lol);

Console.ReadKey();

