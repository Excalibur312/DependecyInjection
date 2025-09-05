using DependecyInjection.ConsoleApp;

class Builder
{
    Civi _civi;
    Cekic _cekic;

    public Builder (Civi civi, Cekic cekic)
    {
        _civi = civi;
        _cekic = cekic;
    }


    public void BuildHouse()
    {
        _cekic.Use();
        _civi.Use();
        Console.WriteLine("Ev İnşa Edildi");
    }
}