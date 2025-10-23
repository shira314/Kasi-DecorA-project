using Model;
using ViewModel;

CountriesDB db = new CountriesDB();
CountriesList dl = db.SelectAll();
foreach (var item in dl)
{
    Console.WriteLine(item);
}
CategoriesDB aa = new CategoriesDB();
CategoriesList ab = aa.SelectAll();
foreach (var item in ab)
{
    Console.WriteLine(item);
   
}
ItemColorDB aaa = new ItemColorDB();
ItemColorList abb = aaa.SelectAll();
foreach (var item in abb)
{
    Console.WriteLine(item);
    
}
ItemPatternDB aaaa = new ItemPatternDB();
ItemPatternList abbb = aaaa.SelectAll();
foreach (var item in abbb)
{
    Console.WriteLine(item);
    
}
CustomerDB aaaab = new CustomerDB();
CustomerList abba = aaaab.SelectAll();
foreach (var item in abba)
{
    Console.WriteLine(item);
    
}

OrderDB aaaabb = new OrderDB();
OrderList abbaa = aaaabb.SelectAll();
foreach (var item in abbaa)
{
    Console.WriteLine(item);
    
}
ItemsDB aaaabba = new ItemsDB();
ItemsList abbaab = aaaabba.SelectAll();
foreach (var item in abbaab)
{
    Console.WriteLine(item);
    
}
ShippingAreasDB ca = new ShippingAreasDB();
ShippingAreasList cb = ca.SelectAll();
foreach (var item in cb)
{
    Console.WriteLine(item);
   
}

