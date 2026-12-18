namespace Gui26TermProjectOnepieceDb.Model;

public sealed record OnePiece(
    int Id,
    string Name,
    string? Nickname,            // 별명
    string Affiliation,          // 소속
    string? Origin,              // 출신지
    string DevilFruit,           // 악마의 열매
    long? Bounty,                // 현상금
    string? FirstAppearanceArc, // 첫 등장 편
    string? Description,        // 캐릭터 설명
    string? ImageUrl             // 이미지 링크
)
{
    // 저장소 기본 이미지는 인터넷 연결 없이도 표시합니다.
    public string? ImageSource
    {
        get
        {
            const string prefix = "https://raw.githubusercontent.com/hynsick/Gui26TermProjectOnepieceDb/master/Images/";
            if (ImageUrl is null || !ImageUrl.StartsWith(prefix, StringComparison.Ordinal))
                return ImageUrl;

            string file = ImageUrl[prefix.Length..];
            if (file != System.IO.Path.GetFileName(file) || !file.EndsWith(".png", StringComparison.Ordinal))
                return ImageUrl;

            string local = System.IO.Path.Combine(AppContext.BaseDirectory, "Images", file);
            return System.IO.File.Exists(local) ? local : ImageUrl;
        }
    }
}