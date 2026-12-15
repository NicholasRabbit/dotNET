### 1.  JAVA vs .NET

| Java                       | .NET                                    |
| -------------------------- | --------------------------------------- |
| Programming platform       | Programming platform                    |
| Java language              | C#, F#, Visual Basic (.NET), etc.       |
| JVM (Java Virtual Machine) | CLR (Common Language Runtime)           |
| Java bytecode (.class)     | CIL/MSIL (Common Intermediate Language) |
| JRE                        | .NET Runtime                            |
| JDK                        | .NET SDK                                |
| Java Standard Library      | .NET Base Class Library (BCL)           |

### 2. .NET Commands

```powershell
dotnet --version
dotnet --info
dotnet --list-sdks
```



### 3. Build a new project with .NET CLI

1) Create a new console app.

```powershell
# In /helloworld, use .net 9.0.
dotnet new console
```

Note that the `dotnet new console` creates a top-level statement.  Neither is there a main method nor a class. 

 2) Build the project. 

```powershell
# Open the Porgram.cs and edit it. Then run the following commands.
dotnet restore
dotnet run		# 

# We can also run the .dll directly in the folder of `helloworld`.
# It will output "Hello world!" any sentences you write. 
dotnet bin/Debug/net9.0/helloworld.dll 	# Runing the Intermediate Language directly.
```



```c#
// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, .Net Core!");
```



[How .NET CLI runs your code?](https://mattwarren.org/2016/07/04/How-the-dotnet-CLI-tooling-runs-your-code/)

.NET Commands

```powershell
# Build the current project.
dotnet build
# Build and redirect to a new folder. 
dotnet build --output myApp 
```



### 4. .NET CLR

[CLR](https://learn.microsoft.com/en-us/dotnet/standard/clr): Common Language Runtime. 





