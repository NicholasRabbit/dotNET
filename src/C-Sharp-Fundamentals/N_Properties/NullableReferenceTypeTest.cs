namespace N_NullableReferenceType;

public class NullableReferenceTypeTest
{
    static void Main(string[] args)
    {
        Person person = new Person();

        string? name = person.GetFirstName();
        if (name != null)
            Console.WriteLine(name.Length);
        
        //
        Console.WriteLine(name.Length);
    }
}

class Person
{
    // ? is a mark of "nullable reference type", which indicates that this field could be null.
    private string? FirstName;  // This is an instance field.
    private string MiddleName;

    public string GetFirstName()
    {
        return this.FirstName;
    }

    public string GetMiddleName()
    {
        return this.MiddleName;
    }


}
