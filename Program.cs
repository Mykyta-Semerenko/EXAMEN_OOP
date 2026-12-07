
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;
interface IPrintable
{
    void Print();
}
class Medicine : IPrintable, IComparable<Medicine>
{
    public string Name { get; set; } = "";
    public double Price { get; set; }
    public Medicine() { }
    public Medicine(string name, double price)
    {
        Name = name;
        Price = price;
    }
    public void Print() => Console.WriteLine($"{Name} - {Price} грн");
    public int CompareTo(Medicine other) => Price.CompareTo(other.Price);
}
class Customer
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public Customer() { }
    public Customer(string first, string last)
    {
        FirstName = first;
        LastName = last;
    }
}
class Purchase
{
    public string LastName { get; set; } = "";
    public string MedicineName { get; set; } = "";
    public double Price { get; set; }
    public Purchase() { }
    public Purchase(string last, Medicine medicine)
    {
        LastName = last;
        MedicineName = medicine.Name;
        Price = medicine.Price;
    }
}
class Pharmacy
{
    public List<Medicine> Medicines { get; set; } = new();
    public List<Customer> Customers { get; set; } = new();
    public List<Purchase> Purchases { get; set; } = new();
    public void Buy(string last, string name)
    {
        var customer = Customers.FirstOrDefault(c => c.LastName == last);
        var medicine = Medicines.FirstOrDefault(m => m.Name == name);
        if (customer != null && medicine != null)
            Purchases.Add(new Purchase(last, medicine));
        else
            Console.WriteLine("Клієнта або ліки не знайдено!");
    }
    public double CustomerTotal(string last) =>
        Purchases.Where(p => p.LastName == last).Sum(p => p.Price);
    public double Revenue() => Purchases.Sum(p => p.Price);
    public void Save() =>
        File.WriteAllText("pharmacy.json", JsonSerializer.Serialize(this));
    public void Load()
    {
        if (File.Exists("pharmacy.json"))
        {
            var p = JsonSerializer.Deserialize<Pharmacy>(File.ReadAllText("pharmacy.json"));
            if (p != null)
            {
                Medicines = p.Medicines ?? new();
                Customers = p.Customers ?? new();
                Purchases = p.Purchases ?? new();
            }
        }
    }
}
class Program
{
    static void Main()
    {
      
        Pharmacy p = new Pharmacy();
        p.Load();

        Console.WriteLine("===== АПТЕКА =====");

        Console.WriteLine("\nЛІКИ:");
        Console.WriteLine("Кількість: " + p.Medicines.Count);

        foreach (var m in p.Medicines)
            Console.WriteLine(m.Name + " - " + m.Price + " грн");

        Console.WriteLine("\nКЛІЄНТИ:");
        Console.WriteLine("Кількість: " + p.Customers.Count);

        foreach (var c in p.Customers)
            Console.WriteLine(c.FirstName + " " + c.LastName);

        Console.WriteLine("\nКількість покупок: " + p.Purchases.Count);

        {
            Console.WriteLine("\n1. Додати ліки");
            Console.WriteLine("2. Зареєструвати клієнта");
            Console.WriteLine("3. Купити ліки");
            Console.WriteLine("4. Сума покупок клієнта");
            Console.WriteLine("5. Виручка аптеки");
            Console.WriteLine("0. Вихід");
            Console.Write("Вибір: ");
            switch (Console.ReadLine())
            {
                case "1":
                    Console.Write("Назва ліків: ");
                    string name = Console.ReadLine();
                    Console.Write("Ціна: ");
                    double price = double.Parse(Console.ReadLine());
                    p.Medicines.Add(new Medicine(name, price));
                    break;
                case "2":
                    Console.Write("Ім'я: ");
                    string first = Console.ReadLine();
                    Console.Write("Прізвище: ");
                    string last = Console.ReadLine();
                    p.Customers.Add(new Customer(first, last));
                    break;
                case "3":
                    Console.Write("Прізвище клієнта: ");
                    string surname = Console.ReadLine();
                    Console.Write("Назва ліків: ");
                    string med = Console.ReadLine();
                    p.Buy(surname, med);
                    break;
                case "4":
                    Console.Write("Прізвище: ");
                    Console.WriteLine("Сума: " + p.CustomerTotal(Console.ReadLine()) + " грн");
                    break;
                case "5":
                    Console.WriteLine("Виручка: " + p.Revenue() + " грн");
                    break;
                case "0":
                    p.Save();
                    return;
            }
            p.Save();
        }
    }
}
