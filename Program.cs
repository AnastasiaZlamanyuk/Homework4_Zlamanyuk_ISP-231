//#1
string[] massiv = ["sword", "shield", "potion", "sword", "potion", "potion"];
foreach (var m in massiv)
{
    Console.Write($"{m} ");
}
Console.WriteLine();
Console.WriteLine();
//#2
int[] numb = [10, 20, 15, 30, 25];
int res = 0;
foreach (int i in numb)
{
    res += i;
}
Console.WriteLine($"Количество очков: {res}");
Console.WriteLine();
//#3
int[] kil = [1, 3, 7, 2, 5];
int maxe = kil[0];
foreach (int i in kil)
{
    if (i > maxe)
    {
        maxe = i;
    }
}
Console.WriteLine($"Максимальный элемент массива: {maxe}");
Console.WriteLine();
//#4
int[] mas = [1, 2, 3, 4, 5];
int s1 = 0;
int s2 = 0;
foreach (int i in mas)
{
    if (i % 2 == 0)
    {
        s1++;
    }
    else
    {
        s2++;
    }
}
Console.WriteLine($"Чётных элементов - {s1}");
Console.WriteLine($"Нечётных элементов - {s2}");
Console.WriteLine();
//#5
int[] k = [120, 95, 110, 105, 100];
int mini = k[0];
foreach (int i in k)
{
    if (i < mini)
    {
        mini = i;
    }
}
Console.WriteLine($"Самое быстрое время - {mini} секунд.");
Console.WriteLine();
//#6
string[] mas1 = ["win", "loss", "win", "win", "loss"];
int s3 = 0;
int s4 = 0;
foreach (string i in mas1)
{
    if (i == "win")
    {
        s3++;
    }
    else
    {
        s4++;
    }
}
Console.WriteLine($"Победы - {s3}");
Console.WriteLine($"Поражения - {s4}");
Console.WriteLine();
//#7
int[] mak = [15, 20, 25, 30, 10];
int h = 0;
foreach (int i in mak)
{
    h += i;
}
Console.WriteLine($"Среднее количество очков: {(h / mak.Length)}");
Console.WriteLine();
//#8
List<string> hj = ["Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка"];
for (int i = 0; i < hj.Count; i++)
{
    if (hj[i] == "Ласточка")
    {
        hj[i] = "Кошка";
    }
}
foreach (var item in hj)
{
    Console.Write($"{item} ");
}
Console.WriteLine();
Console.WriteLine();
//#9
List<string> jj = ["Garrus", "Tali", "Mordin", "Grunt", "Jack"];
List<string> jk = ["Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка"];
for (int i = 0; i < jj.Count; i++)
{
    Console.WriteLine($"{jk[i]}: {jj[i]}");
}