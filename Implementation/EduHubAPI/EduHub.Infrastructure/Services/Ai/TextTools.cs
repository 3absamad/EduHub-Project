using System.Text;
using System.Text.RegularExpressions;

namespace EduHub.Infrastructure.Services.Ai;

/// <summary>Represents a source passage used by the AI assistant.</summary>
/// <param name="Source">The source title or identifier.</param><param name="Text">The passage text.</param>
public sealed record Passage(string Source, string Text);
/// <summary>Represents a source passage and its relevance score.</summary>
/// <param name="Passage">The scored passage.</param><param name="Score">The relevance score.</param>
public sealed record ScoredPassage(Passage Passage, double Score);

/// <summary>Provides text tokenization, summarization, chunking, and search helpers.</summary>
public static class TextTools
{
    private static readonly HashSet<string> Stop = new(StringComparer.OrdinalIgnoreCase)
    {
        "a","an","the","and","or","but","if","then","of","to","in","on","at","for","with","by","from","as",
        "is","are","was","were","be","been","it","its","this","that","these","those","you","your","we","our",
        "i","me","my","can","do","does","did","how","what","when","where","why","who","which","not","no","so",
        "than","too","very","will","would","should","could","about","into","over","also","has","have","had"
    };

    /// <summary>Extracts normalized, non-stop-word tokens from text.</summary>
    public static List<string> Tokens(string text)
    {
        var tokens = new List<string>();
        var word = new StringBuilder();

        void Flush()
        {
            if (word.Length > 1 && !Stop.Contains(word.ToString())) tokens.Add(Stem(word.ToString()));
            word.Clear();
        }

        foreach (var ch in text)
        {
            if (char.IsLetterOrDigit(ch)) word.Append(char.ToLowerInvariant(ch));
            else Flush();
        }
        Flush();
        return tokens;
    }

    private static string Stem(string w)
    {
        if (w.Length <= 3) return w;
        foreach (var suffix in new[] { "ing", "ed", "es", "s" })
            if (w.EndsWith(suffix, StringComparison.Ordinal) && w.Length - suffix.Length >= 3)
                return w[..^suffix.Length];
        return w;
    }

    /// <summary>Splits text into meaningful sentences.</summary>
    public static List<string> Sentences(string text)
    {
        var parts = Regex.Split(text.Replace("\r", ""), @"(?<=[.!?\u061F])\s+|\n+")
            .Select(s => s.Trim()).Where(s => s.Length >= 15).ToList();
        if (parts.Count == 0 && !string.IsNullOrWhiteSpace(text)) parts.Add(text.Trim());
        return parts;
    }

    /// <summary>Shortens text to a maximum length.</summary>
    public static string Shorten(string s, int max) =>
        s.Length <= max ? s : s[..(max - 1)].TrimEnd() + "…";

    /// <summary>Most "central" sentences by word frequency, kept in their original order.</summary>
    public static (string Summary, List<string> KeyPoints) Summarize(string text, int summarySentences = 3, int keyPoints = 5)
    {
        var sentences = Sentences(text);
        if (sentences.Count == 0) return (string.Empty, new List<string>());

        var freq = new Dictionary<string, int>();
        foreach (var s in sentences)
            foreach (var t in Tokens(s))
                freq[t] = freq.GetValueOrDefault(t) + 1;

        var scored = sentences.Select((s, i) =>
        {
            var toks = Tokens(s);
            var score = toks.Count == 0 ? 0 : toks.Sum(t => freq[t]) / Math.Sqrt(toks.Count);
            return (Index: i, Sentence: s, Score: score);
        }).ToList();

        List<string> Top(int n) => scored.OrderByDescending(x => x.Score).Take(n)
            .OrderBy(x => x.Index).Select(x => x.Sentence).ToList();

        return (string.Join(" ", Top(summarySentences)), Top(keyPoints).Select(p => Shorten(p, 220)).ToList());
    }

    /// <summary>Splits text into sentence-preserving chunks.</summary>
    public static List<string> Chunk(string text, int maxChars = 500)
    {
        var chunks = new List<string>();
        var current = new StringBuilder();
        foreach (var s in Sentences(text))
        {
            if (current.Length > 0 && current.Length + s.Length > maxChars)
            {
                chunks.Add(current.ToString().Trim());
                current.Clear();
            }
            current.Append(s).Append(' ');
        }
        if (current.Length > 0) chunks.Add(current.ToString().Trim());
        return chunks;
    }

    /// <summary>Score = share of the question's words found in the passage. Weak matches are dropped.</summary>
    public static List<ScoredPassage> Search(string question, IEnumerable<Passage> passages, int take = 3, double minScore = 0.34)
    {
        var q = Tokens(question).Distinct().ToList();
        if (q.Count == 0) return new List<ScoredPassage>();

        return passages
            .Select(p =>
            {
                var words = Tokens(p.Text).ToHashSet();
                return new ScoredPassage(p, (double)q.Count(words.Contains) / q.Count);
            })
            .Where(x => x.Score >= minScore)
            .OrderByDescending(x => x.Score)
            .Take(take)
            .ToList();
    }
}
