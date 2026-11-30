using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CsVelocityFlow.Application.Services;

namespace CsVelocityFlow.Application.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] private ViewModelBase? _currentView;
    [ObservableProperty] private bool _isMenuOpen;
    private readonly TableViewModel _tableViewModel;
    private readonly CheckboxViewModel _checkboxViewModel;
    private readonly IFileService _fileService;

    public MainViewModel(Lazy<TableViewModel> tableViewModel, Lazy<CheckboxViewModel> checkboxViewModel, IFileService fileService)
    {
        _tableViewModel = tableViewModel.Value;
        _checkboxViewModel = checkboxViewModel.Value;
        _fileService = fileService;
        ShowTableView();
    }    
    
    [RelayCommand]
    private async Task ShowTableView()
    {
        var i = await _fileService.OpenCsvFileAsync();
        CurrentView = _tableViewModel;
    }

    [RelayCommand]
    private void ShowCheckboxView()
    {
        CurrentView = _checkboxViewModel;
    }
}