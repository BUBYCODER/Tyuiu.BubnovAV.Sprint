using System;
using System.Collections.Generic;
using System.Linq;

var company = new Company("Учебная компания");
var employee = new Employee("Иван", "Иванов", "Менеджер");
var customer = new Customer("Анна", "Петрова", "+70000000000");
company.AddEmployee(employee);
company.AddCustomer(customer);
int notifications = 0;
company.OrderStatusChanged += (order, previous) =>
{
    notifications++;
    Console.WriteLine($"Уведомление для {order.AssignedEmployee?.GetFullName() ?? "сотрудника"}: заказ {order.OrderId}, {previous} → {order.Status}");
};
Order order = company.AddOrder(customer, "Поставка оборудования");
Order other = company.AddOrder(customer, "Обслуживание");
company.AssignEmployee(order.OrderId, employee);
company.ChangeOrderStatus(order.OrderId, OrderStatus.ВРаботе);
company.ChangeOrderStatus(order.OrderId, OrderStatus.Завершен);
company.ChangeOrderStatus(order.OrderId, OrderStatus.Завершен);
Console.WriteLine("Завершенные заказы:");
foreach (Order item in company.GetOrdersByStatus(OrderStatus.Завершен)) Console.WriteLine(item.GetInfo());
Console.WriteLine("Заказы заказчика:");
foreach (Order item in company.FindOrdersByCustomer(customer)) Console.WriteLine(item.GetInfo());
company.PrintEmployeeReport();
if (notifications != 2 || order.OrderId == other.OrderId || employee.OrdersProcessed != 1 || company.FindOrdersByCustomer(customer).Count != 2)
    throw new Exception("Ошибка проверки заказов.");

public enum OrderStatus { Создан, ВРаботе, Завершен }
public delegate void OrderStatusChangedHandler(Order order, OrderStatus previous);

public abstract class Person
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    protected Person(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }
    public void Rename(string firstName, string lastName) { FirstName = firstName; LastName = lastName; }
    public string GetFullName() => $"{FirstName} {LastName}";
    public abstract string GetInfo();
}

public class Employee : Person
{
    public string Position { get; private set; }
    public int OrdersProcessed { get; private set; }
    public Employee(string firstName, string lastName, string position) : base(firstName, lastName) => Position = position;
    public void ChangePosition(string position) => Position = position;
    public void CompleteOrder() => OrdersProcessed++;
    public void ReopenOrder() { if (OrdersProcessed > 0) OrdersProcessed--; }
    public override string GetInfo() => $"{GetFullName()}, {Position}, обработано заказов: {OrdersProcessed}";
}

public class Customer : Person
{
    public string PhoneNumber { get; private set; }
    public Customer(string firstName, string lastName, string phoneNumber) : base(firstName, lastName) => PhoneNumber = phoneNumber;
    public void ChangePhoneNumber(string phoneNumber) => PhoneNumber = phoneNumber;
    public bool MatchesName(string name) => GetFullName().Contains(name, StringComparison.OrdinalIgnoreCase);
    public override string GetInfo() => $"{GetFullName()}, телефон: {PhoneNumber}";
}

public class Order
{
    private static int nextId = 1;
    public int OrderId { get; } = nextId++;
    public string Description { get; private set; }
    public Customer Customer { get; }
    public Employee? AssignedEmployee { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Создан;
    public DateTime CreatedAt { get; } = DateTime.Now;
    public event OrderStatusChangedHandler? StatusChanged;

    public Order(Customer customer, string description) { Customer = customer; Description = description; }
    public void ChangeDescription(string description) => Description = description;
    public void AssignEmployee(Employee employee)
    {
        if (ReferenceEquals(AssignedEmployee, employee)) return;
        if (Status == OrderStatus.Завершен)
        {
            AssignedEmployee?.ReopenOrder();
            employee.CompleteOrder();
        }
        AssignedEmployee = employee;
    }
    public void ChangeStatus(OrderStatus status)
    {
        if (Status == status) return;
        OrderStatus previous = Status;
        if (previous == OrderStatus.Завершен) AssignedEmployee?.ReopenOrder();
        if (status == OrderStatus.Завершен) AssignedEmployee?.CompleteOrder();
        Status = status;
        StatusChanged?.Invoke(this, previous);
    }
    public string GetInfo() => $"№{OrderId}, {Description}, {Status}, создан {CreatedAt:g}, заказчик {Customer.GetFullName()}, ответственный {AssignedEmployee?.GetFullName() ?? "не назначен"}";
}

public class Company
{
    public string Name { get; }
    private readonly List<Employee> employees = new();
    private readonly List<Customer> customers = new();
    private readonly List<Order> orders = new();
    public event OrderStatusChangedHandler? OrderStatusChanged;
    public Company(string name) => Name = name;
    public void AddEmployee(Employee employee) { if (!employees.Contains(employee)) employees.Add(employee); }
    public void AddCustomer(Customer customer) { if (!customers.Contains(customer)) customers.Add(customer); }
    public Order AddOrder(Customer customer, string description)
    {
        if (!customers.Contains(customer)) throw new ArgumentException("Заказчик не зарегистрирован.");
        var order = new Order(customer, description);
        order.StatusChanged += (item, previous) => OrderStatusChanged?.Invoke(item, previous);
        orders.Add(order);
        return order;
    }
    public void AssignEmployee(int orderId, Employee employee)
    {
        if (!employees.Contains(employee)) throw new ArgumentException("Сотрудник не зарегистрирован.");
        orders.Single(o => o.OrderId == orderId).AssignEmployee(employee);
    }
    public void ChangeOrderStatus(int orderId, OrderStatus status) => orders.Single(o => o.OrderId == orderId).ChangeStatus(status);
    public List<Order> GetOrdersByStatus(OrderStatus status) => orders.Where(o => o.Status == status).ToList();
    public List<Order> FindOrdersByCustomer(Customer customer) => orders.Where(o => o.Customer == customer).ToList();
    public void PrintEmployeeReport()
    {
        Console.WriteLine($"Отчет компании {Name}:");
        foreach (Employee employee in employees) Console.WriteLine(employee.GetInfo());
    }
}
