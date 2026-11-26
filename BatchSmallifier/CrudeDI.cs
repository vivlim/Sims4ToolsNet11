using BatchSmallifier.Model;
using BatchSmallifier.Processors;
using DynamicData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BatchSmallifier;

public class CrudeDI : IDependencies
{
    public static IDependencies Dependencies = new CrudeDI();

    public SourceCache<LogMessage, Guid> Messages { get; } = new(_ => Guid.NewGuid());

    public DirectoryProcessor DirectoryProcessor { get; } = new();

    private CrudeDI() { }
}

public interface IDependencies
{
    public SourceCache<LogMessage, Guid> Messages { get; }
    public DirectoryProcessor DirectoryProcessor { get; }

}
