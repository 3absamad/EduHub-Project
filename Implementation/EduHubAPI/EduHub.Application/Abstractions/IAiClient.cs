using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Application.Abstractions
{
    public interface IAiClient
    {
        /// <summary>Returns the model's text, or null when it is unavailable (caller falls back).</summary>
        Task<string?> GenerateAsync(string system, string prompt, CancellationToken ct);
    }
}
