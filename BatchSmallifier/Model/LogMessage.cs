using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Subjects;
using System.Text;
using System.Threading.Tasks;

namespace BatchSmallifier.Model;

public class LogMessage : ReactiveObject
{
    private readonly BehaviorSubject<string> message;
    public IObservable<string> Message => this.message;

    public LogMessage(string msg)
    {
        this.message = new(msg);
    }
}
