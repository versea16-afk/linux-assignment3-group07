# Linux Assignment #3 – Group 07

## Course
COMP2018 – Linux System Administration

## Group Members
- Jas (Jaskaran Singh)
- Ajmal

## Description
This repository contains a .NET Console Application written in C# that reads a JSON file (`commands.json`) containing Linux commands and displays them using a blueprint class called `LinuxCommand`.

Each command includes:
- Name
- Description
- Category
- Example

The program:
1. Reads the `commands.json` file.
2. Deserializes it into a list of `LinuxCommand` objects.
3. Uses the `PrintInfo()` method of the `LinuxCommand` class to display each command in a formatted way.

