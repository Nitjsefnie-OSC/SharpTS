using SharpTS.Parsing;
using Xunit;

namespace SharpTS.Tests.ParserTests;

public class ExportDefaultDeclarationTests
{
    [Theory]
    [InlineData("export default interface Options { color: string; }")]
    [InlineData("export default abstract class Shape { abstract area(): number; }")]
    [InlineData("export default class Shape { area(): number { return 1; } }")]
    public void ParsesADefaultExportedDeclaration(string source)
    {
        var statements = new Parser(new Lexer(source).ScanTokens()).ParseOrThrow();

        Assert.NotNull(Assert.IsType<Stmt.Export>(Assert.Single(statements)).Declaration);
    }
}
