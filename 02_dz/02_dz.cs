// 02_DZ/Program.cs

#region Task 1
/*
Завдання 1
Створіть додаток, який відображає кількість парних,
непарних, унікальних елементів масиву. 
*/
Random rand1 = new Random();

int[] arr = new int[15];

for (int i = 0; i < arr.Length; i++)
{
    arr[i] = rand1.Next(1, 100);
    Console.Write(arr[i] + " ");
}
Console.WriteLine();

void Count_Pair_Unpair(int[] arr)
{
    int count_pair = 0;
    int count_unpair = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] % 2 == 0)
        {
            count_pair++;
        }
        else
        {
            count_unpair++;
        }
    }
    Console.WriteLine($"Count pair: {count_pair}");
    Console.WriteLine($"Count unpair: {count_unpair}");

}
void Count_Unique(int[] arr)
{
    int count = 0;
    for (int i = 0; i < arr.Length; i++)
    {
        int uniq = 0;
        for (int j = 0; j < arr.Length; j++)
        {
            if (arr[j] == arr[i])
            {
                uniq++;
            }
        }
        if (uniq == 1)
        {
            count++;
        }
    }
    Console.WriteLine($"Count unique: {count}");
}
Count_Pair_Unpair(arr);
Count_Unique(arr);

#endregion

#region Task 2
/* 
Завдання 2
Створіть додаток, який відображає кількість значень у
масиві менше заданого параметра користувачем. Наприклад,
кількість значень менших, ніж 7 (7 введено користувачем
з клавіатури). 
*/
Random rand = new Random();

int[] array = new int[15];

for (int i = 0; i < array.Length; i++)
{
    array[i] = rand.Next(1, 100);
    Console.Write(array[i] + " ");
}
Console.WriteLine();

Console.WriteLine("Enter number:");
string? num = Console.ReadLine();
int par = int.Parse(num);

void Compare(int[] array, int par)
{
    int count = 0;
    for (int i = 0; i < array.Length; i++)
    {
        if (array[i] < par)
        {
            count++;
        }
    }
    Console.WriteLine($"Count numbers lower than {par}: {count}");
}
Compare(array, par);

#endregion

#region Task 3
/* 
Завдання 3
Оголосити одновимірний (5 елементів) масив з назвою
A i двовимірний масив (3 рядки, 4 стовпці) дробових чисел
з назвою B. Заповнити одновимірний масив А числами,
введеними з клавіатури користувачем, а двовимірний
масив В — випадковими числами за допомогою циклів.
Вивести на екран значення масивів: масиву А — в один
рядок, масиву В — у вигляді матриці. Знайти у даних
масивах загальний максимальний елемент, мінімальний
елемент, загальну суму усіх елементів, загальний добуток
усіх елементів, суму парних елементів масиву А, суму
непарних стовпців масиву В. 
 */
Console.WriteLine("----------------A---------------");
double[] A = new double[5];
Console.WriteLine("Enter 5 numbers(12345): ");
string? numbers = Console.ReadLine();
char[] mass = numbers.ToCharArray();
for (int i = 0; i < A.Length; i++)
{
    A[i] = double.Parse(mass[i].ToString());
}
for (int i = 0; i < A.Length; i++)
{
    Console.Write(A[i] + " ");
}
Console.WriteLine();
Console.WriteLine("Max: " + A.Max());
Console.WriteLine("Min: " + A.Min());
Console.WriteLine("Summa: " + A.Sum());
double dotytok = 1;
for (int i = 0; i < A.Length; i++)
{
    dotytok *= A[i];
}
Console.WriteLine($"Dobytok: {dotytok}");

void Count_Pair(double[] A)
{
    int count_pair = 0;
    for (int i = 0; i < A.Length; i++)
    {
        if (A[i] % 2 == 0)
        {
            count_pair += (int)A[i];
        }
    }
    Console.WriteLine($"Summa pair:{count_pair}");
}
Count_Pair(A);
Console.WriteLine("----------------B--------------");
//---------------------------------------------
double[,] B = new double[3, 4];
void Automatuchno(double[,] B)
{
    Random rand = new Random();

    for (int i = 0; i < B.GetLength(0); i++)
    {
        for (int j = 0; j < B.GetLength(1); j++)
        {
            B[i, j] = Math.Round(rand.NextDouble() * 100, 2);
            Console.Write(B[i, j] + " ");
        }
        Console.WriteLine();
    }

    double max = B[0, 0];
    double min = B[0, 0];
    double dotytok = 1;
    double sum = 0;
    double count_unpair = 0;
    for (int i = 0; i < B.GetLength(0); i++)
    {
        for (int j = 0; j < B.GetLength(1); j++)
        {
            //max min
            if (B[i, j] > max)
            {
                max = B[i, j];
            }
            else if (B[i, j] < min)
            {
                min = B[i, j];
            }
            //unpair  стовпців 
            if (j % 2 == 0)
            {
                count_unpair += B[i, j];
            }
            //  dotytok
            dotytok *= B[i, j];
            //sum
            sum += B[i, j];
        }


    }


    Console.WriteLine($"Max:{max}");
    Console.WriteLine($"Min:{min}");
    Console.WriteLine($"Dotytok:{dotytok}");
    Console.WriteLine($"Summa:{sum}");
    Console.WriteLine($"Summma unpair columns:{count_unpair}");


}
Automatuchno(B);

#endregion

#region Task 4
/*
Завдання 4
Дано двовимірний масив розміром 5×5, заповне-
ний випадковими числами з діапазону від –100 до 100.
Визначити суму елементів масиву, розташованих між
мінімальним і максимальним елементами. 
*/
int[,] arr2 = new int[5, 5];
int[] arr1 = new int[25];// той самий 2 масив тільки використовуєм його для цих функцій(Min(), Max(), Array.IndexOf() ) бо на 2 масиві вони не працюють
Random rand4 = new Random();

for (int i = 0; i < arr2.GetLength(0); i++)
{
    for (int j = 0; j < arr2.GetLength(1); j++)
    {
        arr2[i, j] = rand4.Next(-100, 101);

        Console.Write(arr2[i, j] + " ");

        arr1[i * 5 + j] = arr2[i, j];  // копіюємо числа з arr2 в arr1 
    }
    Console.WriteLine();
}

int start = Array.IndexOf(arr1, arr1.Min());
int end = Array.IndexOf(arr1, arr1.Max());

if (start > end)
{
    int temp = start;
    start = end;
    end = temp;
}
int sum = 0;
for (int i = start + 1; i < end; i++)
{
    sum += arr1[i];
}

Console.WriteLine($"Min element -->{arr1.Min()}");
Console.WriteLine($"Max element -->{arr1.Max()}");
Console.WriteLine($"Sum -->{sum}");


#endregion

#region Task 5
/*
Завдання 5:
Визначити кількість елементів в заданому масиві, що відрізняються 
від мінімального на 5. 
*/
int[] masiv = [1, 6, 7, 10, 456, 1, 7, 41, 6, 41, 6, 15];
int min = masiv.Min();
int search = min + 5;
int count = 0;
for (int i = 0; i < masiv.Length; i++)
{
    if (masiv[i] == search)
    {
        count++;
    }
}
Console.WriteLine($"Count {search} --> {count}");

#endregion

