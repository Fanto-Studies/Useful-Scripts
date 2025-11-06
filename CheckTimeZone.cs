/*
 * Check TimeZone between different countries
 */

using System;
using System.Collections.Generic;

Console.WriteLine("\nChecking the Timezones from different countries: \n");

var saoPauloBrazil = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");
var austinTexas = TimeZoneInfo.FindSystemTimeZoneById("Central Standard Time");
var india = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
var romenia = TimeZoneInfo.FindSystemTimeZoneById("GTB Standard Time");

DateTime saoPauloTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, saoPauloBrazil);
DateTime austinTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, austinTexas);
DateTime indiaTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, india);
DateTime romeniaTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, romenia);

// Dictionary with the values
Dictionary<string, string> allTimes = new Dictionary<string, string>();
allTimes.Add("UTC", DateTime.UtcNow.ToString("G"));
allTimes.Add("BRAZIL", saoPauloTime.ToString("G"));
allTimes.Add("TEXAS", austinTime.ToString("G"));
allTimes.Add("INDIA", indiaTime.ToString("G"));
allTimes.Add("ROMENIA", romeniaTime.ToString("G"));

foreach (KeyValuePair<string, string> time in allTimes)
{
    // The Box with the values
    int padding = 2;
    string content = $"│ -> {time.Key} {time.Value}";
    int width = content.Length + padding;
    string top = "╭" + new string('─', width - 2) + "╮";
    string middle = content + new string(' ', width - content.Length - 1) + "│";
    string bottom = "╰" + new string('─', width - 2) + "╯";

    Console.WriteLine(top);
    Console.WriteLine(middle);
    Console.WriteLine(bottom);
}

Console.WriteLine("\n");
