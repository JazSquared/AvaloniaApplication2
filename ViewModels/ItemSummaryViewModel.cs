using AvaloniaApplication2.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AvaloniaApplication2.ViewModels;

internal partial class ItemSummaryViewModel : ViewModelBase
{
    public int Id { get; }

    [ObservableProperty] private string _name;

    public ItemSummaryViewModel(EntityBase item)
    {
        Id = item.Id;
        Name = item.Name;
    }
}