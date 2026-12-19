using System.Linq; // для методу All у value.All(char.IsLetter) 


//1
Worker[] worker_masiv = new Worker[5];
for (int i = 0; i < worker_masiv.Length; i++)
{

    worker_masiv[i] = new Worker();
    Console.WriteLine($"Worker {i + 1}");
    while (true)
    {
        try
        {
            Console.WriteLine("Enter your name: ");
            worker_masiv[i].Name = Console.ReadLine();
            Console.WriteLine(" ");
            break;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message); 
           
        }
       
    }
    while (true)
    {
        try
        {
            Console.WriteLine("Enter your last name: ");
            worker_masiv[i].LastName = Console.ReadLine();
            Console.WriteLine(" ");
            break;
        }
        catch (Exception ex)
        {

            Console.WriteLine(ex.Message);
        }
    }
    while (true)
    {
        try
        {
            Console.WriteLine("Enter your patronymic: ");
            worker_masiv[i].Patronymic = Console.ReadLine();
            Console.WriteLine(" ");
            break;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    while (true)
    {
        try
        {
            Console.WriteLine("Enter your age: ");
            worker_masiv[i].Age = int.Parse(Console.ReadLine());
            Console.WriteLine(" ");
            break;
        }
        catch (Exception ex)
        {

            Console.WriteLine(ex.Message);
        }
    }
    while (true)
    {

        try
        {
            Console.WriteLine("Enter your salary(20,000): ");
            worker_masiv[i].Salary = double.Parse(Console.ReadLine());
            Console.WriteLine(" ");
            break;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    while (true)
    {
        try
        {
            Console.WriteLine("Enter your datawork(12.12.12): ");
            worker_masiv[i].Datawork = DateTime.Parse(Console.ReadLine());
            Console.WriteLine(" ");
            break;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

        }
    }

}

// sorted by alfavit
for (int i = 0; i < worker_masiv.Length - 1; i++)
{
    for (int j = 0; j < worker_masiv.Length - 1 - i; j++)
    {
        if (string.Compare(worker_masiv[j].LastName, worker_masiv[j + 1].LastName) > 0)
        {
            Worker temp = worker_masiv[j];
            worker_masiv[j] = worker_masiv[j + 1];
            worker_masiv[j + 1] = temp;
        }
    }
}
for (int i = 0; i < worker_masiv.Length; i++)
{
    worker_masiv[i].PrintInfo();
}
while (true)
{
    try
    {
        Console.Write("Enter experience (year(5)): ");
        int years = int.Parse(Console.ReadLine());
        bool found = false;
        for (int i = 0; i < worker_masiv.Length; i++)
        {
            int experience = DateTime.Now.Year - worker_masiv[i].Datawork.Year;
            if (experience > years)
            {
                Console.WriteLine(worker_masiv[i].LastName);
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("No found");
        break;
    }
    catch (Exception ex )
    {
        Console.WriteLine($"Error: {ex.Message}"); //

    }
   
}

Console.WriteLine("Press to continue...");
Console.ReadKey();

//-------------------------------------------------------------
// 2
Calculator calc = new Calculator();

while (true)
{
    try
    {
        Console.Clear();  //
        Console.WriteLine("Select an action");
        Console.WriteLine("1 - Add ");
        Console.WriteLine("2 - Sub ");
        Console.WriteLine("3 - Mul ");
        Console.WriteLine("4 - Div ");
        Console.WriteLine("0 - Exit");
        int choice = int.Parse(Console.ReadLine());

        string a, b;
        switch (choice)
        {
            case 1:
                try
                {
                    Console.WriteLine("Enter first number:");
                    a = Console.ReadLine();
                    Console.WriteLine("Enter second number:");
                    b = Console.ReadLine();
                    Console.WriteLine($"{a} + {b} = {calc.Add(a, b)}");
                    Console.ReadKey(); // чекає поки натиснуть клавішу(для очищення екрану)
                }
                catch (Exception ex)
                {

                    Console.WriteLine(ex.Message);
                    Console.ReadKey();
                }
                break;
            case 2:
                try
                {
                    Console.WriteLine("Enter first number:");
                    a = Console.ReadLine();
                    Console.WriteLine("Enter second number:");
                    b = Console.ReadLine();
                    Console.WriteLine($"{a} - {b} = {calc.Sub(a, b)}");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.ReadKey();
                }
                break;
            case 3:
                try
                {
                    Console.WriteLine("Enter first number:");
                    a = Console.ReadLine();
                    Console.WriteLine("Enter second number:");
                    b = Console.ReadLine();
                    Console.WriteLine($"{a} * {b} = {calc.Mul(a, b)}");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.ReadKey();
                }
                break;
            case 4:
                try
                {
                    Console.WriteLine("Enter first number:");
                    a = Console.ReadLine();
                    Console.WriteLine("Enter second number:");
                    b = Console.ReadLine();
                    Console.WriteLine($"{a} / {b} = {calc.Div(a, b)}");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.ReadKey();
                }
                break;
            case 0:
                Console.WriteLine("Exit");

                return;
            default:
                Console.WriteLine("Incorrect choice");
                Console.ReadKey();
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine(ex.Message);
        Console.ReadKey();

    }
}

#region Task Worker  
//Завдання 1:
//Описати клас з ім'ям Worker, що містить наступні поля:
//прізвище та ініціали працівника;
//вік працівника;
//ЗП працівника;
//дата прийняття на роботу.
//Написати програму, що виконує наступні дії:

//введення з клавіатури даних в масив, що складається з п'яти елементів типу Worker (записи повинні бути впорядковані за алфавітом);
//якщо значення якогось параметру введено не в відповідному форматі - згенерувати відповідний exception.
//вивід на екран прізвища працівника, стаж роботи якого перевищує введене з клавіатури значення.
//Рекомендація: перевірку формата даних та генерацію винятку виконуйте в блоці set{} для кожної властивості класа Worker. 


class Worker
{
    private string name;
    private string last_name;
    private string patronymic;
    private int age;
    private double salary;
    private DateTime datawork;
    public void PrintInfo()
    {
        Console.WriteLine($"Last name: {last_name}\n" +
            $"Name: {name}\n" +
            $"Patronymic: {patronymic}\n" +
            $"Age: {age} \n" +
            $"Salary: {salary} \n" +
            $"Data work: {datawork} \n");
    }
    public double Salary
    {
        get { return salary; }
        set
        {
            if (value > 0)
                salary = value;
            else
                throw new Exception("Salary must be greater than 0");
        }
    }
    public int Age
    {
        get { return age; }
        set
        {
            if (value > 20 && value < 60)
                age = value;
            else
                throw new Exception("Age must be greater than 20 and less than 60");
        }
    }
    public DateTime Datawork
    {
       get { return datawork; }
        set
        {
            if (value <= DateTime.Now)
                datawork = value;
            else
                throw new Exception("Date must not be in the future");
        }
    } 

    public string Name
    {
        get { return name; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value) && value.All(char.IsLetter)) //value.All(char.IsLetter - перевіряє кожен символ рядка чи він є літерою(true)
                name = value;
            else
                throw new Exception("Name cannot contain spaces.Name must consist only of letters ");
        }
    }

    public string LastName
    {
        get { return last_name; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value) && value.All(char.IsLetter)) 
                last_name = value;
            else
                throw new Exception("Last name cannot contain spaces.Last name must consist only of letters ");
        }
    }

    public string Patronymic
    {
        get { return patronymic; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value) && value.All(char.IsLetter)) 
                patronymic = value;
            else
                throw new Exception("Patronymic cannot contain spaces.Patronymic must consist only of letters ");
        }
    }
}


#endregion


#region Calculator
/*
Завдання 2:
Створіть клас Calculator.
У класі реалізувати чотири методи для арифметичних дій:
1.	Add – додавання
2.	Sub – віднімання
3.	Mul – множення
4.	Div - ділення.
Метод ділення повинен робити перевірку ділення на нуль, якщо перевірка не проходить, згенерувати виключення.
Користувач вводить значення, над якими хоче зробити операцію і вибирає саму операцію. При виникненні помилок повинні генеруватися виключення
*/



class Calculator
{
    public double Add(string a, string b)
    {
        double x, y;
        if (double.TryParse(a, out x) && double.TryParse(b, out y)) // перевіряє чи a і  b є числами якщо так то записує їх у змінні x та y
            return x + y;
        else
            throw new Exception("Incorrect value");
    }
    public double Sub(string a, string b)
    {
        double x, y;
        if (double.TryParse(a, out x) && double.TryParse(b, out y))
            return x - y;
        else
            throw new Exception("Incorrect value");
    }
    public double Mul(string a, string b)
    {
        double x, y;
        if (double.TryParse(a, out x) && double.TryParse(b, out y))
            return x * y;
        else
            throw new Exception("Incorrect value");
    }
    public double Div(string a, string b)
    {
        double x, y;
        if (double.TryParse(a, out x) && double.TryParse(b, out y))
        {
            if (y == 0)
                throw new Exception("You cannot divide by zero");
            return x / y;
        }
        else
            throw new Exception("Incorrect value");
    }

}
#endregion