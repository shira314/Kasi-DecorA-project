using Model;
using ViewModel;

CountriesDB db = new CountriesDB();
CountriesList dl = db.SelectAll();
foreach (var item in dl)
{
    Console.WriteLine(item);
}

