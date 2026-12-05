namespace Novolis.Commands.Engine;

internal static class CommandParserArgumentBinding
{
    public static ParseResult? BindNext(
        IReadOnlyList<CommandArgumentDefinition> argDefs,
        int index,
        string[] argumentTokens,
        ref int argIndex,
        Dictionary<string, object?> arguments)
    {
        var argDef = argDefs[index];
        if (argIndex >= argumentTokens.Length)
            return MissingRequired(argDef);

        if (argDef.Kind == CommandArgumentKind.String && index == argDefs.Count - 1)
        {
            BindTrailingString(argDef, argumentTokens, ref argIndex, arguments);
            return null;
        }

        return BindSingleToken(argDef, argumentTokens, ref argIndex, arguments);
    }

    static ParseResult? MissingRequired(CommandArgumentDefinition argDef)
    {
        if (!argDef.Required)
            return null;

        return ParseResult.Failed(
            new ParseFailure(
                ParseFailureCode.MissingArgument,
                $"Missing required argument '{argDef.Name}'.",
                argDef.Name));
    }

    static void BindTrailingString(
        CommandArgumentDefinition argDef,
        string[] argumentTokens,
        ref int argIndex,
        Dictionary<string, object?> arguments)
    {
        arguments[argDef.Name] = string.Join(" ", argumentTokens[argIndex..]);
        argIndex = argumentTokens.Length;
    }

    static ParseResult? BindSingleToken(
        CommandArgumentDefinition argDef,
        string[] argumentTokens,
        ref int argIndex,
        Dictionary<string, object?> arguments)
    {
        var token = argumentTokens[argIndex++];
        if (!TryParseArgument(token, argDef, out var value))
        {
            return ParseResult.Failed(
                new ParseFailure(
                    ParseFailureCode.InvalidArgument,
                    $"Invalid value for argument '{argDef.Name}'.",
                    token));
        }

        arguments[argDef.Name] = value;
        return null;
    }

    static bool TryParseArgument(string token, CommandArgumentDefinition definition, out object? value)
    {
        switch (definition.Kind)
        {
            case CommandArgumentKind.Integer:
                if (int.TryParse(token, out var intValue))
                {
                    value = intValue;
                    return true;
                }

                value = null;
                return false;
            case CommandArgumentKind.String:
                value = token;
                return true;
            case CommandArgumentKind.Double:
                if (double.TryParse(token, out var doubleValue))
                {
                    value = doubleValue;
                    return true;
                }

                value = null;
                return false;
            default:
                value = null;
                return false;
        }
    }
}