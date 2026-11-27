using BatchSmallifier.Model;
using BatchSmallifier.Processors;
using DynamicData;
using ReactiveUI;
using ReactiveUI.Binding;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Disposables;
using ReactiveUI.Primitives.Extensions;
using ReactiveUI.SourceGenerators;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BatchSmallifier.ViewModels;

public partial class MainWindowViewModel : ReactiveObject
{
    private readonly DisposableBag disposables = new();
    private readonly SourceCache<LogMessageViewModel, Guid> logMessages;
    private readonly IScheduler scheduler;
    private readonly DirectoryProcessor processor;

    public IObservableCache<LogMessageViewModel, Guid> LogMessageCache => this.logMessages;

    public ReadOnlyObservableCollection<LogMessageViewModel> LogMessages { get; private init; }

    public ObservableCollection<DimensionSelection> DimensionSelections { get; } = [
        new(4096,4096),
        new(2048,2048),
        new(1024,1024),
        ];

    [Reactive]
    public partial DimensionSelection? SelectedDimensions { get; set; }

    private IObservable<DimensionSelection?> selectedDimensionsObservable;


    public Interaction<RxVoid, string?> PickFile { get; } = new();
    public ReactiveCommand<RxVoid, RxVoid> Browse { get; }
    public MainWindowViewModel(IObservableCache<LogMessage, Guid> logMessages, DirectoryProcessor processor, IScheduler scheduler)
    {
        this.scheduler = scheduler;
        this.disposables.Add(System.ObservableExtensions.Subscribe(logMessages
            .Connect()
            .MergeChangeSets(processor.LogMessageCache.Connect())
            .FilterOnObservable(l => l.Visible)
            .ObserveOn(scheduler)
            .Transform(BuildViewModelFor) // wrap in vms
            .DisposeMany()
            .Bind(out ReadOnlyObservableCollection<LogMessageViewModel> collection)));
        this.LogMessages = collection;
        this.processor = processor;
        this.SelectedDimensions = this.DimensionSelections[0];

        this.Browse = ReactiveCommand.CreateFromTask(this.HandleBrowseAsync);
        this.disposables.Add(this.Browse);
        this.selectedDimensionsObservable = this.WhenChanged(vm => vm.SelectedDimensions);
    }

    private async Task HandleBrowseAsync()
    {
        // Trigger pickfile and wait for a path to come back
        var path = await PickFile.Handle(default);

        if (path is null)
            return;

        await this.ProcessTargetAsync(path);
    }

    private async Task ProcessTargetAsync(string path)
    {
        try
        {
            await this.processor.ScanDirectoryAsync(new System.IO.DirectoryInfo(path));
        }
        catch
        {
            // The processor is responsible for logging
        }
    }

    private LogMessageViewModel BuildViewModelFor(LogMessage lm)
    {
        return lm switch
        {
            FileLogMessage flm => new FileLogMessageViewModel(flm, this.scheduler),
            LogMessage l => new LogMessageViewModel(l, this.scheduler),
            _ => throw new InvalidOperationException()
        };
    }

}
