using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using static Microsoft.CodeAnalysis.SymbolDisplayMemberOptions;

if (args is ["--check"])
{
    await Examples.CheckAsync();
    return;
}

var paths = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "pack.txt"));
if (paths.Length == 0 || paths.Any(path => !File.Exists(path)))
{
    throw new InvalidOperationException("Rebuild with the .NET 10 reference pack installed.");
}

bool web = args is ["--web", _, ..];
int skip = web ? paths.Length : 0;
if (web)
{
    var extra = File.ReadAllLines(args[1]);
    if (extra.Length == 0 || !extra.All(File.Exists))
    {
        Console.Error.WriteLine("Rebuild the Web probe in the same environment.");
        Environment.ExitCode = 1;
        return;
    }
    paths = [.. paths, .. extra];
    args = args[2..];
}
var references = paths.Select(path => MetadataReference.CreateFromFile(path)).ToArray();
var compilation = CSharpCompilation.Create("Catalog", references: references);
var format = new SymbolDisplayFormat(
    typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
    genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters |
                     SymbolDisplayGenericsOptions.IncludeTypeConstraints |
                     SymbolDisplayGenericsOptions.IncludeVariance,
    memberOptions: IncludeContainingType | IncludeExplicitInterface | IncludeModifiers |
                   IncludeParameters | IncludeType | IncludeRef,
    parameterOptions: SymbolDisplayParameterOptions.IncludeType |
                      SymbolDisplayParameterOptions.IncludeName |
                      SymbolDisplayParameterOptions.IncludeDefaultValue |
                      SymbolDisplayParameterOptions.IncludeParamsRefOut |
                      SymbolDisplayParameterOptions.IncludeExtensionThis,
    propertyStyle: SymbolDisplayPropertyStyle.ShowReadWriteDescriptor,
    miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes |
                          SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers |
                          SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);
var rows = new List<string>();
var index = new SortedDictionary<string, List<string>>(StringComparer.Ordinal);
int typeCount = 0;
int selected = 0;
foreach (var reference in references.Skip(skip))
{
    selected++;
    var assembly = (IAssemblySymbol)compilation.GetAssemblyOrModuleSymbol(reference)!;
    Visit(assembly.GlobalNamespace);
}

void Visit(INamespaceOrTypeSymbol parent)
{
    foreach (var member in parent.GetMembers())
    {
        if (member is INamespaceSymbol ns)
        {
            Visit(ns);
            continue;
        }
        if (member.DeclaredAccessibility != Accessibility.Public ||
            member is IMethodSymbol { AssociatedSymbol: not null } ||
            member is IFieldSymbol { AssociatedSymbol: not null })
        {
            continue;
        }
        string kind = member switch
        {
            INamedTypeSymbol t => "type." + t.TypeKind,
            IMethodSymbol method => method.MethodKind.ToString(),
            _ => member.Kind.ToString()
        };
        var attrs = member.GetAttributes().Select(a => a.AttributeClass?.Name)
            .Where(n => n is "ObsoleteAttribute" or "ExperimentalAttribute" or
                "RequiresPreviewFeaturesAttribute" or "SupportedOSPlatformAttribute" or
                "UnsupportedOSPlatformAttribute" or "RequiresDynamicCodeAttribute" or
                "RequiresUnreferencedCodeAttribute").Distinct().Order(StringComparer.Ordinal);
        string signature = member.ToDisplayString(format).Replace("\t", "\\t").ReplaceLineEndings(" ");
        rows.Add($"{member.ContainingNamespace}\t{member.ContainingAssembly.Name}\t{kind}\t{signature}\t{string.Join(',', attrs)}");
        if (member is INamedTypeSymbol type)
        {
            string space = type.ContainingNamespace.ToDisplayString();
            if (!index.TryGetValue(space, out var types))
            {
                index.Add(space, types = []);
            }
            static string LocalName(INamedTypeSymbol t)
            {
                var prefix = t.ContainingType is null ? "" : LocalName(t.ContainingType) + ".";
                return prefix + t.Name + (t.Arity == 0 ? "" : $"<{string.Join(", ", t.TypeParameters.Select(p => p.Name))}>");
            }
            var methods = type.GetMembers().OfType<IMethodSymbol>()
                .Where(m => m.DeclaredAccessibility == Accessibility.Public && m.MethodKind == MethodKind.Ordinary)
                .Select(m => m.Name).Distinct().Order(StringComparer.Ordinal);
            types.Add($"| `{LocalName(type)}` | {string.Join(", ", methods)} |");
            typeCount++;
            Visit(type);
        }
    }
}

Console.Error.WriteLine($"{selected} assemblies, {typeCount} types, {rows.Count - typeCount} members");
if (args is ["--map"])
{
    Console.WriteLine(web ? "# Типы и методы Microsoft.AspNetCore.App в .NET 10\n" : "# Типы и методы .NET 10\n");
    Console.WriteLine("[Как выбрать API и найти перегрузку](README.md)\n");
    Console.WriteLine($"В наборе {index.Count} пространств имён. Имена публичных методов приведены один раз для всех перегрузок. Пустая ячейка означает отсутствие собственных публичных методов категории Ordinary. Свойства, конструкторы, операторы, члены базовых типов и методы расширения ищи отдельно. Наличие типа не означает рекомендацию к применению.\n");
    foreach (var (space, types) in index)
    {
        Console.WriteLine($"## {space}\n");
        string version = web ? "aspnetcore-10.0" : "net-10.0";
        Console.WriteLine($"[Справка Microsoft](https://learn.microsoft.com/dotnet/api/{space.ToLowerInvariant()}?view={version})\n");
        Console.WriteLine("| Тип | Методы |\n|---|---|");
        foreach (string line in types.Order(StringComparer.Ordinal))
        {
            Console.WriteLine(line);
        }
        Console.WriteLine();
    }
    return;
}
Console.WriteLine("Namespace\tAssembly\tKind\tSignature\tDirectAttributes");
foreach (string row in rows.Order(StringComparer.Ordinal))
{
    if (args.All(term => row.Contains(term, StringComparison.OrdinalIgnoreCase)))
    {
        Console.WriteLine(row);
    }
}
