using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace CsVelocityFlow.Application.Services;

public interface IFileService
{
    Task<IStorageFile?> OpenCsvFileAsync();
}

public class FileService : IFileService
{
    private readonly Visual _target;

    public FileService(Visual target)
    {
        _target = target;
    }

    public async Task<IStorageFile?> OpenCsvFileAsync()
    {
        var topLevel = TopLevel.GetTopLevel(_target);
        if (topLevel is null) return null;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Wybierz plik CSV",
            AllowMultiple = false
        });

        return files.FirstOrDefault();
    }
}