using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CsVelocityFlow.Application.Services;

namespace CsVelocityFlow.Application.ViewModels;

public class SampleRow
{
    public string Name { get; set; } = ""; 
    public string Role { get; set; } = "";
}


public partial class TableViewModel : ViewModelBase 
{
    private readonly IFileService _fileService;

    public TableViewModel(IFileService fileService)
    {
        _fileService = fileService;
    }

    public ObservableCollection<SampleRow> Items { get; } = [
        new() { Name = "Jan Kowalski", Role = "Administrator" },
        new() { Name = "Anna Nowak", Role = "Developer" },
        new() { Name = "Piotr Zieliński", Role = "Tester" }
    ];
    
    [RelayCommand]
    private async Task BrowseFiles()
    {
        var i = await _fileService.OpenCsvFileAsync();
    }
}