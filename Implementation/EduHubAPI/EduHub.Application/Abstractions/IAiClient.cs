using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Application.Abstractions
{
    /// <summary>
    /// Provides access to the configured artificial intelligence text-generation client.
    /// </summary>
    public interface IAiClient
    {
        /// <summary>Returns the model's text, or null when it is unavailable (caller falls back).</summary>
        /// <param name="system">The system instructions supplied to the model.</param>
        /// <param name="prompt">The user prompt supplied to the model.</param>
        /// <param name="ct">A token for cancelling the operation.</param>
        /// <returns>The generated text, or <see langword="null"/> when no response is available.</returns>
        Task<string?> GenerateAsync(string system, string prompt, CancellationToken ct);
    }
}
