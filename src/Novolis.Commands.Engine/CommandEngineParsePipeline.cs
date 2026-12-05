namespace Novolis.Commands.Engine;

internal static class CommandEngineParsePipeline
{
    public static ValueTask<ParseResult> ParseAsync<TContext>(
        string prompt,
        TContext context,
        BuiltInCommandMatcher builtInMatcher,
        CommandParser parser,
        ICommandRegistry registry,
        ICommandContextResolver<TContext> contextResolver,
        string trimmed,
        string normalized)
    {
        if (builtInMatcher.TryMatch(normalized, out var builtIn))
            return ValueTask.FromResult(ParseResult.Succeeded(builtIn!));

        var tokens = CommandTokenizer.Tokenize(normalized);
        if (tokens.Length == 0)
        {
            return ValueTask.FromResult(ParseResult.Failed(
                new ParseFailure(ParseFailureCode.UnknownCommand, "Unknown command.", trimmed)));
        }

        var contextAliases = contextResolver.GetContextAliases(context);
        var explicitContext = ResolveContextWord(tokens[0], contextAliases, registry);
        if (explicitContext is null)
        {
            return ValueTask.FromResult(ParseResult.Failed(
                new ParseFailure(
                    ParseFailureCode.UnknownContext,
                    "Orders must start with a station prefix (e.g. helm, tactical, weaps, pilot).",
                    tokens[0])));
        }

        var verbAliases = contextResolver.GetVerbAliases(context);
        var result = parser.Parse(trimmed, normalized, tokens, explicitContext, verbAliases);
        return ValueTask.FromResult(result);
    }

    static string? ResolveContextWord(
        string firstToken,
        IReadOnlyDictionary<string, string> contextAliases,
        ICommandRegistry registry)
    {
        if (contextAliases.TryGetValue(firstToken, out var alias))
            return alias;

        return registry.IsKnownContext(firstToken) ? firstToken : null;
    }
}