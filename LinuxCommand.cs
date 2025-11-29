public class LinuxCommand
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string Category { get; set; }
    public string Example { get; set; }

    public void PrintInfo()
    {
        Console.WriteLine($"Command: {Name}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Category: {Category}");
        Console.WriteLine($"Example: {Example}");
        Console.WriteLine(new string('-', 40));
    }
}
