using BatchSmallifier.Model;
using ReactiveUI;
using ReactiveUI.Binding;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Disposables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BatchSmallifier.ViewModels;

public class FileLogMessageViewModel : LogMessageViewModel
{
    private readonly FileLogMessage flm;

    public ReactiveCommand<RxVoid, RxVoid> ShowInExplorer => this.flm.ShowInExplorer; // probably this is in the wrong layer

    public FileLogMessageViewModel(FileLogMessage lm, IScheduler scheduler)
        : base(lm, scheduler)
    {
        this.flm = lm;
    }
}
