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
);