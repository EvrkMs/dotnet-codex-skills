using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using Avalonia.Themes.Fluent;
using Avalonia.Automation;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Lab;
public partial class View : UserControl {
 public View() => InitializeComponent();
}
public class Model : INotifyPropertyChanged {
 public event PropertyChangedEventHandler? PropertyChanged;
 static readonly PropertyChangedEventArgs Change = new(nameof(Caption));
 public string Caption {get;private set;}="A";
 public void Update(int i,bool cache){
  Caption=(i&1)==0?"A":"B";
  PropertyChanged?.Invoke(this,cache?Change:new PropertyChangedEventArgs(nameof(Caption)));
 }
}
class Cmd : ICommand {
 public event EventHandler? CanExecuteChanged {add{} remove{}}
 public bool CanExecute(object? p)=>true;
 public int Sum;
 [MethodImpl(MethodImplOptions.NoInlining)]
 public void Execute(object? p)=>Sum+=(int)p!;
}
class Program {
 static readonly Cmd Command=new();
 static Func<int>? sink;
 static readonly Model Source=new();
 static int count;
 [MethodImpl(MethodImplOptions.NoInlining)]
 static void Box(int i)=>Command.Execute(i);
 [MethodImpl(MethodImplOptions.NoInlining)]
 static void Capture(int i)=>sink=()=>i;
 [MethodImpl(MethodImplOptions.NoInlining)]
 static WeakReference Attach(bool detach){
  var owner=new Model();
  PropertyChangedEventHandler h=(_,_)=>GC.KeepAlive(owner);
  Source.PropertyChanged+=h;
  if(detach)Source.PropertyChanged-=h;
  return new WeakReference(owner);
 }
 static void Measure(string name, Action<int> action){
  const int N=20000;
  for(int i=0;i<N;i++)action(i);
  Thread.Sleep(100);
  for(int r=0;r<5;r++){
   var start=Stopwatch.GetTimestamp();
   long bytes=GC.GetAllocatedBytesForCurrentThread();
   for(int i=0;i<N;i++)action(i);
   bytes=GC.GetAllocatedBytesForCurrentThread()-bytes;
   double ns=Stopwatch.GetElapsedTime(start).TotalNanoseconds/N;
   Console.WriteLine($"sample {name} {r} {ns:F2} {bytes/(double)N:F2}");
  }
 }
 static void Main(){
  Console.WriteLine(Environment.Version);
  AppBuilder.Configure<Application>().UseHeadless(new AvaloniaHeadlessPlatformOptions()).SetupWithoutStarting();
  Application.Current!.Styles.Add(new FluentTheme());
  var m=new Model();
  m.PropertyChanged+=(_,_)=>count++;
  Measure("fresh",i=>m.Update(i,false));
  Measure("cached",i=>m.Update(i,true));
  if(count!=240000)throw new Exception("INPC");
  Measure("box",Box);
  object one=1;
  Measure("preboxed",_=>Command.Execute(one));
  Measure("closure",Capture);
  Measure("static",_=>sink=static()=>1);
  Console.WriteLine($"checksum {Command.Sum} {sink!()}");
  foreach(var name in new[]{"Fast","Dynamic"}){
   var view=new View();
   var model=new Model();
   var label=view.FindControl<TextBlock>(name)!;
   label.DataContext=model;
   var w=new Window{Content=view};
   w.Show();
   var go=view.FindControl<Button>("Go")!;
   if(AutomationProperties.GetName(go)!="Run" || !go.Focus())throw new Exception("a11y");
   Measure(name,i=>model.Update(i,true));
   if(label.Text!="B")throw new Exception("binding");
   model.Update(0,true);
   if(label.Text!="A")throw new Exception("stale");
   w.Close();
  }
  var held=Attach(false);var freed=Attach(true);
  GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
  Console.WriteLine($"retain {held.IsAlive} {freed.IsAlive} heap {GC.GetTotalMemory(false)} rss {Environment.WorkingSet} collections {GC.CollectionCount(0)} {GC.CollectionCount(1)} {GC.CollectionCount(2)}");
  if(!held.IsAlive||freed.IsAlive)throw new Exception("roots");
  if(RuntimeFeature.IsDynamicCodeSupported)
   foreach(var n in new[]{"Box","Capture"}){
    var method=typeof(Program).GetMethod(n,System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static)!;
    Console.WriteLine($"IL {n} {Convert.ToHexString(method.GetMethodBody()!.GetILAsByteArray()!)}");
   }
 }
}
