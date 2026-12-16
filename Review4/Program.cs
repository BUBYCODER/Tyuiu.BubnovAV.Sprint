using System;
using System.Collections.Generic;
using System.Linq;

IEnterprise enterprise = new Enterprise("Предприятие");
enterprise.AddEmployee(new Employee("Иван Иванов", "Менеджер", 45000m));
enterprise.AddEmployee(new Employee("Анна Петрова", "Разработчик", 55000m));
enterprise.AddSupplier(new Supplier("Транспорт", 25000m, "Логистика"));
enterprise.AddSupplier(new Supplier("Канцтовары", 5000m, "Офисное оборудование"));
foreach (ISupplier supplier in enterprise.GetSuppliers())
    Console.WriteLine($"{supplier.GetName()}: {supplier.SupplierType}, {supplier.GetCost()} руб.");
Console.WriteLine($"Всего расходов: {enterprise.CalculateTotalExpenses()} руб.");
if (enterprise.CalculateTotalExpenses() != 130000m) throw new Exception("Ошибка расчета расходов.");

public interface IEnterprise
{
    void AddSupplier(ISupplier supplier);
    void AddEmployee(IEmployee employee);
    List<ISupplier> GetSuppliers();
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
