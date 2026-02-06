using AvaloniaApplication2.Models;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AvaloniaApplication2.ViewModels;

internal partial class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<ItemSummaryViewModel> Items { get; } = [];
    public ObservableCollection<ItemSummaryViewModel> OtherItems { get; } = [];

    public MainWindowViewModel()
    {
        Items.Add(new ItemSummaryViewModel(new EntityBase { Id = 1, Name = "Item 1" }));
        Items.Add(new ItemSummaryViewModel(new EntityBase { Id = 2, Name = "Item 2" }));

        OtherItems.Add(new ItemSummaryViewModel(new EntityBase { Id = 3, Name = "Other Item 1" }));
        OtherItems.Add(new ItemSummaryViewModel(new EntityBase { Id = 4, Name = "Other Item 2" }));
    }

    [RelayCommand]
    private void Button()
    {

    }
}


