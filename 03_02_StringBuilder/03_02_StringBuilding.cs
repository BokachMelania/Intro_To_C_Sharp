using System.Runtime.CompilerServices;

using System.Text;

string str = "Hello";
Console.WriteLine($"Size : {str.Length}");

str += "bla ";
Console.WriteLine($"Size : {str.Length}");
str += "bla ";
Console.WriteLine($"Size : {str.Length}");
str += "bla ";
Console.WriteLine($"Size : {str.Length}");
str += "bla ";
str += "bla ";
str += "bla ";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
Console.WriteLine(str);


StringBuilder builder = new StringBuilder();
Console.WriteLine($"Size : {builder.Length}");
Console.WriteLine($"Capacity : {builder.Capacity}");

builder.Append("Hello");
builder.Append("Hello");
builder.Append("Hello");
builder.Append("Hello");
builder.AppendLine("Hello");
Console.WriteLine(builder);
Console.WriteLine($"Size : {builder.Length}");
Console.WriteLine($"Capacity : {builder.Capacity}");

builder.Append("Hello");
builder.Append("Hello");
builder.Append("Hello");
builder.Append("Hello");
builder.AppendLine("Hello");
Console.WriteLine(builder);
Console.WriteLine($"Size : {builder.Length}");
Console.WriteLine($"Capacity : {builder.Capacity}");


string s1 = "hello";
int id1 = RuntimeHelpers.GetHashCode(s1);
s1 = "hella";
int id2 = RuntimeHelpers.GetHashCode(s1);
Console.WriteLine($"ID {id1}");
Console.WriteLine($"ID {id2}");
Console.WriteLine($"ID змінився: {id1 != id2}");

foreach (char letter in s1)
{
    Char.IsLower(letter);
}