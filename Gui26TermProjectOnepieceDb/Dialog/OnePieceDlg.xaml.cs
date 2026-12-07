using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows;

namespace Gui26TermProjectOnepieceDb;

public partial class OnePieceDlg : Window
{
    public OnePieceDlg(OnePieceDialogViewModel viewModel)
    {
        InitializeComponent();

        DataContext = viewModel;
        viewModel.CloseRequested += OnCloseRequested;
        Closed += (_, _) => viewModel.CloseRequested -= OnCloseRequested;
    }

    private void OnCloseRequested(bool accepted) => DialogResult = accepted;
}
