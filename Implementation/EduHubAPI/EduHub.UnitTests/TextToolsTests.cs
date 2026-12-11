using EduHub.Infrastructure.Services.Ai;
using FluentAssertions;

namespace EduHub.UnitTests;

/// <summary>
/// Unit tests for text summarization, search, and chunking helpers in <see cref="TextTools"/>.
/// </summary>
public class TextToolsTests
{
    private const string Lesson =
        "A Web API exposes data and actions over HTTP. Clients send requests and receive JSON responses. " +
        "Controllers group related endpoints together. Attribute routing maps a verb and a path to an action. " +
        "Swagger lets you try every endpoint from the browser. Status codes tell the client what happened.";

    /// <summary>
    /// Verifies that extractive summarization returns only sentences present in the source text.
    /// </summary>
    [Fact]
    public void Summarize_uses_only_sentences_from_the_source()
    {
        var (summary, points) = TextTools.Summarize(Lesson);

        summary.Should().NotBeNullOrWhiteSpace();
        points.Should().NotBeEmpty().And.HaveCountLessThanOrEqualTo(5);
        foreach (var p in points) Lesson.Should().Contain(p);
    }

    /// <summary>
    /// Verifies that search returns the passage relevant to the query.
    /// </summary>
    [Fact]
    public void Search_finds_the_relevant_passage()
    {
        var passages = new[]
        {
            new Passage("JWT", "JWT authentication uses signed tokens to identify users."),
            new Passage("EF", "EF Core maps classes to database tables.")
        };

        TextTools.Search("How does JWT authentication work?", passages)
            .Should().ContainSingle().Which.Passage.Source.Should().Be("JWT");
    }

    /// <summary>
    /// Verifies that search returns no results when the query is unrelated to any text.
    /// </summary>
    [Fact]
    public void Search_returns_nothing_for_an_unrelated_question() =>
        TextTools.Search("What is the capital of France?", new[] { new Passage("EF", "EF Core maps classes to database tables.") })
            .Should().BeEmpty();

    /// <summary>
    /// Verifies that search matches simple morphological word variations.
    /// </summary>
    [Fact]
    public void Search_matches_simple_word_forms()
    {
        var hits = TextTools.Search("How does EF Core map classes to tables?",
            new[] { new Passage("EF", "EF Core maps classes to database tables.") });

        hits.Should().ContainSingle();
    }

    /// <summary>
    /// Verifies that chunking keeps every output segment within the configured size limit.
    /// </summary>
    [Fact]
    public void Chunk_keeps_chunks_within_the_limit()
    {
        var text = string.Join(" ", Enumerable.Range(1, 40).Select(i => $"This is sentence number {i} of the lesson."));

        var chunks = TextTools.Chunk(text, 200);

        chunks.Should().HaveCountGreaterThan(1);
        chunks.Should().OnlyContain(c => c.Length <= 200);
    }

    /// <summary>
    /// Verifies that search matches plurals, morphological variants, and passage titles such as enrollment and certificates.
    /// </summary>
    [Theory]
    [InlineData("enrollment", "Enrolling in a course")]
    [InlineData("certificates", "Certificates")]
    [InlineData("registration", "Registration")]
    [InlineData("payments", "Enrolling in a course")]
    public void Search_matches_support_topic_variants(string query, string expectedSource)
    {
        var passages = new[]
        {
            new Passage("Registration", "To create an account open the Sign up page. You can register as a Student or Instructor."),
            new Passage("Enrolling in a course", "Free courses open when you click Enroll. Paid courses use checkout and payment confirmation."),
            new Passage("Certificates", "You receive a PDF certificate after finishing all lessons.")
        };

        TextTools.Search(query, passages).Should().Contain(h => h.Passage.Source == expectedSource);
    }
}