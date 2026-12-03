using System.IO.Compression;
using System.Text;

namespace Strongthium.WordLink;

/// <summary>
/// What words mean, as numbers: for each of about 40,000 common English words, a list of 100 numbers (a word vector)
/// placed so that words used in the same kind of sentences point the same way. Two words are related as much as their
/// vectors point the same way (cosine similarity: 1 the same, 0 unrelated). The numbers are GloVe's (Stanford NLP,
/// public domain), trimmed by tools/BuildWordData into words.bin, which is inside the program.
/// </summary>
/// <remarks>
/// words.bin, Brotli-compressed: "WLW1", the number of words and of numbers per word (two Int32s), then each word as
/// one byte of flags (<see cref="Suggestable"/>), its length in one byte and its letters, then every word's numbers in
/// the same order, one signed byte each. A word's numbers are scaled to fill -127..127; they're made unit length again
/// here, so the scale isn't kept.
/// </remarks>
public sealed class WordTable
{
    public const byte Suggestable = 1;
    private static readonly byte[] Magic = "WLW1"u8.ToArray();

    private readonly string[] words;
    private readonly byte[] flags;
    private readonly float[] vectors;
    private readonly Dictionary<string, int> index;

    public int Dimensions { get; }

    public int Count => words.Length;

    /// <summary>The words that may be suggested as clues, by their index, most common first.</summary>
    public IReadOnlyList<int> Candidates { get; }

    private WordTable(string[] words, byte[] flags, float[] vectors, int dimensions)
    {
        this.words = words;
        this.flags = flags;
        this.vectors = vectors;
        Dimensions = dimensions;
        index = new Dictionary<string, int>(words.Length, StringComparer.Ordinal);
        for (var i = 0; i < words.Length; i++) index.TryAdd(words[i], i);
        Candidates = Enumerable.Range(0, words.Length).Where(i => (flags[i] & Suggestable) != 0).ToArray();
    }

    private static readonly Lazy<WordTable> Builtin = new(() =>
    {
        using var stream = typeof(WordTable).Assembly.GetManifestResourceStream("words.bin")
            ?? throw new InvalidOperationException("The word table isn't in the program: run tools/BuildWordData.");
        return Read(stream);
    });

    /// <summary>The table inside the program, read the first time it's asked for (about a quarter of a second).</summary>
    public static WordTable Load() => Builtin.Value;

    /// <summary>Reads a table written by <see cref="Write"/>.</summary>
    public static WordTable Read(Stream compressed)
    {
        using var brotli = new BrotliStream(compressed, CompressionMode.Decompress);
        using var reader = new BinaryReader(brotli, Encoding.ASCII);
        if (!reader.ReadBytes(4).AsSpan().SequenceEqual(Magic)) throw new InvalidDataException("Not a word table.");
        var count = reader.ReadInt32();
        var dimensions = reader.ReadInt32();
        if (count <= 0 || dimensions <= 0 || dimensions > 1024) throw new InvalidDataException("The word table's header is wrong.");
        var words = new string[count];
        var flags = new byte[count];
        for (var i = 0; i < count; i++)
        {
            flags[i] = reader.ReadByte();
            words[i] = Encoding.ASCII.GetString(reader.ReadBytes(reader.ReadByte()));
        }
        var raw = reader.ReadBytes(count * dimensions);
        if (raw.Length != count * dimensions) throw new InvalidDataException("The word table ends early.");
        var vectors = new float[raw.Length];
        for (var w = 0; w < count; w++)
        {
            var offset = w * dimensions;
            double length = 0;
            for (var d = 0; d < dimensions; d++)
            {
                float value = (sbyte)raw[offset + d];
                vectors[offset + d] = value;
                length += value * value;
            }
            var scale = length > 0 ? (float)(1 / Math.Sqrt(length)) : 0;
            for (var d = 0; d < dimensions; d++) vectors[offset + d] *= scale;
        }
        return new WordTable(words, flags, vectors, dimensions);
    }

    /// <summary>Writes a table: the words in order (most common first), their flags and their vectors.</summary>
    public static void Write(Stream output, IReadOnlyList<(string Word, byte Flags, float[] Vector)> entries)
    {
        if (entries.Count == 0) throw new ArgumentException("No words.", nameof(entries));
        var dimensions = entries[0].Vector.Length;
        using var brotli = new BrotliStream(output, CompressionLevel.SmallestSize, leaveOpen: true);
        using var writer = new BinaryWriter(brotli, Encoding.ASCII);
        writer.Write(Magic);
        writer.Write(entries.Count);
        writer.Write(dimensions);
        foreach (var (word, flags, vector) in entries)
        {
            if (word.Length is 0 or > 255 || vector.Length != dimensions) throw new ArgumentException($"Bad entry: {word}.", nameof(entries));
            writer.Write(flags);
            writer.Write((byte)word.Length);
            writer.Write(Encoding.ASCII.GetBytes(word));
        }
        foreach (var (_, _, vector) in entries)
        {
            var largest = vector.Max(Math.Abs);
            var scale = largest > 0 ? 127 / largest : 0;
            foreach (var value in vector) writer.Write((sbyte)Math.Clamp(MathF.Round(value * scale), -127, 127));
        }
    }

    /// <summary>A table made in memory, for tests.</summary>
    internal static WordTable FromVectors(IReadOnlyList<(string Word, bool Suggestable, float[] Vector)> entries)
    {
        using var buffer = new MemoryStream();
        Write(buffer, entries.Select(e => (e.Word, e.Suggestable ? WordTable.Suggestable : (byte)0, e.Vector)).ToList());
        buffer.Position = 0;
        return Read(buffer);
    }

    public string Word(int i) => words[i];

    public bool CanSuggest(int i) => (flags[i] & Suggestable) != 0;

    public bool Contains(string word) => index.ContainsKey(word);

    /// <summary>A word's unit vector, or null if it isn't known. A board word of several words ("ice cream") is the
    /// average of its words, if all of them are known, or the words run together, if that's a word.</summary>
    public float[]? Vector(string text)
    {
        var word = ClueRules.Normalize(text);
        if (word.Length == 0) return null;
        if (index.TryGetValue(word, out var i)) return vectors.AsSpan(i * Dimensions, Dimensions).ToArray();
        var parts = word.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length > 1)
        {
            if (index.TryGetValue(string.Concat(parts), out var joined)) return vectors.AsSpan(joined * Dimensions, Dimensions).ToArray();
            if (parts.All(index.ContainsKey))
            {
                var sum = new float[Dimensions];
                foreach (var part in parts)
                {
                    var at = index[part] * Dimensions;
                    for (var d = 0; d < Dimensions; d++) sum[d] += vectors[at + d];
                }
                Normalize(sum);
                return sum;
            }
        }
        return null;
    }

    /// <summary>How alike word <paramref name="i"/> is to a unit vector: -1..1.</summary>
    public float Similarity(int i, float[] unit)
    {
        var at = i * Dimensions;
        float sum = 0;
        for (var d = 0; d < Dimensions; d++) sum += vectors[at + d] * unit[d];
        return sum;
    }

    internal static void Normalize(float[] vector)
    {
        double length = 0;
        foreach (var value in vector) length += value * value;
        if (length <= 0) return;
        var scale = (float)(1 / Math.Sqrt(length));
        for (var d = 0; d < vector.Length; d++) vector[d] *= scale;
    }
}
