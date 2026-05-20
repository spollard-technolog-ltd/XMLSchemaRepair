using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;

public class Program
{
    public static void Main(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        string? folder = config["XmlFolder"];

        if (string.IsNullOrWhiteSpace(folder))
        {
            Console.WriteLine("ERROR: 'XmlFolder' is not set in appsettings.json.");
            return;
        }

        if (!Directory.Exists(folder))
        {
            Console.WriteLine($"ERROR: Folder not found: {folder}");
            return;
        }

        var files = Directory.GetFiles(folder, "*.xml", SearchOption.AllDirectories);

        if (files.Length == 0)
        {
            Console.WriteLine("No XML files found.");
            return;
        }

        Console.WriteLine($"Found {files.Length} XML file(s) in: {folder}");
        Console.WriteLine();

        int fixedCount = 0;
        int skippedCount = 0;

        // Matches a bare & not already part of a valid XML/HTML entity:
        //   &amp;  &lt;  &gt;  &quot;  &apos;  &#123;  &#xAB;
        var bareAmpRegex = new Regex(@"&(?!(?:#\d+|#x[0-9a-fA-F]+|[a-zA-Z][a-zA-Z0-9]*);)",
            RegexOptions.Compiled);

        foreach (string file in files)
        {
            string original = File.ReadAllText(file, Encoding.UTF8);
            string fixed_ = bareAmpRegex.Replace(original, "&amp;");

            if (fixed_ == original)
            {
                Console.WriteLine($"  [no change]  {file}");
                skippedCount++;
            }
            else
            {
                File.WriteAllText(file, fixed_, Encoding.UTF8);
                int replacements = Regex.Matches(original, bareAmpRegex.ToString()).Count;
                Console.WriteLine($"  [fixed {replacements,3} occurrence(s)]  {file}");
                fixedCount++;
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Done. {fixedCount} file(s) updated, {skippedCount} file(s) unchanged.");
    }
}
