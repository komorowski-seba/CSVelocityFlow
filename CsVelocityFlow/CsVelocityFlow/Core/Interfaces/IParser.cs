using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;

namespace CsVelocityFlow.Core.Interfaces;

public interface IParser
{
    Task OpenAndProcessAsync(IReadOnlyList<IStorageFile> files);
}