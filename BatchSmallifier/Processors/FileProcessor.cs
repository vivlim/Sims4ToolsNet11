using BatchSmallifier.Model;
using DynamicData;
using Microsoft.Extensions.FileSystemGlobbing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace BatchSmallifier.Processors;

public class FileProcessor : UnitProcessor
{
    private string filePath;
    public FileProcessor(string filePath)
    {
        this.LogMessageCache = this.logMessages;
        this.filePath = filePath;
    }
    public override string UnitName => this.filePath;

    public void Process(CancellationToken cancellationToken)
    {

        this.logMessages.AddOrUpdate(new LogMessage($"hi i'm {this.filePath}"));
    }
}
