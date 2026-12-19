using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Avalonia.Themes.Fluent;
using Avalonia.VisualTree;
using System.Diagnostics;
class App:Application {
 public static void Main(string[] args)=>AppBuilder.Configure<App>().UsePlatformDetect().StartWithClassicDesktopLifetime(args);
 public override void Initialize()=>Styles.Add(new FluentTheme());
 public override void OnFrameworkInitializationCompleted(){
  if(ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime host) throw new InvalidOperationException("desktop lifetime required");
  var list=new ListBox{ItemsSource=Enumerable.Range(0,10000).Select(x=>x.ToString()).ToArray()};
  var w=new Window{Width=400,Height=350,Content=list};
  host.MainWindow=w;
  w.Opened+=(_,_)=>Dispatcher.UIThread.Post(()=>{
   w.UpdateLayout();
   int visible=list.GetVisualDescendants().OfType<ListBoxItem>().Count();
   Console.WriteLine($"readyMs {(DateTime.UtcNow-Process.GetCurrentProcess().StartTime.ToUniversalTime()).TotalMilliseconds:F1}");
   Console.WriteLine($"window {visible} rss {Environment.WorkingSet}");
   if(visible<1||visible>=10000)throw new Exception("virtualization");
   list.ScrollIntoView(9999);
   w.UpdateLayout();
   Console.WriteLine($"last {list.ContainerFromIndex(9999)!=null}");
   w.Close();
  },DispatcherPriority.Background);
  base.OnFrameworkInitializationCompleted();
 }
}
