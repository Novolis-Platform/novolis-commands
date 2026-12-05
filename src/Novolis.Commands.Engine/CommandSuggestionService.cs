using System.Collections.Frozen;

namespace Novolis.Commands.Engine;

/// <summary>
/// Suggests close verb phrases when parsing fails with <see cref="ParseFailureCode.UnknownCommand"/>.
/// </summary>
public sealed class CommandSuggestionService
{
    /// <summary>Returns close verb phrase suggestions for a failed parse.</summary>
    public IReadOnlyList<string> Suggest(
        IReadOnlyList<string> tokens,
        int verbStartIndex,
        string? contextWord,
        ICommandRegistry registry,
        int maxSuggestions = 3)
    {
        if (verbStartIndex >= tokens.Count)
            return [];

        var typedFragment = string.Join(' ', tokens.Skip(verbStartIndex));
        var candidates = new List<(string Phrase, int Distance)>();

        foreach (var definition in registry.GetAll())
        {
            if (contextWord is not null &&
                (definition.ContextWord is null ||
                 !string.Equals(definition.ContextWord, contextWord, StringComparison.OrdinalIgnoreCase)))
                continue;

            foreach (var verb in definition.Verbs)
            {
                var distance = CommandLevenshteinDistance.Compute(typedFragment, verb);
                candidates.Add((verb, distance));
            }
        }

        return candidates
            .OrderBy(c => c.Distance)
            .ThenBy(c => c.Phrase, StringComparer.OrdinalIgnoreCase)
            .Take(maxSuggestions)
            .Select(c => c.Phrase)
            .ToArray();
    }

}
