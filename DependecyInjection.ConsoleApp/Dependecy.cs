using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependecyInjection.ConsoleApp;

class Cekic
{
   public void Use() { Console.WriteLine("Çekiç Kullanıldı ");}
}

class Civi
{
    public void Use() { Console.WriteLine("Çekiç Kullanıldı "); }
}

class Builder
{
    public void BuilderHose()
    {
        var cekic = new Cekic();
        var civi = new Civi();

        cekic.Use();
        civi.Use();

        Console.WriteLine("Ev İnşa Edildi");
    } 


}
