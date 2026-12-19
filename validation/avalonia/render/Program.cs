using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Threading;
using Avalonia.Themes.Fluent;
using Avalonia.VisualTree;
using Avalonia.LogicalTree;
using Avalonia.Media.Imaging;
using Avalonia.Automation;
using SkiaSharp;
using System.Diagnostics;
class Session(Func<CancellationToken,Task<string>> load):IDisposable {
 readonly CancellationTokenSource stop=new();
 public Task<string> Start()=>load(stop.Token);
 public void Dispose(){stop.Cancel();stop.Dispose();}
}
class App:Application {
 public static void Main(string[] args)=>AppBuilder.Configure<App>().UsePlatformDetect()
 .With(new X11PlatformOptions{RenderingMode=new[]{X11RenderingMode.Software}})
 .StartWithClassicDesktopLifetime(args);
 public override void Initialize()=>Styles.Add(new FluentTheme());
 static void Memory(string name){
  GC.Collect();GC.WaitForPendingFinalizers();GC.Collect();
  Console.WriteLine($"{name} heap={GC.GetTotalMemory(false)} rss={Environment.WorkingSet}");
 }
 static void Buffers(){
  Memory("before");
  var bitmaps=new List<SKBitmap>();
  try{
   for(int i=0;i<16;i++){
    var b=new SKBitmap(1024,1024,SKColorType.Bgra8888,SKAlphaType.Premul);
    bitmaps.Add(b);b.Erase(SKColors.Red);
    if(b.GetPixel(512,512)!=SKColors.Red)throw new Exception("pixels");
   }
   Console.WriteLine($"pixelBytes={bitmaps.Sum(b=>(long)b.RowBytes*b.Height)}");
   Memory("held");
  }finally{foreach(var b in bitmaps)b.Dispose();}
  Memory("disposed");
 }
 public override void OnFrameworkInitializationCompleted(){
  if(ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime host)throw new Exception("lifetime");
  var button=new Button{Content="Save"};
  var w=new Window{Width=320,Height=180,Content=button};
  host.MainWindow=w;
  w.Opened+=(_,_)=>Dispatcher.UIThread.Post(async ()=>{
   w.UpdateLayout();
   Console.WriteLine($"trees {w.GetLogicalDescendants().Count()} {w.GetVisualDescendants().Count()}");
   AutomationProperties.SetName(button,"Save");
   if(!button.Focus()||AutomationProperties.GetName(button)!="Save")throw new Exception("focus");
   for(int i=0;i<5;i++){
    var t=Stopwatch.StartNew();
    button.Content="Save "+i;
    button.InvalidateMeasure();w.UpdateLayout();
    var layout=t.Elapsed.TotalMilliseconds;t.Restart();
    using var image=new RenderTargetBitmap(new PixelSize(320,180));
    image.Render(w);
    using var stream=new MemoryStream();image.Save(stream,PngBitmapEncoderOptions.Default);
    Console.WriteLine($"layout={layout:F3} renderAndEncode={t.Elapsed.TotalMilliseconds:F3} png={stream.Length}");
   }
   var gate=new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
   var a=new Session(ct=>gate.Task);
   using var b=new Session(ct=>Task.FromResult("B"));
   int generation=1;
   async Task Apply(Session s,int ticket){
    var value=await s.Start().ConfigureAwait(false);
    await Dispatcher.UIThread.InvokeAsync(()=>{if(ticket==generation)button.Content=value;});
   }
   var old=Apply(a,generation);a.Dispose();
   await Apply(b,++generation);gate.SetResult("A");await old;
   if(!Equals(button.Content,"B"))throw new Exception("late response");
   Console.WriteLine("PASS late completion ignored");
   Buffers();w.Close();
  },DispatcherPriority.Background);
  base.OnFrameworkInitializationCompleted();
 }
}
