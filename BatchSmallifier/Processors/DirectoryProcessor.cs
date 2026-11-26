using BatchSmallifier.Model;
using BatchSmallifier.ViewModels;
using DynamicData;
using Microsoft.Extensions.FileSystemGlobbing;
using Microsoft.Extensions.FileSystemGlobbing.Abstractions;
using ReactiveUI.Primitives.Disposables;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reactive.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BatchSmallifier.Processors;

public class DirectoryProcessor : UnitProcessor
{
    private DisposableBag disposables = new();
    private SourceCache<UnitProcessor, string> Units = new(u => u.UnitName);

    private Matcher matcher;

    public override string UnitName => nameof(DirectoryProcessor); // Assumed to be a singleton .. the cardinality of this and unit processor is weird, they are not really the same kinda thing. but for now.. meh!

    public DirectoryProcessor()
    {
        this.LogMessageCache = this.Units
            .Connect()
            .MergeManyChangeSets(u => u.LogMessageCache.Connect())
            .MergeChangeSets(this.logMessages.Connect())
            .AsObservableCache();
        this.disposables.Add(this.LogMessageCache);

        this.matcher = new();
        this.matcher.AddInclude("**/*.package");
    }

    public async Task ScanDirectoryAsync(DirectoryInfo dir)
    {
        var start = DateTime.Now;
        var l = new LogMessage($"Scanning directory {dir}...");
        this.logMessages.AddOrUpdate(l);
        using var cts = new CancellationTokenSource();
        var ct = cts.Token;
        _ = Task.Run(async () =>
        {
            string[] dots = [".", "..", "..."]; // yum
            int i = 0;
            while (!ct.IsCancellationRequested)
            {
                l.Update($"Scanning directory {dir}{dots[i++ % 3]} (elapsed: {(DateTime.Now - start).TotalSeconds} secs)");
                await Task.Delay(TimeSpan.FromMilliseconds(333), ct);
            }
        });
        try
        {
            // we're gonna block a threadpool thread waiting for the parallel foreach, rather than potentially the ui thread
            await Task.Run(() => this.ScanDirectoryAsyncImpl(dir));
            cts.Cancel();
            l.Update($"Finished scanning {dir} in {(DateTime.Now - start).TotalSeconds} secs");
        }
        catch (Exception ex)
        {
            cts.Cancel();
            l.Update($"Exception caught in ScanDirectoryAsync({dir}): {ex}{Environment.NewLine}Duration: {(DateTime.Now - start).TotalSeconds} secs");
        }
        finally
        {
            cts.Cancel(); // ... just... make sure.... i guess
        }
    }

    private async Task ScanDirectoryAsyncImpl(DirectoryInfo dir)
    {
        var matches = this.matcher.Execute(new DirectoryInfoWrapper(dir));
        if (!matches.HasMatches)
        {
            this.logMessages.AddOrUpdate(new LogMessage($"No matches in {dir}"));
            return;
        }


        int processed = 0;
        int total = matches.Files.Count();
        var l = new LogMessage($"Processing {total} packages");
        this.logMessages.AddOrUpdate(l);

        using var scts = new CancellationTokenSource();
        var sct = scts.Token;
        // refactor this thingus. using it twice already
        _ = Task.Run(async () =>
        {
            string[] dots = [".", "..", "..."]; // yum
            int i = 0;
            while (!sct.IsCancellationRequested)
            {
                l.Update($"Processed {processed}/{total} packages {dots[i++ % 3]}");
                await Task.Delay(TimeSpan.FromMilliseconds(333), sct);
            }
        });

        var newUnits = matches.Files.Select(f => new FileProcessor(Path.Combine(dir.FullName, f.Path))).ToList();
        // Update the set of units which will also get all their logs hooked up.
        this.Units.AddOrUpdate(newUnits);

        using CancellationTokenSource cts = new();
        var ct = cts.Token;

        var par = Parallel.ForEach(newUnits, new ParallelOptions
        {
            MaxDegreeOfParallelism = Environment.ProcessorCount
        }, f => {
            f.Process(ct);
            Interlocked.Increment(ref processed);
            });

        l.Update($"Processed {total} packages (failures not counted currently tho. ymmv)");
    }
}
