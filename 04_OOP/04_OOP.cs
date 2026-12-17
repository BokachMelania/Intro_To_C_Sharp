
// internal, protected intetnal - специфікатори доступу

Point point = new Point(10, 15);// heap всі класи references
point.Print();
Console.WriteLine(point.ToString());
point.setX(25);
Console.WriteLine(point.GetX());
point.setX(555);
point.X = 100; // set - int value = 100;
Console.WriteLine(point.X);

point.Salary = 15000;
Console.WriteLine(point.Salary);

//point.Type = "3D Point"; // no set only read

Console.WriteLine(point.Type);
point.Print();

#region  classes
class MyClass
{
    private int number;
    private string name;
    private const float PI = 3.14f;
    private readonly int id = 10; // не зможемо поміняти сталий

    public MyClass()
    {
        id = 100;  // тут мона змінити
    }
    //void SetID(int id)
    //{
    //    this.id = id; // errror
    //}
}
class DerivedClass : MyClass
{

}
#endregion

partial class Point
{
    public void setX(int newx)
    {
        if (newx > 0)
            this.x = newx;
        else
            this.x = 0;
    }
    public void setY(int newy)
    {
        if (newy > 0)
            this.y = newy;
        else
            this.y = 0;
    }

    public int GetY()
    {
        return y;
    }
    public int GetX()
    {
        return x;
    }
}
partial class Point
{

}
partial class Point
{
    private int x;

    // Properties  - поля які робляться в класі і мають set get
    public int X //(value = newX)
    {
        get { return x; }
        set
        {
            if (value > 0)
                this.x = value;
            else
                this.x = 0;
        }

    }
    public int Y //(value = newX)  // завджи з великої букви змінної
    {
        get { return y; }
        set
        {
            if (value > 0)
                this.y = value;
            else
                this.y = 0;
        }

    }

    private decimal salary;

    public decimal Salary
    {
        get { return salary; }
        set
        {
            if (value > 0)
                salary = value;
            else
                salary = 0;
        }
    }



    // Full property  + propfull + TAb
    private string name;

    public string Name  // неоптимізлваний 
    {
        get { return name; }
        set { name = value; }
    }


    // Auto Property  prop + TAb // бкз перевірок поля 
    public string Name { get; set; } // оптим


    public string Type { get; } = " 2D Point";  // readonly


    private int y;

    static int count;

    public Point()
    {
        count = 0;
    }


    public Point() : this(0, 0) { } //base()- делегує до батьківського констуткора

    public Point(int x, int y) // списку ініціалізаторів не має
    {

        X = x; // setX(x);
        Y = y; // setY(y);
        count++;


    }





    public void Print()
    {
        Console.WriteLine($"X: {x}. Y: {y}");
        Console.WriteLine($"Count: {count}");
    }
    public override string ToString()
    {
        return $"X: {x}. Y: {y}";
    }

}

