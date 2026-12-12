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

        // Strip plural / 3rd-person endings first without breaking silent-'e' words like "certificates".
        if (w.EndsWith("ies", StringComparison.Ordinal) && w.Length > 4)
            w = w[..^3] + "y";
        else if (w.EndsWith("zzes", StringComparison.Ordinal) && w.Length > 5)
            w = w[..^3];
        else if ((w.EndsWith("ches", StringComparison.Ordinal) || w.EndsWith("shes", StringComparison.Ordinal) ||
                  w.EndsWith("xes", StringComparison.Ordinal) || w.EndsWith("zes", StringComparison.Ordinal) ||
                  w.EndsWith("sses", StringComparison.Ordinal)) && w.Length > 4)
            w = w[..^2];
        else if (w.EndsWith("s", StringComparison.Ordinal) && !w.EndsWith("ss", StringComparison.Ordinal) && w.Length > 3)
            w = w[..^1];

        foreach (var suffix in new[] { "ment", "ing", "ed" })
            if (w.EndsWith(suffix, StringComparison.Ordinal) && w.Length - suffix.Length >= 3)
                return w[..^suffix.Length];

        return w;
    }

    private static bool TokenMatches(string queryToken, HashSet<string> passageWords)
    {
        if (passageWords.Contains(queryToken)) return true;
        if (queryToken.Length < 5) return false;

        foreach (var word in passageWords)
        {
            if (word.Length < 5) continue;
            var min = Math.Min(queryToken.Length, word.Length);
            var requiredPrefix = Math.Max(5, min - 2);
            var shared = 0;
            while (shared < min && queryToken[shared] == word[shared]) shared++;
            if (shared >= requiredPrefix) return true;
        }
        return false;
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
    public static List<ScoredPassage> Search(string question, IEnumerable<Passage> passages, int take = 3, double minScore = 0.25)
    {
        var q = Tokens(question).Distinct().ToList();
        if (q.Count == 0) return new List<ScoredPassage>();

        return passages
            .Select(p =>
            {
                var words = Tokens($"{p.Source} {p.Text}").ToHashSet();
                return new ScoredPassage(p, (double)q.Count(t => TokenMatches(t, words)) / q.Count);
            })
            .Where(x => x.Score >= minScore)
            .OrderByDescending(x => x.Score)
            .Take(take)
            .ToList();
    }
}
