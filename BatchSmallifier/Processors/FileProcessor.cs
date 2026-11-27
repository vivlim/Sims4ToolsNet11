using BatchSmallifier.Model;
using DynamicData;
using Microsoft.Extensions.FileSystemGlobbing;
using s4pi.ImageResource;
using s4pi.WrapperDealer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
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
        this.filePath = Path.GetFullPath(filePath);
    }
    public override string UnitName => this.filePath;

    private const uint TextureTypeDds = 0x00B2D882;
    public void Process(CancellationToken cancellationToken)
    {

        var l = this.Log($"Discovered {this.filePath}");
        int foundCount = 0;
        try
        {
            using var package = s4pi.Package.Package.OpenPackage(1, this.filePath, readwrite: false);

            foreach (var res in package.GetResourceList)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (res.IsDeleted || res.ResourceType != TextureTypeDds)
                {
                    continue;
                }

                try
                {
                    var resource = WrapperDealer.GetResource(1, package, res);

                    if (resource is DSTResource dst)
                    {
                        if (dst.Width > 2048 || dst.Height > 2048)
                        {
                            this.Log($"{this.filePath}: {res.Instance:X16}: {dst.Width}x{dst.Height}");
                            foundCount += 1;
                        }
                    }
                }
                catch (TargetInvocationException e)
                {
                    if (e.InnerException is InvalidDataException)
                    {
                        // parse failure again
                        continue;
                    }
                    throw;
                }
                catch (InvalidDataException)
                {
                    // for now just... ignore and move on if we can't parse one. But maybe i should log these
                    continue;

                }
            }
        }
        catch (Exception ex)
        {
            this.Log($"Exception in {this.filePath}: {ex}");

        }

        if (foundCount > 0)
        {
            l.Update($"{this.filePath} has {foundCount} large textures");
        }
        else
        {
            l.Update($"{this.filePath} has no large textures?");
            l.SetVisibility(false); // Hide it!
        }
    }

    /// <summary>
    /// Adds the message to the log and returns it.
    /// </summary>
    /// <returns>The created log message.</returns>
    private LogMessage Log(string msg)
    {
        var m = new FileLogMessage(msg, this.filePath);
        this.logMessages.AddOrUpdate(m);
        return m;
    }
}
