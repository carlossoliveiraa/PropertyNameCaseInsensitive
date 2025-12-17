using System;
using System.Text.Json;

internal class Program
{
    private static void Main()
    {
        // JSON com camelCase
        string json = """
        {
            "name": "Carlos",
            "age": 38
        }
        """;

        Console.WriteLine("JSON recebido:");
        Console.WriteLine(json);
        Console.WriteLine();

        // =========================================
        // 1) SEM PropertyNameCaseInsensitive (default)
        // =========================================
        var optionsSensitive = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = false // default
        };

        var personSensitive =
            JsonSerializer.Deserialize<Person>(json, optionsSensitive);

        Console.WriteLine("Sem PropertyNameCaseInsensitive:");
        Console.WriteLine($"Name: {personSensitive?.Name}");
        Console.WriteLine($"Age : {personSensitive?.Age}");
        Console.WriteLine();

        // =========================================
        // 2) COM PropertyNameCaseInsensitive
        // =========================================
        var optionsInsensitive = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var personInsensitive =
            JsonSerializer.Deserialize<Person>(json, optionsInsensitive);

        Console.WriteLine("Com PropertyNameCaseInsensitive:");
        Console.WriteLine($"Name: {personInsensitive?.Name}");
        Console.WriteLine($"Age : {personInsensitive?.Age}");
    }

    private sealed class Person
    {
        public string? Name { get; set; }
        public int Age { get; set; }
    }
}
