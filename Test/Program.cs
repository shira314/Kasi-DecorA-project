using Model;
using ViewModel;

CountriesDB db = new CountriesDB();
CountriesList dl = db.SelectAll();
foreach (var item in dl)
{
    Console.WriteLine(item);
}
Countries countriesToUpdate = dl[1];
countriesToUpdate.CountryName += "HEY";
db.Update(countriesToUpdate);
int x = db.SaveChanges();
Console.WriteLine($"{x} rows were updated");

//CategoriesDB aa = new CategoriesDB();
//CategoriesList ab = aa.SelectAll();
//foreach (Categories p in ab)
//{
//    Console.WriteLine(p.CategoryName);
//}
//Categories categoriesToUpdate = ab[0];
//categoriesToUpdate.CategoryName += "HEY";
//aa.Update(categoriesToUpdate);
//int x = aa.SaveChanges();
//Console.WriteLine($"{x} rows were updated");
//Categories categoriesToInsert = ab[0];
//categoriesToInsert.CategoryName += "vhh";
//aa.Insert(categoriesToInsert);
//int x2 = aa.SaveChanges();
//Console.WriteLine($"{x2} rows were inserted");

//ItemColorDB aaa = new ItemColorDB();
//ItemColorList abb = aaa.SelectAll();
//foreach (var item in abb)
//{
//    Console.WriteLine(item);

//}
//ItemColor itemColorToUpdate = abb[0];
//itemColorToUpdate.ColorName += "HEY";
//aaa.Update(itemColorToUpdate);
//int x = aaa.SaveChanges();
//Console.WriteLine($"{x} rows were updated");

//ItemPatternDB aaaa = new ItemPatternDB();
//ItemPatternList abbb = aaaa.SelectAll();
//foreach (var item in abbb)
//{
//    Console.WriteLine(item);

//}
//ItemPattern itemPatternToUpdate = abbb[0];
//itemPatternToUpdate.Pattern += "HEY";
//aaaa.Update(itemPatternToUpdate);
//int x = aaaa.SaveChanges();
//Console.WriteLine($"{x} rows were updated");

//CustomerDB aaaab = new CustomerDB();
//CustomerList abba = aaaab.SelectAll();
//foreach (var item in abba)
//{
//    Console.WriteLine(item);

//}
//Customer customerToUpdate = abba[0];
//Customer customerToUpdate1 = abba[3];
//customerToUpdate1.Address += "HEY";
//customerToUpdate.Country=dl.Last();
//aaaab.Update(customerToUpdate1);
//aaaab.Update(customerToUpdate);
//int x1 = aaaab.SaveChanges();
//Console.WriteLine($"{x1} rows were updated");
//Customer customerToUpdate = abba[0];
//customerToUpdate.UserName += "HEY";
//aaaab.Update(customerToUpdate);
//int x = aaaab.SaveChanges();
//Console.WriteLine($"{x} rows were updated");

//OrderDB aaaabb = new OrderDB();
//OrderList abbaa = aaaabb.SelectAll();
//foreach (var item in abbaa)
//{
//    Console.WriteLine(item);

//}


//ItemsDB aaaabba = new ItemsDB();
//ItemsList abbaab = aaaabba.SelectAll();
//foreach (var item in abbaab)
//{
//    Console.WriteLine(item);

//}
//ShippingAreasDB ca = new ShippingAreasDB();
//ShippingAreasList cb = ca.SelectAll();
//foreach (var item in cb)
//{
//    Console.WriteLine(item);
//}

//PaymentDB cba = new PaymentDB();
//PaymentList cab = cba.SelectAll();
//foreach (var item in cab)
//{
//    Console.WriteLine(item);
//}

ItemCartDB cbaa = new ItemCartDB();
ItemCartList caab = cbaa.SelectAll();
foreach (var item in caab)
{
    Console.WriteLine(item);
}

//SubscriptionCustomerDB f = new SubscriptionCustomerDB();
//SubscriptionCustomerList h = f.SelectAll();
//foreach (var item in h)
//{
//    Console.WriteLine(item);
//}


