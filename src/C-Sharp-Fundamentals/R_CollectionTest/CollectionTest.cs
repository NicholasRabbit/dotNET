using System.Collections;

namespace R_CollectionTest;

public class CollectionTest
{
    static void Main(string[] args)
    {
        ListTest();
    }

    public static void ListTest()
    {


        Car car1 = new Car();
        car1.Make = "TOYOTA";
        car1.Model = "Corolla";
        car1.VIN = "T1";

        Car car2 = new Car("H1", "Honda", "Civic", new DateTime(1990, 1, 1));

        Car car3 = new Car()
        {
            Make = "Nissan",
            Model = "Altima",
            VIN = "N1",

        };

        Book book = new Book();
        book.Title = "The Lord of Rings";
        book.Author = "J.R.R.Tolkien";
        // book.ISBN = "I1";    // It is a private property.


        /*
         * List
         */
        // 1. As in Java, "generics" is used in C# as well.
        // Not using generics. Literally, I can add any objects in the list. It is not safe. 
        IList list1 = new ArrayList();
        list1.Add(car1);
        list1.Add(book);

/*        foreach (Car c in list1)
        {
            Console.WriteLine(c.Make);   // An exception occurs when the item is an instance of Book. 
        }
*/
        // Using generics. Note that ArrayList in C3 has no generics as that in Java, but List has. 
        List<Car> list2 = new List<Car>();

        // 2. Collection initialiser.
        List<Car> list3 = new List<Car>()
        {
            new Car { Make = "Lexus", Model = "LS350", VIN = "L101" },
            new Car { Make = "Suzuki", Model = "Swift", VIN = "S101" }
        };

        foreach (Car c in list3)
        {
            Console.WriteLine(c.Make);
        }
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
