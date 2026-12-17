#region  Task1 
/* 
Console.WriteLine($"It's easy to win forgiveness for being wrong;" +
    $"\nbeing right is what gets you into real trouble." +
    $"\nBjarne Stroustrup\r\n ");
 
*/
#endregion

#region  Task2 
/* 
//Користувач вводить з клавіатури п'ять чисел. 
//Необхідно знайти суму чисел, максимум і мінімум з п'яти чисел,
//добуток чисел. Результат обчислень вивести на екран.

Console.WriteLine("Enter number 1:");
string? str1 = Console.ReadLine();
int number1 = int.Parse(str1);

Console.WriteLine("Enter number 2:");
string? str2 = Console.ReadLine();
int number2 = int.Parse(str2);

Console.WriteLine("Enter number 3:");
string? str3 = Console.ReadLine();
int number3 = int.Parse(str3);

Console.WriteLine("Enter number 4:");
string? str4 = Console.ReadLine();
int number4 = int.Parse(str4);

Console.WriteLine("Enter number 5:");
string? str5 = Console.ReadLine();
int number5 = int.Parse(str5);


Console.WriteLine($"Summa: {number1 + number2 + number3 + number4 + number5}");

Console.WriteLine($"Dobytok: {number1 * number2 * number3 * number4 * number5}");

// max
if (number1 > number2 && number1 > number3 && number1 > number4 && number1 > number5)
{
    Console.WriteLine($"Max: {number1}");
}
else if (number2 > number1 && number2 > number3 && number2 > number4 && number2 > number5)
{
    Console.WriteLine($"Max: {number2}");
}
else if (number3 > number1 && number3 > number2 && number3 > number4 && number3 > number5)
{
    Console.WriteLine($"Max: {number3}");
}
else if (number4 > number1 && number4 > number3 && number4 > number2 && number4 > number5)
{
    Console.WriteLine($"Max: {number4}");
}
else if (number5 > number1 && number5 > number3 && number5 > number4 && number5 > number2)
{
    Console.WriteLine($"Max: {number5}");
}
// min
if (number1 < number2 && number1 < number3 && number1 < number4 && number1 < number5)
{
    Console.WriteLine($"Min: {number1}");
}
else if (number2 < number1 && number2 < number3 && number2 < number4 && number2 < number5)
{
    Console.WriteLine($"Min: {number2}");
}
else if (number3 < number1 && number3 < number2 && number3 < number4 && number3 < number5)
{
    Console.WriteLine($"Min: {number3}");
}
else if (number4 < number1 && number4 < number3 && number4 < number2 && number4 < number5)
{
    Console.WriteLine($"Min: {number4}");
}
else if (number5 < number1 && number5 < number3 && number5 < number4 && number5 < number2)
{
    Console.WriteLine($"Min: {number5}");
}
*/
#endregion

#region  Task3 
/* 
//Користувач з клавіатури вводить шестизначне число.
//Необхідно перевернути число і відобразити результат.
//Наприклад, якщо введено 341256, результат 652143 

Console.WriteLine("Enter six-digit number:");
string? str_6 = Console.ReadLine();

char[] conver_in_char = str_6.ToCharArray(); // конвертує str в char[](масив)
Array.Reverse(conver_in_char);               //Array.Reverse- розвертає масив

string reverse = new string(conver_in_char); // Конвертує масив char[] назад у string (new створює новий об'єкт рядка), бо це був масив

Console.WriteLine($"Reversed: { reverse}");
*/
#endregion

#region  Task4
/* 

//Користувач вводить з клавіатури межі числового діапазону.
//Потрібно показати усі числа Фібоначчі з цього
//діапазону. Числа Фібоначчі — елементи числової послідовності,
//у якій перші два числа дорівнюють 0 і 1, а кожне
//наступне число дорівнює сумі двох попередніх чисел.
//Наприклад, якщо вказано діапазон 0–20, результат буде:
//0, 1, 1, 2, 3, 5, 8, 13.

Console.WriteLine("Enter initial limit: ");
string? start = Console.ReadLine();
int parse_start = int.Parse(start);

Console.WriteLine("Enter final limit: ");
string? end = Console.ReadLine();
int parse_end = int.Parse(end);

int A = 0;
int B = 1;
while (A <= parse_end)
{
    if (A >= parse_start)
    {
        Console.WriteLine(A);
    }
    int next = A + B;
    A = B;
    B = next;
}
 
*/
#endregion

#region  Task5 
/* 
//Дано цілі додатні числа A і B (A < B). Вивести усі цілі
//числа від A до B включно; кожне число має виводитися у
//новому рядку; при цьому кожне число має виводитися у
//кількість разів, рівну його значенню. Наприклад: якщо А
//= 3, а В = 7, то програма має сформувати в консолі такий
//висновок:
//3 3 3
//4 4 4 4
//5 5 5 5 5
//6 6 6 6 6 6
//7 7 7 7 7 7 7

Console.WriteLine("Enter initial limit: ");
string? A = Console.ReadLine();
int parse_start = int.Parse(A);

Console.WriteLine("Enter final limit: ");
string? B = Console.ReadLine();
int parse_end = int.Parse(B);

for (int i = parse_start; i <= parse_end; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write($"{i} ");
    }
    Console.WriteLine();  // \n
} 
*/
#endregion

#region Task 6
/* 
//Користувач з клавіатури вводить довжину лінії, символ
//заповнювач, напрямок лінії (горизонтальна, вертикальна).
//Програма відображає лінію по заданих параметрах.
//Наприклад: +++++.
//Параметри лінії: горизонтальна лінія, довжина дорівнює п'яти, символ заповнювач +.
Console.WriteLine("Enter length line: ");
string line = Console.ReadLine();
int paline = int.Parse(line);

Console.WriteLine("Enter sumvol: ");
string sumvol = Console.ReadLine();


Console.WriteLine("Enter direction:" +
    "\n1 - horizontal" +
    "\n2 - vertical");
string direction = Console.ReadLine();
int padirection = int.Parse(direction);

if (padirection == 1)
for (int i = 0; i < paline; i++)
{
       Console.Write($"{sumvol}");
}

else if (padirection == 2)
for (int i = 0; i < paline; i++)
{
            Console.WriteLine($"{sumvol}");  
}
*/
#endregion
