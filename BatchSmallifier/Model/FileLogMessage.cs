using ReactiveUI;
using ReactiveUI.Primitives;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reactive.Subjects;
using System.Text;
using System.Windows;

namespace BatchSmallifier.Model;

public class FileLogMessage : LogMessage
{
    public string Path { get; init; }

    private readonly BehaviorSubject<string> message;
    public IObservable<string> Message => this.message;

    public ReactiveCommand<RxVoid, RxVoid> ShowInExplorer { get; }

    public FileLogMessage(string msg, string path)
        : base(msg)
    {
        this.Path = path;

        this.ShowInExplorer = ReactiveCommand.Create(() =>
        {
            if (File.Exists(this.Path))
            {
                Process.Start("explorer.exe", $"/select, {this.Path}");
            }
            else
            {
                MessageBox.Show($"{this.Path} does not exist");
            }

        });
    }
}
