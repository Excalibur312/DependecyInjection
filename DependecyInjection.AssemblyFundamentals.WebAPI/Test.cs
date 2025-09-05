using System.Globalization;
using System.Reflection;

namespace DependecyInjection.AssemblyFundamentals.WebAPI;

public class Test : ITest
{

    public string Name { get; set; } = "Emre Kaya";


    public int Age { get; set; } = 24;
    public void Method()
    {
        Console.WriteLine("Merhaba");
    }
}
public class Test2 : ITest
{

}

public class AssemblyTest
{
    public void Method()
    {

        //Bilgileri getiren assembly kodu
        var assembly = Assembly.GetExecutingAssembly();

        var types = assembly
            .GetTypes()
            .Where(i => i.IsClass && !i.IsAbstract 
            && typeof(ITest).IsAssignableFrom(i))
            ;


        foreach (var type in types)
        {

        }

    }
}


public static class AAAAAAAA
{

}


public interface ITest;

public abstract class AbstractTest;
