//7. Створити масив (не менше 5 елементів) об'єктів створеного класу та показати інформацію по кожному.
Freezer[] freezer = {

     new Freezer(),
     new Freezer(-5,-23),
     new Freezer(6500,-10,-20,60,60) ,
     new Freezer(8000,20,20,60,60) ,
     new Freezer(10000,-5,-10,-5,-3)

};
foreach (Freezer item in freezer)
{
    Console.WriteLine(item);
}
partial class Freezer  // Поля
{
    //1.Реалізувати не менше п'яти закритих полів (різних типів),що представляють основні характеристики класу.
    private decimal price;
    private double maxTemperature;
    private double minTemperature;
    private int height;
    private int width;

    //2. Створити не менше двох статичних полів (різних типів), що представляють спільні характеристики об'єктів даного класу.
    static private string firm;
    static private string color;

   
}
partial class Freezer // Property
{

    public decimal Price
    {
        get { return price; }
        set {
            if (value > 0)
                price = value;
            else
                price = 0;
        }
    }
    public int Height
    {
        get { return height; }
        set {
            if (value > 0)
                height = value;
            else
                height = 0;
        }
    }
    public int Width
    {
        get { return width; }
        set
        {
            if (value > 0)
                width = value;
            else
                width = 0;
        }
    }
    public double MaxTemperature
    {
        get { return maxTemperature; }
        set
        {
            if (value < 0)
                maxTemperature = value;
            else
                maxTemperature = -15;
        }
    }
    public double MinTemperature
    {
        get { return minTemperature; }
        set
        {
            if (value < 0)
                minTemperature = value;
            else
                minTemperature = -35;
        }
    }
}







