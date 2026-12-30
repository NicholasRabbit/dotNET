namespace O_PropertiesAndFields;

public class PropertyTest
{
    static void Main(string[] args)
    {
        Person person = new Person();
        person.FirstName = "Jerry";
        person.MiddleName = "Ben";
        Console.WriteLine("Age: {0}", person.Age);
        
    }
}


class Person
{
    public string? FirstName;   // It is a "Field".

    public string? MiddleName { get; set; }     // It is a "Property" of this instance.

    public string? LastName
    {
        get
        {
            return "Tom";
        }
    }

    public int Age
    {
        get; set;
    }
}
