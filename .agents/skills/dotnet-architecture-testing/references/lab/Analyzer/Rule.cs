using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class Boundary : DiagnosticAnalyzer
{
    static readonly DiagnosticDescriptor Rule = new("MOD001","Module boundary",
        "Orders cannot reference {0}", "Architecture", DiagnosticSeverity.Error, true);
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);
    public override void Initialize(AnalysisContext ctx)
    {
        ctx.EnableConcurrentExecution();
        ctx.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        ctx.RegisterSyntaxNodeAction(c =>
        {
            if(c.Compilation.AssemblyName!="Orders") return;
            var name=(SimpleNameSyntax)c.Node;
            var type=c.SemanticModel.GetSymbolInfo(name,c.CancellationToken).Symbol as INamedTypeSymbol;
            if(type?.ContainingAssembly?.Name!="Stock") return;
            var ns=type.ContainingNamespace.ToDisplayString();
            if(ns=="Stock.Internal" || ns.StartsWith("Stock.Internal.",System.StringComparison.Ordinal))
                c.ReportDiagnostic(Diagnostic.Create(Rule,name.GetLocation(),type.ToDisplayString()));
        },SyntaxKind.IdentifierName,SyntaxKind.GenericName);
    }
}
