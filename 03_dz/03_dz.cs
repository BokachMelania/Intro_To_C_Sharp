using System.Text; // builder

#region Task 1
/* 
//Вставити в задану позицію рядка інший рядок.


string text = "Hello,how are you?";

string insert = "booooo";

Console.WriteLine($"Before text:" +
    $"{text}");

Console.WriteLine("Enter number line position where to insert(booooo):  ");
string? num_insert = Console.ReadLine();

int where = int.Parse(num_insert);

string new_text = text.Insert(where, insert);
Console.WriteLine($"After text: {new_text}");

*/
#endregion

#region Task 2

//Визначити, чи є рядок паліндромом.
//Паліндром – це число, слово або фраза,
//яка однаково читається в обох напрямках.
/*
Console.WriteLine("Enter word: ");
string palin = Console.ReadLine();


bool palindrom = false;
int reverse = palin.Length - 1;

for (int i = 0; i < palin.Length; i++)
{

  if (palin[i] == palin[reverse - i])
  {
      palindrom = true;
  }

  else
  {
      palindrom = false;
      break;



  }
}
if (palindrom)
{
  Console.WriteLine($"Word {palin} is palindrom");
}
else
{
  Console.WriteLine($"Word {palin} isn't palindrom");
}
*/
#endregion

#region Task 3
/* 
//Дано текст. Визначте відсоткове відношення малих і великих літер до загальної кількості символів в ньому. 

string text = "Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem Ipsum has been the industry's standard dummy text ever since 1966, when designers at Letraset and James Mosley, the librarian at St Bride Printing Library in London, took a 1914 Cicero translation and scrambled it to make dummy text for Letraset's Body Type sheets. It has survived not only many decades, but also the leap into electronic typesetting, remaining essentially unchanged. It was popularised thanks to these sheets and more recently with desktop publishing software like Aldus PageMaker and Microsoft Word including versions of Lorem Ipsum.";
int small = 0;
int big = 0;

for (int i = 0; i < text.Length; i++)
{
    if (char.IsLower(text[i]))
    {
        small++;
    }
    else  if (char.IsUpper(text[i]))
    {
        big++;
    }
}
double small_percent = ((double)small / text.Length) * 100;
double big_percent = ((double)big / text.Length) * 100;

Console.WriteLine($"Small: {Math.Round(small_percent, 2)}");
Console.WriteLine($"Big: {Math.Round(big_percent, 2)}");
*/
#endregion

#region Task 4
//Дано масив слів.Замінити останні три символи слів, що мають обрану довжину,
//на символ "$".
/* 

string[] fruits =["apple","banana","cheery","lemon","peach"];
int length = 5;
for (int i = 0; i < fruits.Length; i++)
{
    if (fruits[i].Length == length)
    {
        fruits[i] = fruits[i].Substring(0, fruits[i].Length - 3) + "$$$";    
    }
    Console.WriteLine(fruits[i] + " ");

}
*/
#endregion

#region Task 5
//Знайти слово, що стоїть в тексті під певним номером, і вивести його першу букву. 
/* 

string text = "Lorem Ipsum is simply dummy text of the printing and typesetting industry.";
string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

Console.WriteLine("Enter number: ");
int num = int.Parse(Console.ReadLine());

for (int i = 0; i < words.Length; i++)
{
    if (i == num-1)
    {
        Console.WriteLine($"At index {num} lies —-> { words[i].Substring(0, 1)}");
        break;
    }

}
*/
#endregion

#region Task 6
//Дано рядок слів, розділених пробілами. Між словами може бути кілька пробілів, на початку і вкінці рядка також можуть бути пробіли.
//Ви повинні змінити рядок так, щоб на початку і вкінці пробілів не було, а слова були розділені поодиноким символом "*" (зірочка
/* 

string text = "  Lorem Ipsum   is simply,  dummy text   of the printing and   typesetting  industry.  ";
string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);//

string sorted = string.Join("*", words);
Console.WriteLine($"{sorted}");
*/
#endregion

#region Task 7
//Користувач вводить слова, поки не буде введено слово з символом крапки вкінці. Сформувати з введених слів рядок, розділивши їх комою з пробілом. Застосувати StringBuilder.
/* 
StringBuilder buil = new StringBuilder() ;
string text;
while (true)
{
    Console.WriteLine("Enter a word: ");
    text = Console.ReadLine();

    if(text.Contains("."))
    {
        buil.Append(text);
        break;
    }
    else
    {
        buil.Append(text+ ", ");
    }
}
Console.WriteLine(buil);
*/
#endregion


