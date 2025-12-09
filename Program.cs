using System.Globalization;
using System.Text.Json;

class Program
{
    static List<Expense> expenses = new List<Expense>();
    static int nextId = 1;
    const string DataFileName = "expenses.json";
    static void Main()
    {
        LoadData();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Expense Tracker");
            Console.WriteLine("1. Add Expense");
            Console.WriteLine("2. View All Expenses");
            Console.WriteLine("3. View Expenses by Month");
            Console.WriteLine("4. View Summary");
            Console.WriteLine("5. Save & Exit");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddExpense();
                    break;
                case "2":
                    ViewAllExpenses();
                    break;
                case "3":
                    ViewByMonth();
                    break;
                case "4":
                    ViewSummary();
                    break;
                case "5":
                    SaveData();
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void AddExpense()
    {
        Console.Clear();
        Console.WriteLine("Add New Expense");

        DateTime date;
        while (true)
        {
            Console.Write("Enter date (yyyy-MM-dd): ");
            var dateInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(dateInput))
            {
                date = DateTime.Now;
                break;
            }
            if (DateTime.TryParseExact(dateInput, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                break;
            }
            Console.WriteLine("Invalid date format. Please try again.");
        }

        Console.Write("Enter category: ");
        string category = Console.ReadLine() ?? "";

        Console.Write("Enter description: ");
        string description = Console.ReadLine() ?? "";

        decimal amount;
        while (true)
        {
            Console.Write("Enter amount: ");
            var amountInput = Console.ReadLine();
            if (decimal.TryParse(amountInput, out amount) && amount >= 0)
            {
                break;
            }
            Console.WriteLine("Invalid amount. Please enter a positive number.");
        }

        var expense = new Expense
        {
            Id = nextId++,
            Date = date,
            Category = category,
            Description = description,
            Amount = amount
        };

        expenses.Add(expense);
        Console.WriteLine("Expense added successfully!");
        Console.ReadKey();
    }

    static void ViewAllExpenses()
    {
        Console.Clear();
        Console.WriteLine("All Expenses");

        if (expenses.Count == 0)
        {
            Console.WriteLine("No expenses recorded.");
        }
        else
        {
            Console.WriteLine("ID\tDate\t\tCategory\tDescription\tAmount");
            Console.WriteLine("--------------------------------------------------------------");
            foreach (var exp in expenses)
            {
                Console.WriteLine($"{exp.Id}\t{exp.Date:yyyy-MM-dd}\t{exp.Category}\t{exp.Description}\t{exp.Amount:C}");
            }
        }
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the main menu.");
        Console.ReadKey();
    }

    static void ViewByMonth()
    {
        Console.Clear();
        Console.WriteLine("View Expenses by Month");

        int year, month;
        while (true)
        {
            Console.Write("Enter year (yyyy): ");
            if (int.TryParse(Console.ReadLine(), out year) && year > 1900 && year < 3000)
                break;
            Console.WriteLine("Invalid year. Try again.");
        }

        while (true)
        {
            Console.Write("Enter month (1-12): ");
            if (int.TryParse(Console.ReadLine(), out month) && month >= 1 && month <= 12)
                break;
            Console.WriteLine("Invalid month. Try again.");
        }

        var filtered = expenses
            .Where(e => e.Date.Year == year && e.Date.Month == month)
            .ToList();

        Console.WriteLine();
        Console.WriteLine($"Expenses for {year}-{month:00}:");

        if (filtered.Count == 0)
        {
            Console.WriteLine("No expenses recorded for this month.");
        }
        else
        {
            decimal total = 0;
            Console.WriteLine("ID\tDate\t\tCategory\tDescription\tAmount");
            Console.WriteLine("--------------------------------------------------------------");
            foreach (var exp in filtered)
            {
                Console.WriteLine($"{exp.Id}\t{exp.Date:yyyy-MM-dd}\t{exp.Category}\t{exp.Description}\t{exp.Amount:C}");
                total += exp.Amount;
            }
            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine($"Total: {total:C}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return to the main menu.");
        Console.ReadKey();
    }

    static void ViewSummary()
    {
        Console.Clear();
        Console.WriteLine("Expense Summary");

        if (expenses.Count == 0)
        {
            Console.WriteLine("No expenses recorded.");
        }

        decimal grandTotal = expenses.Sum(e => e.Amount);
        Console.WriteLine($"Total Expenses: {grandTotal:C}");
        Console.WriteLine();

        Console.WriteLine("By category:");
        var byCategory = expenses
            .GroupBy(e => e.Category)
            .Select(g => new { Category = g.Key, Total = g.Sum(e => e.Amount) });

        foreach (var item in byCategory)
        {
            Console.WriteLine($"{item.Category}: {item.Total:C}");
        }
        Console.WriteLine();
        Console.WriteLine("Press any key to return to the main menu.");
        Console.ReadKey();
    }

    static void SaveData()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };

        var data = new
        {
            NextId = nextId,
            Expenses = expenses
        };

        var json = JsonSerializer.Serialize(data, options);
        File.WriteAllText(DataFileName, json);

        Console.WriteLine("Data saved successfully!");
    }

    static void LoadData()
    {
        if (!File.Exists(DataFileName))
            return;

        try
        {
            var json = File.ReadAllText(DataFileName);
            var wrapper = JsonSerializer.Deserialize<ExpenseDataWrapper>(json);
            if (wrapper != null)
            {
                expenses = wrapper.Expenses ?? new List<Expense>();
                nextId = wrapper.NextId;
            }
        }
        catch
        {
            Console.WriteLine("Failed to load data. Starting with empty dataset.");
            expenses = new List<Expense>();
            nextId = 1;
        }
    }
}
class ExpenseDataWrapper
{
    public int NextId { get; set; }
    public List<Expense>? Expenses { get; set; }
}
