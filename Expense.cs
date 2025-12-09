using System.Dynamic;

public class Expense {
    public int Id { get; set; }              // Simple incremental Id
    public DateTime Date { get; set; }
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Amount { get; set; }
}