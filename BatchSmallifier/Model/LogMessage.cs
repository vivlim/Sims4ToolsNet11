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

    private readonly BehaviorSubject<bool> visible;

    public IObservable<bool> Visible => this.visible;

    public LogMessage(string msg)
    {
        this.message = new(msg);
        this.visible = new(true);
    }

    public void Update(string newMsg)
    {
        this.message.OnNext(newMsg);
    }

    public void SetVisibility(bool newValue)
    {
        this.visible.OnNext(newValue);
    }
}
