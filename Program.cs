using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

Console.WriteLine("=== Linux Commands Viewer ===");
Console.WriteLine();

// 1. Path to the JSON file
string jsonPath = "commands.json";

if (!File.Exists(jsonPath))
{
    Console.WriteLine("Error: commands.json file not found!");
    return;
}

// 2. Read the JSON file as text
string jsonContent = File.ReadAllText(jsonPath);

// 3. Convert JSON text into List<LinuxCommand>
var options = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true
};

List<LinuxCommand>? commands = JsonSerializer.Deserialize<List<LinuxCommand>>(jsonContent, options);

if (commands == null || commands.Count == 0)
{
    Console.WriteLine("No commands found in JSON file.");
    return;
}

// 4. Use the Blueprint class to print each command
foreach (var cmd in commands)
{
    cmd.PrintInfo();
}

Console.WriteLine("Press any key to exit...");
Console.ReadKey();
 