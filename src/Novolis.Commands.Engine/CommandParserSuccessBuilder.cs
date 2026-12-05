namespace Novolis.Commands.Engine;

internal static class CommandParserSuccessBuilder
{
    public static ParseResult Build(
        string originalPrompt,
        CommandDefinition definition,
        string[] argumentTokens,
        string? contextWord,
        IReadOnlyDictionary<string, ICommandArgumentParser> argumentParsers)
    {
        if (definition.ArgumentParserKey is not null)
        {
            return BuildWithParser(
                originalPrompt,
                definition,
                argumentTokens,
                contextWord,
                argumentParsers);
        }

        return BuildFromDefinitions(originalPrompt, definition, argumentTokens, contextWord);
    }

    static ParseResult BuildWithParser(
        string originalPrompt,
        CommandDefinition definition,
        string[] argumentTokens,
        string? contextWord,
        IReadOnlyDictionary<string, ICommandArgumentParser> argumentParsers)
    {
        if (!argumentParsers.TryGetValue(definition.ArgumentParserKey!, out var parser))
        {
            return ParseResult.Failed(
                new ParseFailure(
                    ParseFailureCode.InvalidArgument,
                    $"No argument parser registered for key '{definition.ArgumentParserKey}'.",
                    definition.ArgumentParserKey));
        }

        if (!parser.TryParse(definition, argumentTokens, out var parsedArguments, out var failure))
        {
            return failure is not null
                ? ParseResult.Failed(failure)
                : ParseResult.Failed(
                    new ParseFailure(
                        ParseFailureCode.InvalidArgument,
                        "Invalid arguments.",
                        string.Join(" ", argumentTokens)));
        }

        return ParseResult.Succeeded(new CommandEnvelope
        {
            Id = CommandId.New(),
            Name = definition.Name,
            OriginalPrompt = originalPrompt,
            ContextWord = contextWord,
            Arguments = parsedArguments
        });
    }

    static ParseResult BuildFromDefinitions(
        string originalPrompt,
        CommandDefinition definition,
        string[] argumentTokens,
        string? contextWord)
    {
        var arguments = new Dictionary<string, object?>();
        var argDefs = definition.Arguments;
        var argIndex = 0;

        for (var i = 0; i < argDefs.Count; i++)
        {
            var outcome = CommandParserArgumentBinding.BindNext(
                argDefs,
                i,
                argumentTokens,
                ref argIndex,
                arguments);
            if (outcome is not null)
                return outcome;
        }

        if (argIndex < argumentTokens.Length)
        {
            return ParseResult.Failed(
                new ParseFailure(
                    ParseFailureCode.InvalidArgument,
                    "Unexpected extra arguments.",
                    argumentTokens[argIndex]));
        }

        return ParseResult.Succeeded(new CommandEnvelope
        {
            Id = CommandId.New(),
            Name = definition.Name,
            OriginalPrompt = originalPrompt,
            ContextWord = contextWord,
            Arguments = arguments
        });
    }
}