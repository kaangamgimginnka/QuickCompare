// See https://aka.ms/new-console-template for more information
Console.WriteLine("Compare original:");
string? orig = Console.ReadLine();
Console.WriteLine("To which:");
string? target = Console.ReadLine();
if (orig == null || target == null)
    return;

string[] getkeys(string filepath)
{
    string[] data = File.ReadAllLines(filepath);
    List<string> keys = new List<string>();
    foreach (string s in data)
    {
        if (s.Count(x => x == '"') < 2)
            continue;
        string[] split = s.Split('"');
        keys.Add(split[1]);
    }
    return keys.ToArray();
}

string[] origkeys = getkeys(orig);
string[] targetkeys = getkeys(target);

List<string> tracked = new List<string>();
foreach (string key in origkeys)
{
    if (tracked.Contains(key))
    {
        Console.WriteLine($"DUPLICATE FOUND IN ORIGINAL: {key}");
    }
    tracked.Add(key);
}

tracked.Clear();
foreach (string key in targetkeys)
{
    if (tracked.Contains(key))
    {
        Console.WriteLine($"DUPLICATE FOUND IN TARGET: {key}");
    }
    tracked.Add(key);
}

foreach (string key in targetkeys)
{
    if (!origkeys.Contains(key))
    {
        Console.WriteLine($"FOUND KEY THAT SHOULD BE REMOVED IN TARGET: {key}");
    }
}

foreach (string key in origkeys)
{
    if (!targetkeys.Contains(key))
    {
        Console.WriteLine($"FOUND KEY THAT SHOULD BE ADDED TO TARGET: {key}");
    }
}

Console.WriteLine();
Console.WriteLine("You may press ENTER to quit this application.");
Console.ReadLine();