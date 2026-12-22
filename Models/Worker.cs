namespace WorkersApp.Models;

public class Worker
{
    public int Id { get; set; }

    public string FullName { get; set; } = "";

    public string Role { get; set; } = "";

    public decimal Wage { get; set; }
}