### 1. C# and Java

[Comparison of C# and Java.](https://learn.microsoft.com/en-us/dotnet/csharp/tour-of-csharp/tips-for-java-developers)

### 2. C\# and .NET

What is .NET?

.NET is just a platform where C# programs can run on it. It is like a JDK. It is not a compiler of C#, but incorporate a compiler of C#. 

### 3. Compiler of C#

The command of the compiler of C# is `csc`. It is in [csc](C:\Windows\Microsoft.NET\Framework\v4.0.30319\css.exe. ) of a Windows OS.  Add it to the Path of your operating system. 

Run it and an executable will be generated. (in Windows).

```c#
using System;

public class HelloWorld {
	static void Main() {
		Console.WriteLine("Hello world!");
        Console.ReadLine();		// To keep the console stay. 
	}
}
```

Compile the source. 

```shell
csc hello.cs
# hello.exe is generated in a Windows OS. 
```

Note that if we double click `hello.exe`, a console will be closed immediately after displaying the `"Hello world!"`. In order to keep the terminal open, enter `Console.ReadLine();` after the `Console.WriteLine(...)`. 

### 4. String

`string` is lowercase, which is not capitalised as that in Java. 