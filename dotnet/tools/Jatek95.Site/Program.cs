// Bakes the stories into the site.
//
// The stories live in the repository README, each between two invisible tags:
//
//   <!-- story:bomba -->
//   Markdown text…
//   <!-- /story -->
//
// A page asks for a story with the same tag, <!-- story:bomba -->, where the story should go.
// This tool turns each story into HTML and puts it in place of that tag, in every .html file
// of the published site.
//
// It also replaces "?v=dev" after a file name in .html and .js files (main.js?v=dev) with a
// hash of that file, so that browsers load a changed file again instead of an old copy from
// their cache (GitHub Pages lets them keep one for 10 minutes).
//
//   dotnet run --project tools/Jatek95.Site -- ../README.md out/wwwroot

using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Markdig;

if (args.Length != 2)
{
    Console.Error.WriteLine("usage: Jatek95.Site <README.md> <site folder>");
    return 2;
}

var stories = Stories.Read(File.ReadAllText(args[0]));
var pipeline = new MarkdownPipelineBuilder().UseAdvancedExtensions().Build();
var errors = 0;

foreach (var page in Directory.EnumerateFiles(args[1], "*.html", SearchOption.AllDirectories))
{
    var html = File.ReadAllText(page);
    var baked = Stories.Placeholder.Replace(html, m =>
    {
        var name = m.Groups[1].Value;
        if (stories.TryGetValue(name, out var markdown))
        {
            Console.WriteLine($"{Path.GetRelativePath(args[1], page)}: story '{name}'");
            return Markdown.ToHtml(markdown, pipeline).Trim();
        }
        Console.Error.WriteLine($"{page}: there is no story '{name}' in {args[0]}");
        errors++;
        return m.Value;
    });
    if (baked != html) File.WriteAllText(page, baked);
}

// Scripts first, so that a page's hash of main.js covers the stamped imports in main.js.
var files = Directory.GetFiles(args[1], "*.js", SearchOption.AllDirectories)
    .Concat(Directory.GetFiles(args[1], "*.html", SearchOption.AllDirectories));
foreach (var file in files)
{
    var text = File.ReadAllText(file);
    var stamped = Stories.DevVersion.Replace(text, m =>
    {
        var target = Path.Combine(Path.GetDirectoryName(file)!, m.Groups[1].Value);
        if (!File.Exists(target))
        {
            Console.Error.WriteLine($"{file}: {m.Groups[1].Value} does not exist");
            errors++;
            return m.Value;
        }
        var hash = Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(target)))[..10];
        return $"\"{m.Groups[1].Value}?v={hash}\"";
    });
    if (stamped != text) File.WriteAllText(file, stamped);
}

return errors == 0 ? 0 : 1;

static partial class Stories
{
    [GeneratedRegex(@"<!--\s*story:([\w-]+)\s*-->")]
    public static partial Regex Placeholder { get; }

    [GeneratedRegex(@"""([^""?]+)\?v=dev""")]
    public static partial Regex DevVersion { get; }

    [GeneratedRegex(@"<!--\s*story:([\w-]+)\s*-->(.*?)<!--\s*/story\s*-->", RegexOptions.Singleline)]
    private static partial Regex Section { get; }

    public static Dictionary<string, string> Read(string readme)
    {
        var stories = new Dictionary<string, string>();
        foreach (Match m in Section.Matches(readme))
        {
            if (!stories.TryAdd(m.Groups[1].Value, m.Groups[2].Value.Trim()))
                throw new InvalidDataException($"The story '{m.Groups[1].Value}' is in the README twice.");
            if (Placeholder.IsMatch(m.Groups[2].Value))
                throw new InvalidDataException($"The story '{m.Groups[1].Value}' is not closed with <!-- /story -->.");
        }
        return stories;
    }
}
