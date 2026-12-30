using System.Collections;
using System.Dynamic;

namespace Q_ObjectsTest;


public class ObjectsTest
{
    static void Main(string[] args)
    {
        // 1. How to create an object and initialise it?
        // 1.1 Access to public members and initialise them.
        Car car = new Car();
        car.Make = "TOYOTA";
        car.Model = "Corolla";
        car.VIN = "T1";

        // 1.2 Initialise an object with a constructor.
        Car car1 = new Car("H1", "Honda", "Civic", new DateTime(1990, 1, 1));

        // 1.3. Object initialiser. Do note that it is used for public members only.
        Car car2 = new Car()
        {
            Make = "Nissan",
            Model = "Altima",
            VIN = "N1",
            
        };

        Book book = new Book();
        book.Title = "The Lord of Rings";
        book.Author = "J.R.R.Tolkien";
        // book.ISBN = "I1";    // It is a private property.

    }
}


class Car
{
    public string? VIN { get; set; }
    public string? Model { get; set; }
    public string? Make { get; set; }
    private DateTime? Year { get; set; }

    public Car()
    {
    }

    public Car(string? vin, string? model, string? make, DateTime year)
    {
        VIN = vin;
        Model = model;
        Make = make;
        Year = year;
    }

}

class Book
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    private string? ISBN { get; set; }
}
