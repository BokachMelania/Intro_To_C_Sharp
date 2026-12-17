// 02_Enum_Array/Program.cs


//main

#region One Demention Array
/*         

using System.Linq.Expressions;

int[] arr = new int[5];
arr[0] = 0;
arr[1] = 1;
arr[2] = 2;
arr[3] = 3;
arr[4] = 4;
Console.WriteLine(arr[0]);
Console.WriteLine(arr[1]);
Console.WriteLine(arr[2]);
Console.WriteLine(arr[3]);
Console.WriteLine(arr[4]);
// --------------- 2--------------------
int[] arr2 = new int[5];
for (int i = 0; i < arr2.Length; i++)
{
   arr2[i] = i*2;
   Console.Write(arr[2] + " ");

}
Console.WriteLine();

for (int i = 0; i < arr2.Length; i++)
{
   arr2[i] = i*2;
   Console.Write(arr[2] + " ");

}
Console.WriteLine();

//--------------- 3--------------------
//int[] arr3 = new int[5]{1, 2, 3, 4, 5}; // error
int[] arr3 = [1, 2, 3, 4, 5];
for (int i = 0; i < arr3.Length; i++)
{
   Console.Write(arr3[i] + " ");
}
Console.WriteLine();//перехід на новий 

//--------------- 4--------------------
//int[] arr4 = new int[] { 11, 12, 13, 14, 15 };
int[] arr4 = [ 11, 12, 13, 14, 15 ];

for (int i = 0; i < arr4.Length; i++)
{
   Console.Write(arr4[i] + " ");
}
Console.WriteLine();//перехід на новий 

//--------------- 5--------------------
int[] arr5 = new int[5];
for (int i = 0; i < arr5.Length; i++)  // пошукати , поміняти
{
   Console.Write(arr5[i] + " ");
}
Console.WriteLine();//перехід на новий 
arr5.SetValue(55, 2); // цифра, індекс
arr5.SetValue(77, 4); // цифра, індекс

foreach (int elem in arr5)    //read only
{

   Console.Write(elem + " ");
}
Console.WriteLine();//перехід на новий


*/
#endregion

#region Two Demention Array
/*
int[,] tableau = new int[3,3];
Console.WriteLine($"Lenght tableau: {tableau.Length}"); // 9
for (int i = 0; i < tableau.GetLength(0); i++) { //GetLength(0) рядки

    for (int g = 0; g < tableau.GetLength(1); g++) // GetLength(1) стовпчики
    {
        tableau[i, g] = i * g + 1;
    }
}

for (int i = 0; i <= tableau.GetUpperBound(0); i++)// GetUpperBound(0)останній індекс рядка - 2 
{ 
    for (int j= 0; j <= tableau.GetUpperBound(1); j++) // GetUpperBound(1)останній індекс стовпчика-  2
    {
        Console.Write(tableau[i, j] + " ");
    }
    Console.WriteLine();
}
Console.WriteLine();

 // ----------------------------------------------------------------------------------------
// трьовимірні чотирьовимірі
//    int[,,] arr_three = [3,3,3]; 
//    int[,,,] arr_four = [3,3,3,3]; 


*/
#endregion




#region  Methods Array


using System.Threading.Channels;

int[] arr = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
PrintArr("Original arr: ", arr);

int[] tempArr = (int[])arr.Clone();  // явне перетворення типів (int[]),  Clone() - копіює масив 
PrintArr("Clone arr: ", tempArr);

Array.Reverse(arr); // перевертає масив
PrintArr("Reverse arr: ", arr);

arr = tempArr; // повертаєм оригінал
PrintArr("Original arr: ", arr);

int[] copy = new int[20];

arr.CopyTo(copy, 9); // копіює масив в інший масив, 9 - початковий індекс)  ?
PrintArr("Copy arr: ", copy);

//Array.Clear(arr);
Array.Clear(arr, 5, 3);  // очищає масив, 5 - початковий індекс, 3 - кількість елементів
PrintArr("Clear arr: ", arr);

Array.Resize(ref arr, 3);// замість & - ref, 3 - новий розмір масиву
PrintArr("Resize arr: ", arr);

Array.Sort(arr); // сортує масив    
PrintArr("Sorted arr: ", arr);

Console.WriteLine($"Find 5 -->{Array.IndexOf(arr, 5)}"); // шукає індекс елемента 5, якщо не знайде - поверне -1
Console.WriteLine($"Find 55 -->{Array.IndexOf(arr, 55)}");
Console.WriteLine($"Max element -->{arr.Max()}");
Console.WriteLine($"Min element -->{arr.Min()}");
Console.WriteLine($"Average element -->{arr.Average()}");
Console.WriteLine($"Sum element -->{arr.Sum()}");
Console.WriteLine($"Rank -->{arr.Rank}");// скаже якого виміру наш масив, одновимірний і т.д

int[,] mass = new int[2, 2];
Console.WriteLine($"Rank -->{mass.Rank}");// скаже що наш  масив двовимірний 

PrintArr("Original arr: ", arr);
ModifyArr(arr, 5);
PrintArr("Modify arr: ", arr);

int[] arr_new = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
ShowArr("Arr: ", arr_new);
ShowArr("Arr: ", new int[] { 100, 200, 300, 400 });
ShowArr("Arr: ", 100, 200, 300, 400, 500, 600);
ShowArr("Arr: ", 100, 200);

int[] array = new int[15];

double[] array_d = new double[15];
Random rand = new Random();
for (int i = 0; i < array.Length; i++)
{
    array[i] = int.Parse(Console.ReadLine()!);

    // array[i] = rand.Next(1, 100) + rand.NextDouble();
    array[i] = rand.Next(1, 100);
    Console.Write(array[i] + " ");
}
Console.WriteLine();





#endregion
void ShowArr(string text, params int[] arr) // params - дозволяє передавати змінну кількість аргументів(initialize list),  params int[] arr - масив цілих чисел
{
    Console.Write(text + " ");
    foreach (var elem in arr)
    {
        Console.Write(elem);
    }
    Console.WriteLine();
}

void ModifyArr(int[] arr, int modifier)
{
    for (int i = 0; i < arr.Length; i++)
    {
        arr[i] *= modifier;
    }
}

void PrintArr(string text, int[] arr)
{
    Console.Write(text + " ");
    foreach (var elem in arr)
    {
        Console.Write(elem);
    }
    Console.WriteLine();
}

//function
//class