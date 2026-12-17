
#region Task 1
/* 
Вставити в задану позицію рядка інший рядок.

*/


Console.WriteLine("Enter number line position:  ");
string? num_insert = Console.ReadLine();

string text = "Hello, how are you?";

string insert = "bla-bla-bla-bla";

int where = int.Parse(num_insert);

string new_text = text.Insert(where, insert);
Console.WriteLine($"New text: {new_text}");





#endregion

#region Task 2
/* 
Визначити, чи є рядок паліндромом.
Паліндром – це число, слово або фраза,
яка однаково читається в обох напрямках.
 
*/
string palin = "mama";
string unpalin = "hello";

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

#endregion

#region Task 3
/* 
Дано текст. Визначте відсоткове відношення малих і великих літер до загальної кількості символів в ньому.


 
*/
#endregion



#region Task 1
/* 


 
*/
#endregion
