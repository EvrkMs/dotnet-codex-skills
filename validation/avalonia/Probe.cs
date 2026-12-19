#:package Avalonia.Headless@12.2.2
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
AppBuilder.Configure<Application>().UseHeadless(new AvaloniaHeadlessPlatformOptions()).SetupWithoutStarting();
var label = new TextBlock { Text = "initial" };
var window = new Window { Content = label };
window.Show();
var rejected = Task.Run(() => {
    try { Dispatcher.UIThread.VerifyAccess(); return false; }
    catch (InvalidOperationException) { return true; }
}).GetAwaiter().GetResult();
Dispatcher.UIThread.Post(() => label.Text = "updated");
Dispatcher.UIThread.RunJobs();
if (!rejected || label.Text != "updated") throw new Exception("dispatcher");
window.Close();
Console.WriteLine("PASS headless window, worker rejected, UI updated");
