using BatchSmallifier.Model;
using BatchSmallifier.ViewModels;
using DynamicData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BatchSmallifier.Processors
{
    public abstract class UnitProcessor
    {
        public abstract string UnitName { get; }

        protected SourceCache<LogMessage, Guid> logMessages = new(_ => Guid.NewGuid());

        public IObservableCache<LogMessage, Guid> LogMessageCache { get; init; }
    }
}
