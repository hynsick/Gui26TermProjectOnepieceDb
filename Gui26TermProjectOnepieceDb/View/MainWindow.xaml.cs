using System.Windows;
using Gui26TermProjectOnepieceDb.Model;
using Gui26TermProjectOnepieceDb.Repository;

namespace Gui26TermProjectOnepieceDb;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        IOnePieceRepository repository = new SqlOnePieceRepository();
        DataContext = new OnePieceViewModel(repository, ShowOnePieceDialog);
    }
        private void CharacterImageFailed(object sender, ExceptionRoutedEventArgs e)
    {
        MessageBox.Show(e.ErrorException.GetBaseException().Message, "이미지 로딩 오류");
    }
    

    private OnePiece? ShowOnePieceDialog(OnePiece? existing)
    {
        var dialogViewModel = new OnePieceDialogViewModel(existing);
        var dialog = new OnePieceDlg(dialogViewModel)
        {
            Owner = this
        };

        return dialog.ShowDialog() == true ? dialogViewModel.Result : null;
    }
}