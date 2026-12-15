namespace ClassAndInstance;


public class ClazzAndInstanceTest
{
    static void Main(string[] args)
    {
        Car car = new Car();
        car.Make = "Toyota";
        car.Model = "Vitz";
        car.Year = 2008;
        car.Colour = "Black";

        Console.WriteLine(car);
        Console.WriteLine("{0}, {1}, {2}, {3}", car.Make, car.Model, car.Year, car.Colour);

        decimal value = car.DetermineMarketValue();
        Console.WriteLine("The car's value is {0}", value);

        Car otherCar = new Car();
        otherCar = car;
        Console.WriteLine("Other car ==> {0}, {1}, {2}, {3}", otherCar.Make, otherCar.Model, otherCar.Year, otherCar.Colour);

        otherCar.Make = "Honda";
        Console.WriteLine("car.Make ==> " + car.Make);

    }
}


class Car
{
    public String Make { get; set; }
    public String Model { get; set; }
    public int Year { get; set; }
    public String Colour { get; set; }

    // It is the same with that in Java, which is that there is a implicit no-argument constructor
    // for every class created by the compiler. If a constructor with arguments is declared manually,
    // this no-argument constructor can't be created, therefore, we should write one.
    public Car()
    {

    }

    public Car(string make, string model, int year, string colour)
    {
        this.Make = make;
        this.Model = model;
        this.Year = year;
        this.Colour = colour;
    }

    public decimal DetermineMarketValue()
    {
        decimal value = 100.0M;
        return value;
    }
}
