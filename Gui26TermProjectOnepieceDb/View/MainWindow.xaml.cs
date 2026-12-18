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
        e.Handled = true;
        if (sender is System.Windows.Controls.Image image &&
            image.DataContext is OnePiece character &&
            character.ImageUrl == "https://s4.anilist.co/file/anilistcdn/character/large/b40-MNypXsxSRb1R.png" &&
            image.Source is not System.Windows.Media.Imaging.BitmapImage { UriSource.IsFile: true })
        {
            string path = System.IO.Path.Combine(AppContext.BaseDirectory, "Images", "luffy.png");
            if (System.IO.File.Exists(path))
                image.SetCurrentValue(System.Windows.Controls.Image.SourceProperty,
                    new System.Windows.Media.Imaging.BitmapImage(new Uri(path)));
        }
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
