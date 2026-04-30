using System.Globalization;
using System.Text;

namespace collector_app.Models;

public static class TextDataStore
{
    public static string DataFilePath => Path.Combine(FileSystem.Current.AppDataDirectory, "collections.txt");

    public static Collections Load()
    {
        var result = new Collections();
        if (!File.Exists(DataFilePath))
        {
            return result;
        }

        foreach (var line in File.ReadAllLines(DataFilePath, Encoding.UTF8))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var itemChunks = line.Split('\t', StringSplitOptions.RemoveEmptyEntries);
            if (itemChunks.Length == 0)
            {
                continue;
            }

            var header = SplitValues(itemChunks[0]);
            if (header.Length == 0)
            {
                continue;
            }

            var typeCandidate = header.Length > 2 ? header[2] : "Tekst";
            var customType = typeCandidate == "Liczba" ? "Liczba" : "Tekst";

            var collection = new Collection
            {
                Name = header[0],
                CustomColumnName = header.Length > 1 ? header[1] : "Wlasna kolumna",
                CustomColumnType = customType
            };

            for (var i = 1; i < itemChunks.Length; i++)
            {
                var values = SplitValues(itemChunks[i]);
                if (values.Length < 6)
                {
                    continue;
                }

                _ = decimal.TryParse(values[2], NumberStyles.Number, CultureInfo.InvariantCulture, out var price);
                _ = int.TryParse(values[3], out var rating);

                var customValue = values.Length > 5 ? values[5] : string.Empty;
                var imagePath = values.Length > 6 ? values[6] : (values.Length > 8 ? values[8] : string.Empty);

                collection.Items.Add(new Item
                {
                    Name = values[0],
                    Status = values[1],
                    Price = price,
                    Rating = rating,
                    Comment = values[4],
                    CustomValue = customValue,
                    ImagePath = imagePath
                });
            }

            result.Items.Add(collection);
        }

        return result;
    }

    public static void Save(Collections collections)
    {
        var lines = new List<string>();
        foreach (var collection in collections.Items)
        {
            var chunks = new List<string>
            {
                $"{Escape(collection.Name)};{Escape(collection.CustomColumnName)};{Escape(collection.CustomColumnType)}"
            };

            foreach (var item in collection.Items)
            {
                chunks.Add(
                    $"{Escape(item.Name)};{Escape(item.Status)};{Escape(item.Price.ToString(CultureInfo.InvariantCulture))};{Escape(item.Rating.ToString())};{Escape(item.Comment)};{Escape(item.CustomValue)};{Escape(item.ImagePath)}");
            }

            lines.Add(string.Join('\t', chunks));
        }

        File.WriteAllLines(DataFilePath, lines, Encoding.UTF8);
    }

    private static string[] SplitValues(string input)
    {
        var values = new List<string>();
        var current = new StringBuilder();
        var escaped = false;

        foreach (var ch in input)
        {
            if (escaped)
            {
                current.Append(ch switch
                {
                    'n' => '\n',
                    't' => '\t',
                    ';' => ';',
                    '\\' => '\\',
                    _ => ch
                });
                escaped = false;
                continue;
            }

            if (ch == '\\')
            {
                escaped = true;
                continue;
            }

            if (ch == ';')
            {
                values.Add(current.ToString());
                current.Clear();
                continue;
            }

            current.Append(ch);
        }

        if (escaped)
        {
            current.Append('\\');
        }

        values.Add(current.ToString());
        return values.ToArray();
    }

    private static string Escape(string input)
    {
        return (input ?? string.Empty)
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace(";", "\\;", StringComparison.Ordinal)
            .Replace("\t", "\\t", StringComparison.Ordinal)
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal);
    }
}