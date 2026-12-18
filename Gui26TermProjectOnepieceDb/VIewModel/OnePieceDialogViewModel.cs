using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gui26TermProjectOnepieceDb.Model;
using System;
using System.Globalization;
using System.Xml.Linq;

namespace Gui26TermProjectOnepieceDb;

public partial class OnePieceDialogViewModel : ObservableObject
{
    public string[] AppearanceArcs { get; } =
    [
        "이스트 블루", "알라바스타", "하늘섬",
        "워터 세븐·에니에스 로비", "스릴러 바크", "정상전쟁"
    ];
    public string[] Affiliations { get; } =
[
    "해적",
    "왕하 칠무해",
    "해군",
    "혁명군",
    "CP9",
    "임펠 다운",
    "바로크 워크스",
    "알라바스타 왕국",
    "하늘섬",
    "갈레라 컴퍼니",
    "기타"
];

    public OnePiece? Result { get; private set; }
    public event Action<bool>? CloseRequested;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OkCommand))]
    private string _name = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OkCommand))]
    private string _affiliation = "";

    [ObservableProperty] private string? _nickname;
    [ObservableProperty] private string? _origin;
    [ObservableProperty] private string _devilFruit = "없음";
    [ObservableProperty] private string? _bountyText;
    [ObservableProperty] private string? _firstAppearanceArc;
    [ObservableProperty] private string? _imageUrl;
    [ObservableProperty] private string? _description;
    [ObservableProperty] private string _errorMessage = "";
    
    public string ConfirmText { get; }
    public string DialogTitle => $"캐릭터 {ConfirmText}";

    private bool CanOk() =>
        !string.IsNullOrWhiteSpace(Name) &&
        !string.IsNullOrWhiteSpace(Affiliation);

    [RelayCommand(CanExecute = nameof(CanOk))]
    private void Ok()
    {
        ErrorMessage = "";
        long? bounty = null;

        if (!string.IsNullOrWhiteSpace(BountyText))
        {
            const NumberStyles style = NumberStyles.Integer | NumberStyles.AllowThousands;

            if (!long.TryParse(BountyText, style, CultureInfo.InvariantCulture, out long amount)
                || amount < 0)
            {
                ErrorMessage = "현상금은 0 이상의 정수로 입력해 주세요.";
                return;
            }

            bounty = amount;
        }

        string? imageUrl = TrimOrNull(ImageUrl);

        if (imageUrl is not null &&
            (!Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri) ||
             (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)))
        {
            ErrorMessage = "이미지 URL은 http:// 또는 https://로 시작하는 주소를 입력해 주세요.";
            return;
        }

        Result = new OnePiece(
            Id: _id,
            Name: Name.Trim(),
            Nickname: TrimOrNull(Nickname),
            Affiliation: Affiliation.Trim(),
            Origin: TrimOrNull(Origin),
            DevilFruit: TrimOrNull(DevilFruit) ?? "없음",
            Bounty: bounty,
            FirstAppearanceArc: FirstAppearanceArc,
            Description: TrimOrNull(Description),
            ImageUrl: imageUrl
        );

        CloseRequested?.Invoke(true);
    }

    [RelayCommand]
    private void Cancel() => CloseRequested?.Invoke(false);

    private static string? TrimOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private readonly int _id;

    public OnePieceDialogViewModel(OnePiece? existing = null)
    {
        ConfirmText = existing is null ? "추가" : "수정";
        if (existing is null)
            return;

        _id = existing.Id;
        Name = existing.Name;
        Nickname = existing.Nickname;
        Affiliation = existing.Affiliation;
        Origin = existing.Origin;
        DevilFruit = existing.DevilFruit;
        BountyText = existing.Bounty?.ToString(CultureInfo.InvariantCulture);
        FirstAppearanceArc = existing.FirstAppearanceArc;
        Description = existing.Description;
        ImageUrl = existing.ImageUrl;

        if (!Affiliations.Contains(existing.Affiliation))
            Affiliations = [.. Affiliations, existing.Affiliation];

        if (existing.FirstAppearanceArc is { } arc && !AppearanceArcs.Contains(arc))
            AppearanceArcs = [.. AppearanceArcs, arc];
    }
}