using System.Buffers;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;

internal static class Examples
{
    private sealed class Label
    {
        public string Name
        {
            get;
            set => field = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException(nameof(value))
                : value.Trim();
        } = "default";
    }

    public static async Task CheckAsync()
    {
        int checks = 0;
        void Check(bool success, string scenario)
        {
            if (!success) { throw new InvalidOperationException(scenario); }
            checks++;
        }

        Check(new Label { Name = " club " }.Name == "club", "field");
        Check(nameof(Dictionary<,>) == "Dictionary", "nameof");
        Dictionary<string, int>? map = null;
        int writes = 0;
        map?["read"] = ++writes;
        Check(writes == 0, "null-conditional assignment");
        map = new(StringComparer.OrdinalIgnoreCase) { ["Read"] = 0 };
        Check(!map.TryAdd("READ", 1) && map.TryGetValue("read", out int id) && id == 0, "duplicate key");
        Check(map.TryGetAlternateLookup<ReadOnlySpan<char>>(out var lookup)
            && lookup.ContainsKey("READ".AsSpan()), "alternate key");
        var roles = new HashSet<int> { 2, 4 };
        Check(roles.IsSupersetOf(Array.Empty<int>()) && !roles.Overlaps(Array.Empty<int>()), "empty set");
        int[] data = [1, 2, 2];
        Check(data.CountBy(x => x).ToDictionary()[2] == 2, "CountBy");
        Check(data.AggregateBy(x => x, 0, (a, x) => a + x).ToDictionary()[2] == 4, "AggregateBy");
        Check(data.LeftJoin(new[] { "2" }, x => x, int.Parse, (_, s) => s).First() is null, "LeftJoin");
        Check(data.Zip(new[] { 1 }).Count() == 1, "Zip");
        int[] copy = data[1..];
        data[1] = 3;
        Check(copy[0] == 2 && data.AsSpan()[1] == 3, "ownership");
        Check("id:0".AsSpan().IndexOfAny(SearchValues.Create(":;")) == 2, "SearchValues");
        Check("a\u0301".Length == 2 && new StringInfo("a\u0301").LengthInTextElements == 1, "Unicode");
        Check(Encoding.UTF8.GetByteCount("ё") == 2, "UTF-8");
        Check(!int.TryParse("+12", NumberStyles.None, CultureInfo.InvariantCulture, out _), "NumberStyles");
        Check(ISOWeek.GetYear(new DateOnly(2021, 1, 1)) == 2020, "ISO week");
        bool rejected = false;
        try { JsonSerializer.Deserialize<Dictionary<string, int>>("""{"k":1,"k":2}""", JsonSerializerOptions.Strict); }
        catch (JsonException) { rejected = true; }
        Check(rejected, "duplicate JSON property");
        var queue = Channel.CreateBounded<int>(1);
        Check(queue.Writer.TryWrite(1) && !queue.Writer.TryWrite(2), "backpressure");
        queue.Writer.Complete();
        Check(await queue.Reader.ReadAsync() == 1 && !await queue.Reader.WaitToReadAsync(), "channel completion");
        var source = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        bool canceled = false;
        try { await source.Task.WaitAsync(cts.Token); }
        catch (OperationCanceledException) { canceled = true; }
        Check(canceled && source.TrySetResult(42) && await source.Task == 42, "wait cancellation");
        Console.WriteLine($"{checks} checks passed");
    }
}
