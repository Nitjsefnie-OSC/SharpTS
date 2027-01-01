using SharpTS.Parsing;
using SharpTS.TypeSystem;
using Xunit;

namespace SharpTS.Tests.TypeCheckerTests;

public sealed class NamespaceGenericAliasTests
{
    [Theory]
    [InlineData("type S<T> = { message: T };", "S<string>")]
    [InlineData("namespace H { export type S = { message: string }; }", "H.S")]
    [InlineData("namespace H { export interface S<T> { message: T } }", "H.S<string>")]
    [InlineData("namespace H { export type S<T> = { message: T }; }", "H.S<string>")]
    [InlineData("declare namespace H { export type S<T> = { message: T }; }", "H.S<string>")]
    [InlineData("namespace O { export namespace H { export type S<T> = { message: T }; } }", "O.H.S<string>")]
    public void AnAnnotationChecksTheValue(string declaration, string type)
    {
        Assert.Empty(Codes($"{declaration} const x: {type} = {{ message: 'a' }};"));
        Assert.Equal(["TS2322"], Codes($"{declaration} const x: {type} = {{ message: 1 }};"));
    }

    private static string?[] Codes(string source)
        => [.. new TypeChecker().CheckWithRecovery(new Parser(new Lexer(source).ScanTokens()).ParseOrThrow()).Diagnostics.Select(d => d.TsCode)];
}
