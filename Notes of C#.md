### 1. C# and Java

[Comparison of C# and Java.](https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/tips-for-java-developers)

#### C# Terminology

##### 1) Solution and Project 

A solution is a container where many projects reside. A project normally is compile to one output such as `exe` or `dll`. Do note that solution is not like the parent project in Maven even though they are higher in the hierarchy of projects. The reason is in # projects don't depend on a solution but on each other if necessary. 

#### Modifiers 

[Access modifiers in C#](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/access-modifiers)

| Caller's location                      | `public` | `protected internal` | `protected` | `internal` | `private protected` | `private` |
| -------------------------------------- | :------: | :------------------: | :---------: | :--------: | :-----------------: | :-------: |
| Within the class                       |    ✔️️     |          ✔️           |      ✔️      |     ✔️      |          ✔️          |     ✔️     |
| Derived class (same assembly)          |    ✔️     |          ✔️           |      ✔️      |     ✔️      |          ✔️          |     ❌     |
| Non-derived class (same assembly)      |    ✔️     |          ✔️           |      ❌      |     ✔️      |          ❌          |     ❌     |
| Derived class (different assembly)     |    ✔️     |          ✔️           |      ✔️      |     ❌      |          ❌          |     ❌     |
| Non-derived class (different assembly) |    ✔️     |          ❌           |      ❌      |     ❌      |          ❌          |     ❌     |

### 2. C\# and .NET

What is .NET?

.NET is just a platform where C# programs can run on it. It is like a JDK. It is not a compiler of C#, but incorporate a compiler of C#. 

### 3. From C# to Instructions of CPU

<img src="note-images/1793756871166.png" alt="1793756871166" style="zoom:50%;" />

1. First of all, a C# program is compiled to IL assembly, IL is short for Intermediate Language and it is CPU-independent. In other words, Intermediate Language can 

   > The command of the compiler of C# is `csc`. It is in [csc](C:\Windows\Microsoft.NET\Framework\v4.0.30319\css.exe. ) of a Windows OS.  Add it to the Path of your operating system. 
   >
   > Run it and an executable will be generated. (in Windows).
   >
   > ```c#
   > using System;
   > 
   > public class HelloWorld {
   > 	static void Main() {
   > 		Console.WriteLine("Hello world!");
   >         Console.ReadLine();		// To keep the console stay. 
   > 	}
   > }
   > ```
   >
   > Note that if we double click `hello.exe`, a console will be closed immediately after displaying the `"Hello world!"`. In order to keep the terminal open, enter `Console.ReadLine();` after the `Console.WriteLine(...)`. 
   >
   > Compile the source. 
   >
   > ```c#
   > csc hello.cs
   > # hello.exe is generated in a Windows OS. 
   > ```

2. Then the IL assembly is loaded to CLR, [common language runtime](https://learn.microsoft.com/en-us/dotnet/standard/clr), consists of JIT. CLR is platform-specified. JIT compile the IL to native ISAs for x86, or ARM. 

### 4. String

1) `string` is lowercase, which is not capitalised as that in Java. 

2) `string?`: [nullable reference type](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/null-safety/nullable-reference-types). 

```c#
public string? name;	// It tells the compiler that the name could be now.
public string name; 	// It informa the compiler that the "name" must not be now.
```

The `string` and `string?` are the same in runtime. They are different in compile time. `string?` instructs the compiler not to check whether the value of name is null or not, namely I allow it to be null. Whereas, `string name` indicates that the `name` must not be null or a programmer doesn't not intend to set it to `null`. 	

Why is it used? 

It helps programmers to reduce the `NullReferenceException`. If it is `string name = ;`, the compiler knows that I don't want it be `null`. Thus, it will warn me if name is `null` during compiling time. If `string ? name = ;` is declared, the compiler knows that I allow the `name` to be `null` and won't warn when it is probably `null`. 

### 5. Loop

#### 1) `foreach` 

The `foreach` in C# is different from that in Java. It is exactly `foreach` in the code instead of `for`. 
It is "for (int num : arr)" in the latter. 

```c#
 // Note that the "i" is an element in the arr, not an index.
 foreach (int i in arr)		// It is "foreach". 
 {
     // A bug: at the last loop, "i" is 5, therefore, arr[5] is out of the bound.
     Console.WriteLine("foreach: {0}", arr[i]);    
     // 
     Console.WriteLine("i is {0}", i);
 }
```

### 6. `==` compares strings

In C#, `==` compares the contents of strings, not references like in Java. 

```c#
  string result = Console.ReadLine();
  /*
   * Note that in C#, "==" compares contents of two strings, which is different with that in Java.
   */ 
  if ("1" == result)  // If the input is "1", it is true. 
  {
      Console.WriteLine("Print Numbers");
  } 
```

### 7. Decimal(`0.1M`)

In C#, a floating number like `0.1` is a double by default. Whereas, the double `0.1` is rounded number and it is not exactly the `0.1` in arithmetic. See my note of `float2int.c` in `2.4.3 Example Numbers` of CSAPP. 

In order to represent the accurate decimal numbers, C# and Java use `decimal` and `BigDecimal`, respectively. 

### 8. Instance and static method

It is the same with that in java, a static method can be called within an instance method. However, an instance method should be called by an instance variable. 

```c#
    static main(string[] args) {
        new Program().doSome();
    }       

   private void doSome()
   {
       Console.WriteLine("An instance me");
       doOther();
   }
   static void doOther()
   {
       Console.WriteLine("do other");
   }
```

### 9. Property

[Property](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/properties) is a mixture of field and method in C#, which is not a member in Java. 

As can be seen, the structure of a property in C# class is as same as that of a constructor except that the name is not the name of class but a "Field". 

```C#
class Person
{
    public string? FirstName;   // It is a "Field".

    public string? MiddleName { get; set; }     // It is a "Property" of this instance.

    public string? LastName  // It is a property, too.
    {
        get
        {
            return "Tom";
        }
    }

    public int Age		// A property. 
    {
        get; set;
    }
```



### 10. Debug and Release

Usually in Visual Studio, when a project is built, it is the "Debug" mode that applies. In the `...\bin\Debug\net9.0`, many objects are generated, including `helloworld.exe`. If we enter `helloworld.exe` in the CLI, the program runs. 

When "Release" is selected in Visual Studio, `...\bin\Release\net9.0` is generated.

"Debug" is used when you are troubleshooting, the program runs slower than the "Release", and "Release" is used when you want to release your program. 

### 11. Reference and Dependency

As "dependency" in a project of Java,  we can create a library or reference in C#, which is an analogy of dependency in Java. There are substantial number of open-source class library in the "NuGet" package management. Besides, we can create our own class library and reference it in projects. 

> NuGet in .NET act as Maven in a project of Java. 

How to create a class library manually? 

In a C# Solution, create a new project of "Class Library"(C#). Note that it is only a library without `main` method when it is generated automatically. 

**How to reference reference outside of a class library create by us?** 

There are two ways. 

(1) One is importing a `.dll`  manually  from the class library. 

Assume that I have created a new project named `MyCodeLibrary` in a new solution as a "Class Library" in which there is a program as follows: 

```c#
using System.Net;
namespace MyCodeLibrary
{
    public class Scrape
    {
        public string ScrapePage(string url)
        {
            WebClient client = new WebClient();
            return client.DownloadString(url);
        }
        public string ScrapeWebPage(string url, string path)
        {
            WebClient client = new WebClient();
            string reply = client.DownloadString(url);
            File.WriteAllText(@"D:\c-sharp-test\scrape-webpage.html", reply);
            return reply;
        }
    }
}
```

Then create a new project named `MyClient` in a new solution so there are two solutions where `MyClient` is in one and `MyCodeLibrary` in the other. The right click "Dependencies" in `MyClient` and "Add Project Reference". 

<img src="note-images/1797371947187.png" alt="1797371947187" style="zoom:50%;" />

Then "Browse" and find the `MyCodeLibrary.dll` in the "/Release/..". 

<img src="note-images/1797372049386.png" alt="1797372049386" style="zoom: 33%;" />

`MyCodeLibrary` will be added to "Assemblies".  When `MyClients` runs, the `MyCodeLibrary.dll` is copied to the `MyClient\bin\Debug\net9.0`. 

(2) Alternatively, we can create `MyCodeLibrary` and `MyClient` in the same "Solution". Use the `MyCodeLibrary` in `MyClient` . 

Right click "Dependencies" and select "Add Project Reference". Find `MyCodeLibrary` and add it. 

<img src="note-images/1797374639217.png" alt="1797374639217" style="zoom:50%;" />

Actually, we can use program like `Scrape.cs` in `MyCodeLibrary` directly without importing it as above since the dependency will be imported automatically in the same solution. 

### 12. Object

### 13. Collection 

1) Note that `IList` is the superclass of `List` in C#, which is not as same as the `List` in Java. 