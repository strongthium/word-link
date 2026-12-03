using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using Strongthium.WordLink;

namespace Strongthium.WordLink.Tools;

/// <summary>
/// <c>build glove.6B.zip [words.bin]</c> reads glove.6B.100d.txt straight out of the zip (Stanford NLP's GloVe, trained on
/// Wikipedia and Gigaword, public domain under the ODC PDDL) and writes the table: the 40,000 most common words of plain
/// letters, of which the 15,000 most common, less the stop words and the blocked ones, may be suggested.
/// <c>try [words.bin] [red|blue] [careful|normal|bold]</c> shows what the finder suggests for the sample board.
/// </summary>
internal static class Program
{
    private const int Words = 40_000;
    private const int Suggest = 15_000;
    private const string Entry = "glove.6B.100d.txt";

    private static int Main(string[] args)
    {
        var root = FindRoot();
        var table = Path.Combine(root, "src", "WordLink.Core", "Data", "words.bin");
        switch (args.FirstOrDefault())
        {
            case "build" when args.Length >= 2:
                Build(args[1], args.Length >= 3 ? args[2] : table);
                return 0;
            case "sim" when args.Length >= 3:
                Similarities(table, args[1..]);
                return 0;
            case "guess" when args.Length >= 2:
                Guess(table, args[1..]);
                return 0;
            case "try":
                Try(args.Length >= 2 && File.Exists(args[1]) ? args[1] : table, args.Skip(1).ToArray());
                return 0;
            default:
                Console.WriteLine("build <glove.6B.zip> [words.bin]   makes the word table\ntry [words.bin] [red|blue] [careful|normal|bold]   clues for the sample board\nguess <clue> [clue...]   what each clue points to on the sample guess board");
                return 1;
        }
    }

    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "word-link.slnx"))) return dir.FullName;
        throw new DirectoryNotFoundException("Run it from inside the word-link repository.");
    }

    private static HashSet<string> List(string name) =>
        File.ReadLines(Path.Combine(AppContext.BaseDirectory, name))
            .Where(line => !line.StartsWith('#'))
            .SelectMany(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .ToHashSet(StringComparer.Ordinal);

    private static void Build(string zip, string output)
    {
        var watch = Stopwatch.StartNew();
        var stop = List("stopwords.txt");
        var blocked = List("blocked.txt");
        var spelling = SpellCheck.Create("en-US") ?? throw new InvalidOperationException("Windows' en-US spell checker isn't installed.");
        var read = new List<(string Word, float[] Vector)>(Words);
        using (var archive = ZipFile.OpenRead(zip))
        using (var reader = new StreamReader((archive.GetEntry(Entry) ?? throw new FileNotFoundException($"{Entry} isn't in {zip}.")).Open()))
        {
            // GloVe lists its words most common first.
            var rank = 0;
            while (read.Count < Words && reader.ReadLine() is { } line)
            {
                rank++;
                var space = line.IndexOf(' ');
                var word = line[..space];
                if (word.Length < 2 || !word.All(c => c is >= 'a' and <= 'z')) continue;
                read.Add((word, line[(space + 1)..].Split(' ').Select(v => float.Parse(v, CultureInfo.InvariantCulture)).ToArray()));
            }
            Console.WriteLine($"Read {rank:N0} lines for {read.Count:N0} words; the last is \"{read[^1].Word}\".");
        }

        Sharpen(read.Select(r => r.Vector).ToList(), 3);

        // The suggestions: common dictionary words, not stop words or blocked ones.
        var entries = new List<(string Word, byte Flags, float[] Vector)>(read.Count);
        var suggestable = 0;
        var rejected = new List<string>();
        for (var i = 0; i < read.Count; i++)
        {
            var (word, vector) = read[i];
            var suggest = false;
            if (i < Suggest && word.Length >= 3 && !stop.Contains(word) && !blocked.Contains(word))
            {
                suggest = spelling.IsWord(word);
                if (!suggest) rejected.Add(word);
            }
            if (suggest) suggestable++;
            entries.Add((word, suggest ? WordTable.Suggestable : (byte)0, vector));
        }
        Console.WriteLine($"{suggestable:N0} may be suggested; the spell checker turned down {rejected.Count:N0}, such as {string.Join(", ", rejected.Take(30))}.");
        Directory.CreateDirectory(Path.GetDirectoryName(output)!);
        using (var file = File.Create(output)) WordTable.Write(file, entries);
        Console.WriteLine($"Wrote {output}: {new FileInfo(output).Length / 1024.0 / 1024:N2} MB in {watch.Elapsed.TotalSeconds:N0} s.");
    }

    /// <summary>
    /// Makes the vectors tell meanings apart better ("all-but-the-top", Mu and Viswanathan, 2018): each is made unit
    /// length, then the average of all of them is taken away, and so are the few directions they vary along most. Those
    /// carry how common a word is more than what it means, and make frequent words look close to everything.
    /// </summary>
    private static void Sharpen(List<float[]> vectors, int directions)
    {
        var dims = vectors[0].Length;
        foreach (var v in vectors) Unit(v);
        var mean = new double[dims];
        foreach (var v in vectors)
            for (var d = 0; d < dims; d++) mean[d] += v[d];
        for (var d = 0; d < dims; d++) mean[d] /= vectors.Count;
        foreach (var v in vectors)
            for (var d = 0; d < dims; d++) v[d] -= (float)mean[d];

        var covariance = new double[dims, dims];
        foreach (var v in vectors)
            for (var a = 0; a < dims; a++)
                for (var b = a; b < dims; b++) covariance[a, b] += v[a] * v[b];
        for (var a = 0; a < dims; a++)
            for (var b = 0; b < a; b++) covariance[a, b] = covariance[b, a];

        for (var k = 0; k < directions; k++)
        {
            // The direction of most variance, by power iteration, then taken out of the matrix for the next one.
            var u = Enumerable.Range(0, dims).Select(d => 1.0 / (d + 1)).ToArray();
            double value = 0;
            for (var step = 0; step < 500; step++)
            {
                var next = new double[dims];
                for (var a = 0; a < dims; a++)
                    for (var b = 0; b < dims; b++) next[a] += covariance[a, b] * u[b];
                value = Math.Sqrt(next.Sum(x => x * x));
                for (var a = 0; a < dims; a++) u[a] = next[a] / value;
            }
            for (var a = 0; a < dims; a++)
                for (var b = 0; b < dims; b++) covariance[a, b] -= value * u[a] * u[b];
            foreach (var v in vectors)
            {
                double along = 0;
                for (var d = 0; d < dims; d++) along += v[d] * u[d];
                for (var d = 0; d < dims; d++) v[d] -= (float)(along * u[d]);
            }
        }
        foreach (var v in vectors) Unit(v);
    }

    private static void Unit(float[] v)
    {
        var length = Math.Sqrt(v.Sum(x => (double)x * x));
        if (length > 0)
            for (var d = 0; d < v.Length; d++) v[d] = (float)(v[d] / length);
    }

    /// <summary>How alike pairs of words are in the table: <c>sim ocean sea piano lemon</c>.</summary>
    private static void Similarities(string path, string[] pairs)
    {
        WordTable table;
        using (var file = File.OpenRead(path)) table = WordTable.Read(file);
        var index = Enumerable.Range(0, table.Count).ToDictionary(table.Word);
        for (var i = 0; i + 1 < pairs.Length; i += 2)
            Console.WriteLine(index.TryGetValue(pairs[i], out var w) && table.Vector(pairs[i + 1]) is { } v
                ? $"{pairs[i],12} ~ {pairs[i + 1],-12} {table.Similarity(w, v):0.00}"
                : $"{pairs[i]} or {pairs[i + 1]} isn't in the table");
    }

    /// <summary>What each clue points to on the sample guess board, best fit first: <c>guess music sea</c>.</summary>
    private static void Guess(string path, string[] clues)
    {
        WordTable table;
        using (var file = File.OpenRead(path)) table = WordTable.Read(file);
        var board = GuessBoard.Sample();
        foreach (var clue in clues)
        {
            var search = Guesser.Rank(table, board, clue);
            Console.WriteLine($"\n{clue}{(search.Problem is { } p ? ": " + p : "")}");
            foreach (var guess in search.Guesses.Take(8))
                Console.WriteLine($"  {guess.Rank,2}. {guess.Word,-12} {guess.Similarity:0.00}  {guess.Strength}");
        }
    }

    private static void Try(string path, string[] options)
    {
        var watch = Stopwatch.StartNew();
        WordTable table;
        using (var file = File.OpenRead(path)) table = WordTable.Read(file);
        Console.WriteLine($"Loaded {table.Count:N0} words in {watch.ElapsedMilliseconds} ms.");
        var board = Board.Sample();
        var team = options.Contains("blue") ? Colour.Blue : Colour.Red;
        var boldnesses = options.Contains("careful") ? [Boldness.Careful] : options.Contains("bold") ? [Boldness.Bold]
            : options.Contains("normal") ? [Boldness.Normal] : new[] { Boldness.Careful, Boldness.Normal, Boldness.Bold };
        foreach (var boldness in boldnesses)
        {
            watch.Restart();
            var search = ClueFinder.Find(table, board, team, boldness, 8);
            Console.WriteLine($"\n{team}, {boldness} ({watch.ElapsedMilliseconds} ms){(search.Problem is { } p ? ": " + p : "")}");
            foreach (var clue in search.Clues)
                Console.WriteLine($"  {clue.Word,-14} {clue.Count}  {string.Join(", ", clue.Links),-40} nearest {clue.Nearest} ({clue.NearestColour}), gap {clue.Gap:0.00}{(clue.NearBlack ? "  NEAR BLACK" : "")}");
            if (search.Unknown.Count > 0) Console.WriteLine("  unknown: " + string.Join(", ", search.Unknown));
        }
    }
}
