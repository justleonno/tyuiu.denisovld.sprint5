using System.ComponentModel;
using tyuiu.denisovld.sprint5.Task0.V26.Lib;

Console.OutputEncoding = System.Text.Encoding.UTF8;
DataService ds = new DataService();

Console.Title = "Спринт 5 | Выполнено by Денисов Л. Д. | АСОиУб-26-1";
Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* Спринт #5                                                                                     *");
Console.WriteLine("* Тема: Класс File                                                                              *");
Console.WriteLine("* Задание #0                                                                                    *");
Console.WriteLine("* Вариант #26                                                                                   *");
Console.WriteLine("* Выполнено by Денисов Л. Д. | АСОиУб-26-1                                                      *");
Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                                      *");
Console.WriteLine("* Дано выражение. вычислить его значение при х = 2 и сохранить результат в текстовый файл       *");
Console.WriteLine("*                                                                                               *");
Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                                              *");
Console.WriteLine("*************************************************************************************************");

int x = 0;
Console.WriteLine("Введите х");
x = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("*************************************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                                                    *");
Console.WriteLine("*************************************************************************************************");

string lol = ds.SaveToFileTextData(x);

Console.WriteLine("Файл:" + lol);

Console.ReadKey();

