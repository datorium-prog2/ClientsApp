using System;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Welcome to our store!");
        
		try
		{
			var client1 = new Client("Anna", 19)
			{
				Email = "ann@somemail.com",
				Group = "12A",
				// Id = "t8745837y4r7483"
			};
			client1.Introduce();			
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Error description: {ex}");
		}
        
		var client2 = new Client("Oskars", 20);
        client2.Introduce();

        var client3 = new VIPClient("Jenifere", 16, 20);
        client3.Introduce();
        
        
		
		/*
		try
		{
			double a = double.Parse(Console.ReadLine());
			double b = double.Parse(Console.ReadLine());
			Console.WriteLine(Tools.Summa(a, b));
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Error description: {ex}");
		}
		
		Console.WriteLine(Tools.Kvadrats(5));
		Console.WriteLine(Tools.LielsTeksts("Programmēšana ir interesanti!"));
		Console.WriteLine(Tools.Kvadratsakne(-9));
		Console.WriteLine(Tools.ViensDalitsX(0));
		*/
    }
}

public class Client
{
    public static int Counter = 0;

    private string _name;
    private int _age;
    private string _id;

    // Small helper for side effects in expression-bodied members
    private static T LogAndReturn<T>(string message, T value)
    {
        Console.WriteLine(message);
        return value;
    }

    public string Name
    {
        get => _name;
        set => _name = string.IsNullOrWhiteSpace(value)
            ? LogAndReturn("Warning: the new Name does not contain any value, Name is not changed!", _name)
            : value;
    }

    public int Age
	{
		get => _age;
		set
		{
			if (value < 14)
			{
				throw new ArgumentException("Client cannot be younger than 14 years old.");
			}
			_age = value;
		}
	}

    public string Id
    {
        get => _id;
        set => _id = Authentification.Auth()
            ? LogAndReturn("ID successfully changed!", value)
            : LogAndReturn("Authentification failed, you do not have permissions to change the ID!", _id);
    }

    public string Email { get; set; }
    public string Group { get; set; }

    public Client(string name, int age)
    {
        Name = name;
        Age = age;
        _id = Guid.NewGuid().ToString();
        Group = "12c";
        Counter += 1;
    }

    public virtual void Introduce() =>
        Console.WriteLine($"Client Nr: {Counter} from the group {Group} {Name} is {Age} years old. My email is: {Email} ID: {Id}");
}


public class VIPClient : Client
{	
	public int Discount {get; set;}
	
	public VIPClient(string name, int age, int discount) : base(name, age)
	{
		Discount = discount;
	}
	
	public override void Introduce() =>
        Console.WriteLine($"VIP Client Nr: {Counter} from the group {Group} {Name} is {Age} years old. My email is: {Email} ID: {Id}");
}


public class Authentification
{
    private const int PIN = 9876;

    public static bool Auth() =>
        int.TryParse(Console.ReadLine(), out var pin) && pin == PIN;
}

public class Tools
{
    public static int Kvadrats(int x) => x * x;
    
    public static string LielsTekstsLambda(string text) => string.IsNullOrWhiteSpace(text) ? "ERROR!" : text.ToUpper();
    
    public static string LielsTeksts(string text)
    {
        if(string.IsNullOrWhiteSpace(text))
        {
            return "ERROR!";
        }
        else
        {
            return text.ToUpper();
        }
    }
    
    public static double Kvadratsakne(double x) => Math.Sqrt(x);
	
	public static double ViensDalitsX(double x) => 1 / x;
	
	public static double Summa(double a, double b) => a + b;
}
