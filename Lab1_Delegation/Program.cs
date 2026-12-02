// Лабораторна робота №1. Варіант 1.
// Програма надає персональну інформацію про працівників комп'ютерного відділу
// підприємства та нараховує заробітну плату залежно від посади
// (начальник відділу, головний інженер, інженер-програміст, системний адміністратор).
// Використано шаблон Delegation (Делегування) разом із шаблоном Interface.

using System.Globalization;
using System.Text;

namespace EmployeesInfo;

// ───────────────────────── Персональні дані ─────────────────────────

/// <summary>Персональна інформація працівника.</summary>
public record PersonalInfo(string FullName, DateOnly BirthDate, string Phone, string Email, DateOnly HireDate)
{
    public int AgeOn(DateOnly date) => YearsBetween(BirthDate, date);
    public int ExperienceOn(DateOnly date) => YearsBetween(HireDate, date);

    private static int YearsBetween(DateOnly from, DateOnly to)
    {
        int years = to.Year - from.Year;
        if (to < from.AddYears(years)) years--;
        return Math.Max(years, 0);
    }
}

// ───────────────────────── Інтерфейс посади (шаблон Interface) ─────────────────────────

/// <summary>Посада: знає свою назву та правила нарахування зарплати.</summary>
public interface IPosition
{
    string Title { get; }
    decimal BaseSalary { get; }

    /// <summary>Нараховує зарплату (до утримання податків) з урахуванням стажу.</summary>
    decimal CalculateSalary(int experienceYears);

    /// <summary>Пояснення, з чого складається нарахування.</summary>
    string DescribeSalary(int experienceYears);
}

/// <summary>Спільні правила для всіх посад.</summary>
public static class SalaryRules
{
    public const decimal ExperienceBonusPerYear = 0.03m;  // +3 % окладу за кожен рік стажу
    public const decimal MaxExperienceBonus = 0.30m;      // але не більше 30 %
    public const decimal IncomeTax = 0.18m;               // ПДФО
    public const decimal MilitaryLevy = 0.05m;            // військовий збір

    public static decimal ExperienceBonus(decimal baseSalary, int years) =>
        baseSalary * Math.Min(years * ExperienceBonusPerYear, MaxExperienceBonus);

    public static decimal Net(decimal gross) => gross * (1 - IncomeTax - MilitaryLevy);

    public static string Money(decimal value) =>
        value.ToString("N2", CultureInfo.GetCultureInfo("uk-UA")) + " грн";
}

// ───────────────────────── Делегати: конкретні посади ─────────────────────────

/// <summary>Начальник відділу: оклад + стаж + 20 % за керівництво відділом.</summary>
public class HeadOfDepartment : IPosition
{
    private const decimal ManagementAllowance = 0.20m;

    public string Title => "Начальник відділу";
    public decimal BaseSalary => 60_000m;

    public decimal CalculateSalary(int years) =>
        BaseSalary + SalaryRules.ExperienceBonus(BaseSalary, years) + BaseSalary * ManagementAllowance;

    public string DescribeSalary(int years) =>
        $"оклад {SalaryRules.Money(BaseSalary)} + стаж {SalaryRules.Money(SalaryRules.ExperienceBonus(BaseSalary, years))}" +
        $" + за керівництво {SalaryRules.Money(BaseSalary * ManagementAllowance)}";
}

/// <summary>Головний інженер: оклад + стаж + 15 % за технічне керівництво.</summary>
public class ChiefEngineer : IPosition
{
    private const decimal TechLeadAllowance = 0.15m;

    public string Title => "Головний інженер";
    public decimal BaseSalary => 50_000m;

    public decimal CalculateSalary(int years) =>
        BaseSalary + SalaryRules.ExperienceBonus(BaseSalary, years) + BaseSalary * TechLeadAllowance;

    public string DescribeSalary(int years) =>
        $"оклад {SalaryRules.Money(BaseSalary)} + стаж {SalaryRules.Money(SalaryRules.ExperienceBonus(BaseSalary, years))}" +
        $" + за техн. керівництво {SalaryRules.Money(BaseSalary * TechLeadAllowance)}";
}

/// <summary>Інженер-програміст: оклад + стаж + премія за кожен завершений проєкт.</summary>
public class SoftwareEngineer : IPosition
{
    private const decimal ProjectBonus = 2_500m;

    public string Title => "Інженер-програміст";
    public decimal BaseSalary => 42_000m;
    public int CompletedProjects { get; }

    public SoftwareEngineer(int completedProjects = 0) => CompletedProjects = completedProjects;

    public decimal CalculateSalary(int years) =>
        BaseSalary + SalaryRules.ExperienceBonus(BaseSalary, years) + CompletedProjects * ProjectBonus;

    public string DescribeSalary(int years) =>
        $"оклад {SalaryRules.Money(BaseSalary)} + стаж {SalaryRules.Money(SalaryRules.ExperienceBonus(BaseSalary, years))}" +
        $" + проєкти ({CompletedProjects}) {SalaryRules.Money(CompletedProjects * ProjectBonus)}";
}

/// <summary>Системний адміністратор: оклад + стаж + оплата нічних чергувань.</summary>
public class SystemAdministrator : IPosition
{
    private const decimal DutyShiftPay = 1_200m;

    public string Title => "Системний адміністратор";
    public decimal BaseSalary => 32_000m;
    public int DutyShifts { get; }

    public SystemAdministrator(int dutyShifts = 0) => DutyShifts = dutyShifts;

    public decimal CalculateSalary(int years) =>
        BaseSalary + SalaryRules.ExperienceBonus(BaseSalary, years) + DutyShifts * DutyShiftPay;

    public string DescribeSalary(int years) =>
        $"оклад {SalaryRules.Money(BaseSalary)} + стаж {SalaryRules.Money(SalaryRules.ExperienceBonus(BaseSalary, years))}" +
        $" + чергування ({DutyShifts}) {SalaryRules.Money(DutyShifts * DutyShiftPay)}";
}

// ───────────────────────── Делегатор ─────────────────────────

/// <summary>
/// Працівник — клас-делегатор. Він НЕ є підкласом посади (не існує класів
/// «ПрацівникПрограміст», «ПрацівникАдмін»), а зберігає посилання на об'єкт IPosition
/// і делегує йому нарахування зарплати. Тому посаду можна змінити під час роботи
/// програми (підвищення), не створюючи новий об'єкт працівника.
/// </summary>
public class Employee
{
    private IPosition _position;   // делегат
    private readonly List<(DateOnly Date, string Title)> _career = new();

    public int Id { get; }
    public PersonalInfo Info { get; }

    public Employee(int id, PersonalInfo info, IPosition position)
    {
        Id = id;
        Info = info ?? throw new ArgumentNullException(nameof(info));
        _position = position ?? throw new ArgumentNullException(nameof(position));
        _career.Add((info.HireDate, position.Title));
    }

    // --- Делеговані операції ---
    public string Position => _position.Title;
    public decimal CalculateSalary(DateOnly date) => _position.CalculateSalary(Info.ExperienceOn(date));
    public string DescribeSalary(DateOnly date) => _position.DescribeSalary(Info.ExperienceOn(date));

    public decimal CalculateNetSalary(DateOnly date) => SalaryRules.Net(CalculateSalary(date));

    /// <summary>Заміна делегата під час виконання (переведення на іншу посаду).</summary>
    public void ChangePosition(IPosition newPosition, DateOnly date)
    {
        _position = newPosition ?? throw new ArgumentNullException(nameof(newPosition));
        _career.Add((date, newPosition.Title));
    }

    public IReadOnlyList<(DateOnly Date, string Title)> Career => _career;

    public string GetPersonalInfo(DateOnly date)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"[{Id}] {Info.FullName}");
        sb.AppendLine($"    Посада:        {Position}");
        sb.AppendLine($"    Дата нар.:     {Info.BirthDate:dd.MM.yyyy} (вік {Info.AgeOn(date)})");
        sb.AppendLine($"    Телефон:       {Info.Phone}");
        sb.AppendLine($"    E-mail:        {Info.Email}");
        sb.AppendLine($"    Прийнятий:     {Info.HireDate:dd.MM.yyyy} (стаж {Info.ExperienceOn(date)} р.)");
        sb.AppendLine($"    Нараховано:    {SalaryRules.Money(CalculateSalary(date))}");
        sb.AppendLine($"      ({DescribeSalary(date)})");
        sb.Append($"    До виплати:    {SalaryRules.Money(CalculateNetSalary(date))} (після ПДФО 18 % і ВЗ 5 %)");
        return sb.ToString();
    }
}

// ───────────────────────── Відділ ─────────────────────────

/// <summary>Комп'ютерний відділ — колекція працівників.</summary>
public class ComputerDepartment
{
    private readonly List<Employee> _employees = new();

    public string Name { get; }
    public ComputerDepartment(string name) => Name = name;

    public void Hire(Employee employee) => _employees.Add(employee);
    public Employee? Find(int id) => _employees.FirstOrDefault(e => e.Id == id);
    public IReadOnlyList<Employee> Employees => _employees;

    public decimal TotalPayroll(DateOnly date) => _employees.Sum(e => e.CalculateSalary(date));
}

// ───────────────────────── Клієнт ─────────────────────────

public static class Program
{
    private static void Line() => Console.WriteLine(new string('─', 72));

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var today = DateOnly.FromDateTime(DateTime.Today);

        var dept = new ComputerDepartment("Комп'ютерний відділ ПрАТ «Карпати-Агро»");

        dept.Hire(new Employee(1,
            new PersonalInfo("Коваленко Олег Петрович", new DateOnly(1979, 3, 14), "+380 67 123 45 67",
                             "o.kovalenko@karpaty.ua", new DateOnly(2012, 9, 1)),
            new HeadOfDepartment()));

        dept.Hire(new Employee(2,
            new PersonalInfo("Мельник Ірина Василівна", new DateOnly(1986, 7, 2), "+380 50 765 43 21",
                             "i.melnyk@karpaty.ua", new DateOnly(2016, 2, 15)),
            new ChiefEngineer()));

        dept.Hire(new Employee(3,
            new PersonalInfo("Шевчук Андрій Олегович", new DateOnly(1995, 11, 23), "+380 93 111 22 33",
                             "a.shevchuk@karpaty.ua", new DateOnly(2020, 5, 4)),
            new SoftwareEngineer(completedProjects: 3)));

        dept.Hire(new Employee(4,
            new PersonalInfo("Бондар Марія Іванівна", new DateOnly(1999, 4, 9), "+380 66 444 55 66",
                             "m.bondar@karpaty.ua", new DateOnly(2023, 10, 10)),
            new SoftwareEngineer(completedProjects: 1)));

        dept.Hire(new Employee(5,
            new PersonalInfo("Ткаченко Дмитро Сергійович", new DateOnly(1991, 1, 30), "+380 97 987 65 43",
                             "d.tkachenko@karpaty.ua", new DateOnly(2018, 6, 18)),
            new SystemAdministrator(dutyShifts: 4)));

        Console.WriteLine($"{dept.Name} — станом на {today:dd.MM.yyyy}");
        Line();
        foreach (var e in dept.Employees)
        {
            Console.WriteLine(e.GetPersonalInfo(today));
            Line();
        }

        Console.WriteLine("Відомість нарахування зарплати:");
        foreach (var e in dept.Employees)
            Console.WriteLine($"  {e.Info.FullName,-30} {e.Position,-25} {SalaryRules.Money(e.CalculateSalary(today)),18}");
        Console.WriteLine($"  {"РАЗОМ по відділу:",-56} {SalaryRules.Money(dept.TotalPayroll(today)),18}");
        Line();

        // Динамічна заміна делегата: програміста підвищено до головного інженера.
        var promoted = dept.Find(3)!;
        decimal before = promoted.CalculateSalary(today);
        Console.WriteLine($"Підвищення: {promoted.Info.FullName} — «{promoted.Position}» → «Головний інженер»");
        promoted.ChangePosition(new ChiefEngineer(), today);
        Console.WriteLine($"  Зарплата: {SalaryRules.Money(before)} → {SalaryRules.Money(promoted.CalculateSalary(today))}");
        Console.WriteLine("  Кар'єра:");
        foreach (var (date, title) in promoted.Career)
            Console.WriteLine($"    {date:dd.MM.yyyy} — {title}");
        Line();

        // Щоб вікно консолі не закривалося одразу після запуску з Visual Studio.
        if (!Console.IsInputRedirected)
        {
            Console.WriteLine("Натисніть будь-яку клавішу для завершення...");
            Console.ReadKey(true);
        }
    }
}
