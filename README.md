# 원피스 캐릭터 도감

[GitHub 저장소 열기](https://github.com/hynsick/Gui26TermProjectOnepieceDb/tree/master)

원피스 캐릭터의 소속과 현상금을 목록에서 비교하고, 한 명을 선택해 사진과 상세 정보를 확인하는 Windows 데스크톱 프로그램입니다. 수업에서 배운 WPF 데이터 바인딩과 SQLite를 활용해 직접 등록한 캐릭터도 관리할 수 있도록 만들었습니다.

## 사용 방법

처음 실행하면 기본 캐릭터 37명이 표시됩니다.

1. **조회** — 목록에서 ‘몽키 D. 루피’를 클릭하면 캐릭터 이미지와 별명, 출신지, 악마의 열매, 첫 등장 에피소드 등의 정보를 볼 수 있습니다.
2. **추가** — ‘추가’를 누르고 이름과 소속을 입력합니다. 사진을 표시하려면 이미지 파일의 HTTP 또는 HTTPS 주소를 입력합니다.
3. **수정** — 목록에서 캐릭터를 선택하고 ‘수정’을 누릅니다. 현상금이나 설명을 변경한 뒤 저장하면 목록에 반영됩니다. 현상금은 비워 두거나 0 이상의 정수로 입력할 수 있습니다.
4. **삭제** — 선택한 캐릭터를 ‘삭제’ 버튼으로 지웁니다. 삭제한 기본 캐릭터는 다시 실행해도 자동으로 복원되지 않습니다.

## 실행 환경 및 설치

- Windows, .NET 10 SDK
- .NET 10과 WPF를 지원하는 Visual Studio

1. GitHub 저장소를 복제하거나 ZIP 파일을 내려받아 압축을 풉니다.
2. Visual Studio에서 `Gui26TermProjectOnepieceDb.slnx`를 엽니다.
3. NuGet 패키지 복원이 끝나면 **F5**를 눌러 실행합니다.

SQLite 데이터베이스 `onepiece.db`는 처음 실행할 때 작업 폴더에 자동으로 생성됩니다. 별도의 데이터베이스 서버는 필요하지 않습니다.

## 구현 구조

- **Model** · `OnePiece`에 캐릭터 ID, 이름, 현상금, 이미지 주소 등 한 명의 정보를 담습니다.
- **View** · `MainWindow`에서 목록과 상세 정보를 표시하고, `OnePieceDlg`에서 추가와 수정에 필요한 값을 입력받습니다.
- **ViewModel** · CommunityToolkit.Mvvm을 사용해 선택한 캐릭터와 버튼 명령을 관리합니다.
- **Repository** · `SqlOnePieceRepository`가 Microsoft.Data.Sqlite를 통해 캐릭터를 조회하고 변경 사항을 저장합니다.

### 캐릭터를 선택하면 이미지가 바뀌는 과정

DataGrid에서 행을 선택하면 선택한 캐릭터가 ViewModel의 `SelectedOP`에 연결됩니다. 상세 영역은 이 캐릭터의 `ImageUrl`을 읽어 사진을 표시합니다. SQLite에는 이미지 주소를 저장합니다.

## 이미지 출처

기본 캐릭터 이미지 주소는 [AniList 원피스 작품 페이지](https://anilist.co/anime/21/)와 AniList API에서 확인했습니다. 외부 이미지를 표시하려면 인터넷 연결이 필요하며, 제공처에서 주소를 변경하면 이미지가 표시되지 않을 수 있습니다.
