using ArchUnitNET.Loader;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
using Net = NetArchTest.Rules.Types;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

var assembly = typeof(Orders.Good.Handler).Assembly;
var model = new ArchLoader().LoadAssemblies(assembly).Build();
var forbidden = Types().That().ResideInNamespace("Stock.Internal");
foreach (var name in new[]{"Good","Call","Nested","Literal","Sibling","Domain","Alias"})
{
    string ns = "Orders." + name;
    var origin = Types().That().ResideInNamespace(ns);
    if (!origin.GetObjects(model).Any() || !forbidden.GetObjects(model).Any())
        throw new Exception("Empty selection " + ns);
    var arch = !origin.Should().NotDependOnAny(forbidden).HasNoViolations(model);
    var selected = Net.InAssembly(assembly).That().ResideInNamespace(ns);
    if (!selected.GetTypes().Any()) throw new Exception(ns);
    var net = !Net.InAssembly(assembly).That().ResideInNamespace(ns)
        .ShouldNot().HaveDependencyOn("Stock.Internal").GetResult().IsSuccessful;
    Console.WriteLine($"{ns} forbidden dependency: ArchUnitNET={arch} NetArchTest={net}");
    if (arch != (name is "Call" or "Nested" or "Domain") || net != arch)
        throw new Exception(ns);
}
if(Types().That().ResideInNamespace("Orders.Missing").GetObjects(model).Any()
    || Net.InAssembly(assembly).That().ResideInNamespace("Orders.Missing").GetTypes().Any())
    throw new Exception("Expected empty negative control");
Console.WriteLine("Empty scope detected by both selectors");
// Inventory is independent of the selectors under test.
var inventory=new[]{typeof(Orders.Good.Handler),typeof(Orders.Call.Handler)};
int Unmapped(params string[] roots)=>inventory.Count(t=>roots.Count(root=>
    t.Namespace==root || t.Namespace!.StartsWith(root+".",StringComparison.Ordinal))!=1);
if(Unmapped("Orders")!=0 || Unmapped("Orders.Good")!=1 || Unmapped("Orders","Orders.Call")!=1)
    throw new Exception("Ownership coverage");
Console.WriteLine("Ownership inventory: complete, partial and overlapping selectors distinguished");
using(var file=File.OpenRead("../Orders/bin/Release/net10.0/Orders.dll"))
using(var pe=new PEReader(file))
{
    var md=pe.GetMetadataReader();
    var refs=md.AssemblyReferences.Select(h=>md.GetString(md.GetAssemblyReference(h).Name)).ToArray();
    if(refs.Contains("Stock") || !refs.Contains("Contracts")) throw new Exception("Unexpected assembly references");
    Console.WriteLine("Orders metadata: Contracts present, unused Stock absent");
}
foreach(var bad in new[]{false,true})
{
    var services=new ServiceCollection();
    services.AddScoped<Stock.Contracts.IStock,Stock.Internal.RealStock>();
    if(bad) services.AddScoped<Stock.Contracts.IStock,Orders.WrongOwner>();
    using var provider=services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes=true,ValidateOnBuild=true });
    using var scope=provider.CreateScope();
    var resolved=scope.ServiceProvider.GetServices<Stock.Contracts.IStock>().ToArray();
    bool valid=resolved.Length==1 && resolved.Single() is Stock.Internal.RealStock;
    if(valid==bad) throw new Exception("DI ownership");
    Console.WriteLine($"DI registrations={resolved.Length} allowed={valid}");
}

bool Leak(System.Type t) => t.Namespace=="Stock.Internal" || t == typeof(IQueryable)
    || (t.IsGenericType && t.GetGenericTypeDefinition()==typeof(IQueryable<>))
    || (t.HasElementType && Leak(t.GetElementType()!)) || t.GetGenericArguments().Any(Leak);
foreach (var type in new[]{typeof(Orders.Good.Handler),typeof(Orders.Nested.Handler),typeof(Orders.BadQuery),typeof(Orders.BadInput)})
{
    var hits=type.GetMethods().Where(m=>m.DeclaringType==type &&
        (Leak(m.ReturnType)||m.GetParameters().Any(p=>Leak(p.ParameterType)))).ToArray();
    Console.WriteLine($"signature {type}: {string.Join(",",hits.Select(x=>x.Name))}");
    if(hits.Length!=(type==typeof(Orders.Good.Handler)?0:1)) throw new Exception(type.Name);
}
if (typeof(Stock.Internal.Hidden).IsVisible || !typeof(Stock.Internal.Store).IsVisible)
    throw new Exception("visibility");
Console.WriteLine("visibility: Hidden internal, Store public");
bool DtoLeak(System.Type t, HashSet<System.Type> visited)
{
    if (!visited.Add(t)) return false;
    if (Leak(t)) return true;
    if (t.HasElementType) return DtoLeak(t.GetElementType()!,visited);
    if (t.GetGenericArguments().Any(a=>DtoLeak(a,visited))) return true;
    return t.Namespace=="Wire" && t.GetProperties().Any(p=>DtoLeak(p.PropertyType,visited));
}
if (DtoLeak(typeof(Wire.Safe),new()) || !DtoLeak(typeof(Wire.UnsafeResponse),new()))
    throw new Exception("Nested DTO traversal");
Console.WriteLine("DTO: recursive safe graph accepted, nested query rejected");
bool Edge(string from,string to)
{
    var a=Types().That().ResideInNamespace(from);
    var b=Types().That().ResideInNamespace(to);
    if(!a.GetObjects(model).Any()||!b.GetObjects(model).Any()) throw new Exception("Missing module");
    return !a.Should().NotDependOnAny(b).HasNoViolations(model);
}
if (!Edge("Left","Right") || !Edge("Right","Left") || Edge("Stock.Contracts","Orders.Good"))
    throw new Exception("Same-assembly cycle");
Console.WriteLine("Same assembly: Left -> Right -> Left, no reverse contract edge");

foreach(var scenario in new[]{"clean","unused","cycle","fixed"})
{
    var edges=new Dictionary<string,string[]>();
    foreach(var key in new[]{"Orders","Stock","Contracts"})
    {
        using var doc=JsonDocument.Parse(File.ReadAllText($"../{scenario}-{key}.json"));
        edges[key]=doc.RootElement.GetProperty("Items").GetProperty("ProjectReference")
            .EnumerateArray().Select(i=>Path.GetFileNameWithoutExtension(i.GetProperty("FullPath").GetString()!)).ToArray();
    }
    bool Loop(string node, HashSet<string> path) =>
        !path.Add(node) || edges[node].Any(next=>Loop(next,new(path)));
    bool cycle=edges.Keys.Any(n=>Loop(n,new()));
    bool bad=edges["Orders"].Contains("Stock");
    Console.WriteLine($"{scenario} Orders->{string.Join(",",edges["Orders"])} cycle={cycle}");
    if(!edges["Orders"].Contains("Contracts") || bad!=(scenario is "unused" or "cycle") || cycle!=(scenario=="cycle"))
        throw new Exception(scenario);
}

namespace Stock.Contracts { public interface IStock { int Count(); } }
namespace Left { public class A { public Right.B? Next {get;} } }
namespace Right { public class B { public Left.A? Next {get;} } }
namespace Wire
{
    public class Safe { public Safe? Parent {get;} }
    public class UnsafeResponse { public List<Page> Pages {get;}=new(); }
    public class Page { public IQueryable<int>? Items {get;} }
}
namespace Stock.Internal
{
    internal sealed class RealStock : Stock.Contracts.IStock { public int Count()=>1; }
    internal class Hidden { }
    public class Store { public static int Count()=>1; }
}
namespace Stock.Internalized { public class Allowed { } }
namespace Orders.Good { public class Handler { public int Get(Stock.Contracts.IStock port)=>port.Count(); } }
namespace Orders.Call { public class Handler { public int Get()=>Stock.Internal.Store.Count(); } }
namespace Orders.Nested { public class Handler { public Task<List<Stock.Internal.Store[]>> Get()=>throw new NotSupportedException(); } }
namespace Orders.Literal { public class Handler { public string Get()=>"Stock.Internal.Store"; } }
namespace Orders.Sibling { public class Handler { public Stock.Internalized.Allowed Get()=>new(); } }
namespace Orders.Domain { public class Invoice { public Stock.Internal.Store Load()=>new(); } }
namespace Orders.Alias { public class Handler { public string Get()=>nameof(Stock.Internal.Store); } }
namespace Orders
{
    internal sealed class WrongOwner : Stock.Contracts.IStock { public int Count()=>0; }
    public interface BadQuery { Task<IQueryable<int>> List(); }
    public interface BadInput { void Set(Stock.Internal.Store[] items); }
}
