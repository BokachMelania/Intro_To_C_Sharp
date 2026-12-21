

using System.Globalization;

string name; // references --> null;


name = "Olena";
name = "Ira";
string lastname = "Oliunuk";
string fullname = name + " " + lastname;// конкантинація
Console.WriteLine($"Fullname:{fullname}");

char[] leterrs = { 'H', 'e', 'l', 'l', 'o' };
//string greeting = new string(leterrs); // перетворення масива на стрінгу
string greeting = new string(leterrs, 1, 3); // перетворення масива на стрінгу
Console.WriteLine($"Greeting: {greeting}");

string[] words = { "Hello", "my", "dear", "friend", "!" };
for (int i = 0; i < words.Length; i++)
{
    Console.Write(words[i] + " ");
}
Console.WriteLine("------------------------");

foreach (var w in words)
{
    Console.Write(w + " ");
}
Console.WriteLine("----------------");

string message = string.Join(" - ", words);// обєднує 
Console.WriteLine($"Message: {message}");

string[] splitedWords = message.Split("-");
foreach (var item in splitedWords)
{
    Console.WriteLine(item);
}

string line = "Lorem Ipsum is simply dummy text of the printing and typesetting industry." +
    " Lorem Ipsum has been the industry's standard dummy text ever since 1966," +
    " when designers at Letraset and James Mosley, the librarian at St Bride Printing Library in London," +
    "took a 1914 Cicero translation and scrambled it to make dummy text for Letraset's Body Type sheets";

string[] split_line = line.Split(new char[] { ' ', '\n', '.', ',', '!' }, StringSplitOptions.RemoveEmptyEntries); // RemoveEmptyEntries видаляє постоти які виникають при 2 симолях одразу 

Console.WriteLine($"Size arr: {split_line.Length}");
foreach (string w in split_line)
{
    Console.WriteLine($"|{w}|");
}

DateTime date = DateTime.Now;
Console.WriteLine(date);
Console.WriteLine(date.ToShortDateString());
Console.WriteLine(date.ToShortTimeString());

DateTime vacation = new DateTime(2026, 12, 18);
TimeSpan deffence = vacation - date;
Console.WriteLine(deffence);
Console.WriteLine($"Milliseconds: {deffence.Milliseconds}");
Console.WriteLine($"Sec: {deffence.Seconds}");
Console.WriteLine($"Min: {deffence.Minutes}");
Console.WriteLine($"Hour: {deffence.Hours}");
Console.WriteLine($"Days: {deffence.Days}");
Console.WriteLine($"TotalMilliseconds: {deffence.TotalMilliseconds}");
Console.WriteLine($"TotalSeconds: {deffence.TotalSeconds}");
Console.WriteLine($"TotalMinutes: {deffence.TotalMinutes}");

date = date.AddDays(17);
date = date.AddHours(17);
date = date.AddMinutes(54);
date = date.AddSeconds(54);
Console.WriteLine(date);

decimal money = 35.08m;

CultureInfo culture = new CultureInfo("de-DE");

Console.WriteLine($"Price of product:{money.ToString("C2", culture)} $");







