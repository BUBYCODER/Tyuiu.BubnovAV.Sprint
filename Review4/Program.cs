using System;
using System.Collections.Generic;
using System.Linq;

IEnterprise enterprise = new Enterprise("Предприятие");
enterprise.AddSupplier(new Supplier("Логистический центр", 100000m, "Логистика"));
enterprise.AddSupplier(new Supplier("Поставщик офисной мебели", 50000m, "Офисное оборудование"));
enterprise.AddEmployee(new Employee("Иван Иванов", "Менеджер", 70000m));
enterprise.AddEmployee(new Employee("Анна Петрова", "Разработчик", 95000m));

Console.WriteLine("Список поставщиков:");
int number = 1;
foreach (ISupplier supplier in enterprise.GetSuppliers())
    Console.WriteLine($"{number++}. {supplier.GetName()} — Стоимость услуг: {supplier.GetCost()}");

Console.WriteLine("\nСписок сотрудников:");
number = 1;
foreach (IEmployee employee in enterprise.GetEmployees())
    Console.WriteLine($"{number++}. {employee.GetFullName()} — Должность: {employee.Position} — Зарплата: {employee.GetSalary()}");

Console.WriteLine($"Общие расходы: {enterprise.CalculateTotalExpenses()}");

public interface IEnterprise
{
    void AddSupplier(ISupplier supplier);
    void AddEmployee(IEmployee employee);
    List<ISupplier> GetSuppliers();
    List<IEmployee> GetEmployees();
    decimal CalculateTotalExpenses();
}

public interface ISupplier
{
    string GetName();
    decimal GetCost();
    string SupplierType { get; }
}

public interface IEmployee
{
    string GetFullName();
    decimal GetSalary();
    string Position { get; }
}

public class Enterprise : IEnterprise
{
    public string Name { get; }
    private readonly List<ISupplier> suppliers = new();
    private readonly List<IEmployee> employees = new();
    public Enterprise(string name) => Name = name;
    public void AddSupplier(ISupplier supplier) => suppliers.Add(supplier);
    public void AddEmployee(IEmployee employee) => employees.Add(employee);
    public List<ISupplier> GetSuppliers() => new List<ISupplier>(suppliers);
    public List<IEmployee> GetEmployees() => new List<IEmployee>(employees);
    public decimal CalculateTotalExpenses() => suppliers.Sum(s => s.GetCost()) + employees.Sum(e => e.GetSalary());
}

public class Supplier : ISupplier
{
    public string Name { get; }
    public decimal Cost { get; }
    public string SupplierType { get; }
    public Supplier(string name, decimal cost, string supplierType)
    {
        Name = name;
        Cost = cost;
        SupplierType = supplierType;
    }
    public string GetName() => Name;
    public decimal GetCost() => Cost;
}

public class Employee : IEmployee
{
    public string FullName { get; }
    public string Position { get; }
    public decimal Salary { get; }
    public Employee(string fullName, string position, decimal salary)
    {
        FullName = fullName;
        Position = position;
        Salary = salary;
    }
    public string GetFullName() => FullName;
    public decimal GetSalary() => Salary;
}
