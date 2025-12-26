using C_;
using System.Runtime.CompilerServices;
using static Person;




laaptop lap = new laaptop();

lap.laptop_show();
Console.WriteLine("laptop name ?");
lap.model_name = Console.ReadLine();
lap.color = "Yellow";
lap.rom = 16;
lap.year = 2019;
lap.laptop_show();



















Console.WriteLine("Car Name ?");
string car_name = Console.ReadLine();


        cCar carr = new cCar(car_name);
        carr.Drive();
        Console.ReadKey();
        carr.Stop();
   

Person person = new Person();

Console.WriteLine("Input NationalCode?");
person.NationalCode =Convert.ToDecimal(Console.ReadLine());

Console.WriteLine("Input UserName?");
person.UserName = Console.ReadLine();

person.welcome(person.NationalCode,person.UserName);
int age = Convert.ToInt32(Console.ReadLine());
person.user_age(age);
Console.ReadKey();
















class Person
{
    public enum Seson
    {
        bahar,tabestan,payiz,zemestan
    }


    public enum cash
    {
        toman = 30,Reeal = 6,dollar = 1,frank =2,uro=3,dinar=15
    }

    public void user_age(int age)
    {
        if(age == null)
        {
            Console.WriteLine(0);
        }
        if(age >= 18 && age <= 60)
        {
            Console.WriteLine("javan");
        }
        else
        {
            
            Console.WriteLine("kochic");
        }
    }

    public decimal NationalCode { get; set; }
    public  string UserName {  get; set; }
   
    public void welcome(decimal national,string Username)
    {
        bool login = islogin(national, Username);
        if (login)
        {
            Console.WriteLine("Compeletd");
        }
        else
        {
            Console.WriteLine("Failed");
        }
    }
    
    public bool islogin(decimal NationalCode, string UserName)
    {
        if (NationalCode != null && NationalCode == 6660862242 && UserName == "AhmadMdy")
        {
            return true;
        }
        return false;
    }
}