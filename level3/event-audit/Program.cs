
using System.Globalization;
using Humanizer;

const int N = 8;
CultureInfo.CurrentCulture = new CultureInfo("uk-UA");

int limit = 60 + N * 5;
int start = 0;

if (args.Length == 0)
{
    Console.WriteLine("Немає записів!");
    return 2;
}

if (args[0].StartsWith("--limit="))
{
    try
    {
        limit = int.Parse(args[0][8..]);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
        start = 1;
    }
    catch (Exception ex) when (ex is FormatException or ArgumentOutOfRangeException)
    {
        Console.WriteLine($"Некоректний ліміт: {args[0]}");
        return 2;
    }
}

var totals = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
var tags = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
var users = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

int accepted = 0, errors = 0, processed = 0;

for (int i = start; i < args.Length; i++)
{
    try
    {
        var record = LoadRecord(args[i]);

        if (!totals.ContainsKey(record.User))
        {
            totals[record.User] = 0;
            tags[record.User] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        totals[record.User] += record.Minutes;
        tags[record.User].Add(record.Tag);
        users.Add(record.User);
        accepted++;
    }
    catch (ArgumentOutOfRangeException ex)
    {
        errors++;
        Console.WriteLine($"{ex.GetType().Name}: {ex.ActualValue}, {ex.ParamName}");
        Console.WriteLine(ex.StackTrace);
    }
    catch (InvalidOperationException ex)
    {
        errors++;
        Console.WriteLine($"{ex.GetType().Name}: {ex.Message}");
        Console.WriteLine($"Внутрішній виняток: {ex.InnerException?.GetType().Name}");
    }
    finally
    {
        processed++;
    }
}

Console.WriteLine($"Аудит подій (ліміт: {TimeSpan.FromMinutes(limit).Humanize(2)})");

foreach (var user in totals.Keys.OrderBy(x => x))
{
    string duration = TimeSpan.FromMinutes(totals[user]).Humanize(2);
    string userTags = string.Join(", ", tags[user].OrderBy(x => x));
    Console.WriteLine($"{user,-10} {totals[user],4} {duration,-20} [{userTags}]");
}

var overLimit = totals.Where(x => x.Value >= limit)
    .Select(x => x.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);

var withinLimit = new HashSet<string>(users);
withinLimit.ExceptWith(overLimit);

Console.WriteLine($"У межах ліміту: {string.Join(", ", withinLimit)}");
Console.WriteLine($"Перевищили ліміт: {string.Join(", ", overLimit)}");
Console.WriteLine($"Усього: {processed}, прийнято: {accepted}, помилок: {errors}");

return errors > 0 ? 1 : 0;

static (string User, string Tag, int Minutes) ParseRecord(string raw)
{
    var p = raw.Split(':');

    if (p.Length != 3 || string.IsNullOrWhiteSpace(p[0]) || string.IsNullOrWhiteSpace(p[1]))
        throw new FormatException();

    int minutes = int.Parse(p[2]);
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minutes);
    ArgumentOutOfRangeException.ThrowIfGreaterThan(minutes, 1440);

    return (p[0].Trim(), p[1].Trim(), minutes);
}

static (string User, string Tag, int Minutes) LoadRecord(string raw)
{
    try { return ParseRecord(raw); }
    catch (FormatException ex)
    {
        throw new InvalidOperationException($"Некоректний запис: {raw}", ex);
    }
    catch (ArgumentOutOfRangeException) { throw; }
}
