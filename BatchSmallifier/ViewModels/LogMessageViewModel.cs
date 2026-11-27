using BatchSmallifier.Model;
using ReactiveUI;
using ReactiveUI.Binding;
using ReactiveUI.Primitives.Disposables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BatchSmallifier.ViewModels;

public class LogMessageViewModel : ReactiveObject, IDisposable
{
    protected readonly DisposableBag disposables = new();
    private readonly ObservableAsPropertyHelper<string> message;
    private readonly LogMessage model;
    public string Message => this.message.Value;
    public LogMessageViewModel(LogMessage lm, IScheduler scheduler)
    {
        this.model = lm;
        this.message = this.model.Message
            .ObserveOn(scheduler)
            .ToProperty(this, x => x.Message);
        this.disposables.Add(this.message);
    }

    public void Dispose()
    {
        this.disposables.Dispose();
    }
}
