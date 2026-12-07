using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gui26TermProjectOnepieceDb.Model;
using Gui26TermProjectOnepieceDb.Repository;
using System;
using System.Collections.ObjectModel;

namespace Gui26TermProjectOnepieceDb;

public partial class OnePieceViewModel(
    IOnePieceRepository repository,
    Func<OnePiece?> showDialog
) : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<OnePiece> _onePiece =
        new(repository.GetAll());

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveCommand))]
    private OnePiece? _selectedOP;

    private void Reload()
    {
        OnePiece = new ObservableCollection<OnePiece>(repository.GetAll());
    }

    [RelayCommand]
    private void Add()
    {
        OnePiece? newOnePiece = showDialog();

        if (newOnePiece is null)
            return;

        repository.Add(newOnePiece);
        Reload();
    }

    private bool HasSelection() => SelectedOP is not null;

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Remove()
    {
        if (SelectedOP is not { } item)
            return;

        repository.Remove(item.Id);
        SelectedOP = null;
        Reload();
    }
}