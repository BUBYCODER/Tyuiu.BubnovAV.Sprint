using System;
using System.Collections.Generic;
using System.Linq;

Computer office = ComputerFactory.CreateOfficeComputer();
Computer gaming = ComputerFactory.CreateGamingComputer();
Console.WriteLine("Офисный компьютер:");
office.PrintInfo();
Console.WriteLine("Игровой компьютер:");
gaming.PrintInfo();

RAM extra = new RAM("DDR4", 4000, 16);
office.AddComponent(extra);
Console.WriteLine($"После добавления RAM: {office.GetTotalPrice()} руб.");
office.RemoveComponent(extra);
Console.WriteLine($"После удаления RAM: {office.GetTotalPrice()} руб.");
CPU cpu1 = new CPU("CPU A", 15000, 6);
CPU cpu2 = new CPU("CPU A", 15000, 6);
Console.WriteLine($"Одинаковые процессоры: {cpu1 == cpu2}");
Console.WriteLine($"Разные процессоры: {cpu1 != new CPU("CPU B", 15000, 8)}");
if (office.GetTotalPrice() != 51000m || extra.IsInstalled || cpu1 != cpu2 || cpu1.Equals(null))
    throw new Exception("Ошибка проверки компонентов.");

public interface IInstallable
{
    void Install();
}

public abstract class Component
{
    public string Name { get; }
    public decimal Price { get; }
    public bool IsInstalled { get; protected set; }
    protected abstract int Specification { get; }

    protected Component(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public virtual string GetInfo() => $"{Name}, {Price} руб.";
    public override string ToString() => GetInfo();
    public void Uninstall() => IsInstalled = false;

    public override bool Equals(object? obj)
    {
        return obj is Component other && GetType() == other.GetType()
            && Name == other.Name && Price == other.Price && Specification == other.Specification;
    }
    public override int GetHashCode() => HashCode.Combine(GetType(), Name, Price, Specification);
    protected static bool Same(Component? a, Component? b) => ReferenceEquals(a, b) || (a is not null && a.Equals(b));
}

public class CPU : Component, IInstallable
{
    public int Cores { get; }
    public CPU(string name, decimal price, int cores) : base(name, price) => Cores = cores;
    protected override int Specification => Cores;
    public override string GetInfo() => base.GetInfo() + $", {Cores} ядер";
    public void Install() => IsInstalled = true;
    public static bool operator ==(CPU? a, CPU? b) => Same(a, b);
    public static bool operator !=(CPU? a, CPU? b) => !Same(a, b);
    public override bool Equals(object? obj) => base.Equals(obj);
    public override int GetHashCode() => base.GetHashCode();
}

public class RAM : Component, IInstallable
{
    public int SizeGb { get; }
    public RAM(string name, decimal price, int size) : base(name, price) => SizeGb = size;
    protected override int Specification => SizeGb;
    public override string GetInfo() => base.GetInfo() + $", {SizeGb} ГБ";
    public void Install() => IsInstalled = true;
    public static bool operator ==(RAM? a, RAM? b) => Same(a, b);
    public static bool operator !=(RAM? a, RAM? b) => !Same(a, b);
    public override bool Equals(object? obj) => base.Equals(obj);
    public override int GetHashCode() => base.GetHashCode();
}

public class GPU : Component, IInstallable
{
    public int VramGb { get; }
    public GPU(string name, decimal price, int memory) : base(name, price) => VramGb = memory;
    protected override int Specification => VramGb;
    public override string GetInfo() => base.GetInfo() + $", {VramGb} ГБ видеопамяти";
    public void Install() => IsInstalled = true;
    public static bool operator ==(GPU? a, GPU? b) => Same(a, b);
    public static bool operator !=(GPU? a, GPU? b) => !Same(a, b);
    public override bool Equals(object? obj) => base.Equals(obj);
    public override int GetHashCode() => base.GetHashCode();
}

public class HDD : Component, IInstallable
{
    public int CapacityGb { get; }
    public HDD(string name, decimal price, int capacity) : base(name, price) => CapacityGb = capacity;
    protected override int Specification => CapacityGb;
    public override string GetInfo() => base.GetInfo() + $", {CapacityGb} ГБ";
    public void Install() => IsInstalled = true;
    public static bool operator ==(HDD? a, HDD? b) => Same(a, b);
    public static bool operator !=(HDD? a, HDD? b) => !Same(a, b);
    public override bool Equals(object? obj) => base.Equals(obj);
    public override int GetHashCode() => base.GetHashCode();
}

public class Computer
{
    private readonly List<Component> components = new();

    public void AddComponent<T>(T component) where T : Component, IInstallable
    {
        if (component.IsInstalled) throw new InvalidOperationException("Компонент уже установлен.");
        component.Install();
        components.Add(component);
    }

    public bool RemoveComponent<T>(T component) where T : Component
    {
        int index = components.FindIndex(c => ReferenceEquals(c, component));
        if (index < 0) return false;
        components[index].Uninstall();
        components.RemoveAt(index);
        return true;
    }

    public decimal GetTotalPrice() => components.Sum(c => c.Price);
    public void PrintInfo()
    {
        foreach (Component component in components) Console.WriteLine(component);
        Console.WriteLine($"Итого: {GetTotalPrice()} руб.");
    }
}

public static class ComputerFactory
{
    public static Computer CreateConfiguration<TCpu, TRam, TGpu, THdd>(TCpu cpu, TRam ram, TGpu gpu, THdd hdd)
        where TCpu : CPU where TRam : RAM where TGpu : GPU where THdd : HDD
    {
        var computer = new Computer();
        computer.AddComponent(cpu);
        computer.AddComponent(ram);
        computer.AddComponent(gpu);
        computer.AddComponent(hdd);
        return computer;
    }

    public static Computer CreateOfficeComputer() => CreateConfiguration(
        new CPU("CPU A", 15000, 6), new RAM("DDR4", 4000, 16),
        new GPU("GPU A", 29000, 8), new HDD("HDD A", 3000, 1000));

    public static Computer CreateGamingComputer() => CreateConfiguration(
        new CPU("CPU B", 22000, 8), new RAM("DDR5", 8000, 32),
        new GPU("GPU B", 45000, 12), new HDD("HDD B", 5000, 2000));
}
