using System;
using System.Collections.Generic;
using System.Text;

partial class Freezer //constructor
{
    // 3. Створити статичний конструктор для ініціалізації статичних полів.
    static Freezer()
    {
        firm = "samsung";
        color = "white";
    }

    //4. Обов'язковою вимогою є реалізація декількох перевантажених конструкторів, 
    //аргументи яких визначаються студентом,
    //виходячи із специфіки реалізованого класу і
    //так само реалізація конструктора за замовчуванням. 

    // параметризований
    public Freezer(decimal price, double maxTemperature, double minTemperature, int height, int width)
    {
        Price = price;  //
        MaxTemperature = maxTemperature;
        MinTemperature = minTemperature;
        Height = height;
        Width = width;
    }
    // за замовчуванням (без параметрів)
    public Freezer() : this(0, 0, 0, 0, 0) { }
    // перевантажений конст
    public Freezer(double maxtemp, double mintemp) : this(0, maxtemp, mintemp, 0, 0) { }

}
partial class Freezer // методи
{
    public void PrintInfo()
    {
        Console.WriteLine(
            $"Price: {price}\n " +
            $"Max temperature: {maxTemperature}\n " +
            $"Min temperature: {minTemperature}\n " +
            $"Height: {height}\n " +
            $"Width: {width}\n " +
            $"Firm: {firm}\n " +
            $"Color: {color}\n "
        );
    }


    //5. Перевизначити алгоритм методу ToString(), 
    //який буде повертати інформацію про об’єкт у вигляді рядка.

    public override string ToString()
    {
        return $"price: {price}\n" +
               $"firm: {firm}\n" +
               $"color: {color}\n" +
               $"max temperature: {maxTemperature}\n" +
               $"min temperature: {minTemperature}\n" +
               $"height: {height}\n" +
               $"width: {width}\n";
    }

}                           


