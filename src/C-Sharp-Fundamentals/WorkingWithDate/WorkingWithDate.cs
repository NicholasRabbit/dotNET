namespace K_WorkingWithDate;
public class WorkingWithDate
{
    static void Main(string[] args)
    {
        DateTime dateTime = DateTime.Now;
        Console.WriteLine(dateTime.ToString());

        var addDays = dateTime.AddDays(1);
        Console.WriteLine(addDays);

        DateTime myBirthday = new DateTime(1966, 12, 3);
        Console.WriteLine(myBirthday.ToShortDateString());

        // How many days have I lived?
        DateTime someonesBirthday = DateTime.Parse("13/12/1900");
        TimeSpan age = DateTime.Now.Subtract(someonesBirthday);
        Console.WriteLine(age.TotalDays);
    }
}
