using System;
using System.Collections.Generic;
using Gui26TermProjectOnepieceDb.Model;
using Microsoft.Data.Sqlite;

namespace Gui26TermProjectOnepieceDb.Repository;

public sealed class SqlOnePieceRepository : IOnePieceRepository
{
    private const string CreateTable = """
        CREATE TABLE IF NOT EXISTS OnePieces (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            Nickname TEXT,
            Affiliation TEXT NOT NULL,
            Origin TEXT,
            DevilFruit TEXT NOT NULL,
            Bounty INTEGER,
            FirstAppearanceArc TEXT,
            Description TEXT,
            ImageUrl TEXT
        );
        """;
    private const string SeedCharacters = """
        CREATE TABLE IF NOT EXISTS OnePieceSeedHistory (Version INTEGER PRIMARY KEY);
        WITH Seed(Name, Nickname, Affiliation, Origin, DevilFruit, Bounty, FirstAppearanceArc, Description, ImageUrl) AS (
          VALUES
        ('몽키 D. 루피', '밀짚모자', '밀짚모자 해적단', '이스트 블루', '고무고무 열매', 300000000, '이스트 블루', '해적왕을 꿈꾸는 선장으로, 에이스를 구하기 위해 마린포드에 뛰어든다.', 'https://s4.anilist.co/file/anilistcdn/character/large/b40-MNypXsxSRb1R.png'),
        ('롤로노아 조로', '해적 사냥꾼', '밀짚모자 해적단', '이스트 블루', '없음', 120000000, '이스트 블루', '세계 최고의 검객을 목표로 삼는 삼도류 검사.', 'https://s4.anilist.co/file/anilistcdn/character/large/b62-S7oAeA9WInjV.png'),
        ('나미', '도둑고양이', '밀짚모자 해적단', '이스트 블루', '없음', 16000000, '이스트 블루', '세계 지도를 그리는 꿈을 가진 항해사.', 'https://s4.anilist.co/file/anilistcdn/character/large/b723-vp5hPptgnNEC.png'),
        ('우솝', '저격왕', '밀짚모자 해적단', '이스트 블루', '없음', 30000000, '이스트 블루', '용감한 바다의 전사가 되기를 꿈꾸는 저격수.', 'https://s4.anilist.co/file/anilistcdn/character/large/b724-GFGgI9AJQkfy.jpg'),
        ('상디', '검은 다리', '밀짚모자 해적단', '노스 블루', '없음', 77000000, '이스트 블루', '올 블루를 찾는 요리사로 발차기를 주로 쓴다.', 'https://s4.anilist.co/file/anilistcdn/character/large/b305-6lisPmHtCnLT.png'),
        ('토니토니 쵸파', '솜사탕을 좋아하는 쵸파', '밀짚모자 해적단', '드럼 왕국', '사람사람 열매', 50, '알라바스타', '사람의 말을 할 수 있는 순록이자 선의.', 'https://s4.anilist.co/file/anilistcdn/character/large/b309-H64NhbJ2ywIQ.jpg'),
        ('니코 로빈', '악마의 아이', '밀짚모자 해적단', '오하라', '꽃꽃 열매', 80000000, '알라바스타', '포네그리프를 해독하는 고고학자.', 'https://s4.anilist.co/file/anilistcdn/character/large/b61-ywXUyyocEEqt.png'),
        ('프랑키', '사이보그', '밀짚모자 해적단', NULL, '없음', 44000000, '워터 세븐·에니에스 로비', '사우전드 써니호를 만든 조선공.', 'https://s4.anilist.co/file/anilistcdn/character/large/n64-ChX6ZzHHjXqA.png'),
        ('브룩', '콧노래', '밀짚모자 해적단', '웨스트 블루', '부활부활 열매', 33000000, '스릴러 바크', '라분과 다시 만나기로 약속한 음악가.', 'https://s4.anilist.co/file/anilistcdn/character/large/b5627-av8oD3zhKvDl.png'),
        ('샹크스', '빨간 머리', '빨간 머리 해적단', NULL, '없음', NULL, '이스트 블루', '어린 루피에게 밀짚모자를 맡긴 해적.', 'https://s4.anilist.co/file/anilistcdn/character/large/b727-wUJx7M1z5xON.png'),
        ('버기', '광대', '버기 해적단', NULL, '동강동강 열매', 15000000, '이스트 블루', '몸을 여러 조각으로 나눌 수 있는 해적.', 'https://s4.anilist.co/file/anilistcdn/character/large/n725-g04AaiaK5f9B.png'),
        ('쥬라큘 미호크', '매의 눈', '왕하 칠무해', NULL, '없음', NULL, '이스트 블루', '조로가 넘어서고자 하는 세계 최고의 검객.', 'https://s4.anilist.co/file/anilistcdn/character/large/n2064-OpnF4nLi6bvL.png'),
        ('아론', '톱날', '아론 해적단', NULL, '없음', 20000000, '이스트 블루', '코코야시 마을을 지배한 어인 해적.', 'https://s4.anilist.co/file/anilistcdn/character/large/b4887-hMOqSSpR5jFc.jpg'),
        ('코비', NULL, '해군', NULL, '없음', NULL, '이스트 블루', '루피와 만난 뒤 해군에 들어간 소년.', 'https://s4.anilist.co/file/anilistcdn/character/large/b12361-H0SmgKxZ9T61.png'),
        ('네펠타리 비비', NULL, '알라바스타 왕국', '알라바스타', '미공개', NULL, '알라바스타', '나라를 지키기 위해 밀짚모자 해적단과 함께 여행한 공주.', 'https://s4.anilist.co/file/anilistcdn/character/large/b726-DqAIpscMuYYx.png'),
        ('크로커다일', 'Mr. 0', '바로크 워크스', NULL, '모래모래 열매', 81000000, '알라바스타', '알라바스타에서 바로크 워크스를 이끈 인물.', 'https://s4.anilist.co/file/anilistcdn/character/large/b2749-e8ebEBN1SlS2.png'),
        ('포트거스 D. 에이스', '불주먹', '흰수염 해적단', NULL, '이글이글 열매', NULL, '알라바스타', '루피의 의형이자 흰수염 해적단 2번대 대장.', 'https://s4.anilist.co/file/anilistcdn/character/large/b2072-Lc6jEdsueJUK.jpg'),
        ('에넬', '신', '하늘섬', NULL, '번개번개 열매', NULL, '하늘섬', '번개의 힘을 사용해 스카이피아를 지배했다.', 'https://s4.anilist.co/file/anilistcdn/character/large/b1541-6c8RouunoL88.jpg'),
        ('로브 루치', NULL, 'CP9', NULL, '고양이고양이 열매 모델 표범', NULL, '워터 세븐·에니에스 로비', '워터 세븐에서 신분을 숨긴 세계정부 요원.', 'https://s4.anilist.co/file/anilistcdn/character/large/b5677-ZrZunVe7Kq5P.png'),
        ('아이스버그', NULL, '갈레라 컴퍼니', '워터 세븐', '없음', NULL, '워터 세븐·에니에스 로비', '워터 세븐의 시장이자 조선공.', 'https://s4.anilist.co/file/anilistcdn/character/large/b5750-Li0UhhHyfGtL.jpg'),
        ('겟코 모리아', NULL, '왕하 칠무해', NULL, '그림자그림자 열매', 320000000, '스릴러 바크', '스릴러 바크에서 빼앗은 그림자로 좀비를 움직인다.', 'https://s4.anilist.co/file/anilistcdn/character/large/b7454-WN77wNFvGtp8.png'),
        ('페로나', '고스트 프린세스', '스릴러 바크 해적단', NULL, '홀로홀로 열매', NULL, '스릴러 바크', '유령을 만들어 상대의 전의를 꺾는다.', 'https://s4.anilist.co/file/anilistcdn/character/large/b7467-0xxnaxQGfhkY.jpg'),
        ('보아 행콕', '해적 여제', '구사 해적단', NULL, '매료매료 열매', 80000000, '정상전쟁', '아마존 릴리의 여제로 루피의 임펠 다운 잠입을 돕는다.', 'https://s4.anilist.co/file/anilistcdn/character/large/b16342-kVOF6V5Q94go.png'),
        ('징베', '바다의 협객', '태양 해적단', NULL, '없음', NULL, '정상전쟁', '어인 공수도를 쓰며 정상전쟁에서 루피를 돕는다.', 'https://s4.anilist.co/file/anilistcdn/character/large/b18938-yZANEfjsVhW4.png'),
        ('트라팔가 로', NULL, '하트 해적단', '노스 블루', '수술수술 열매', 200000000, '정상전쟁', '샤본디 제도에 모인 신인 해적 중 한 명이다.', 'https://s4.anilist.co/file/anilistcdn/character/large/b13767-U604OJN9dxCn.jpg'),
        ('유스타스 키드', '캡틴', '키드 해적단', '사우스 블루', '미공개', NULL, '정상전쟁', '샤본디 제도에서 루피와 마주친 신인 해적 선장.', 'https://s4.anilist.co/file/anilistcdn/character/large/b14989-uykLqnBTdAc2.jpg'),
        ('실버즈 레일리', '명왕', '로저 해적단 출신', NULL, '없음', NULL, '이스트 블루', '로저 해적단의 부선장이었던 인물로 샤본디 제도에서 루피 일행과 만난다.', 'https://s4.anilist.co/file/anilistcdn/character/large/b17142-OXOpztWZIE2A.png'),
        ('마젤란', NULL, '임펠 다운', NULL, '독독 열매', NULL, '정상전쟁', '침입자들을 막는 임펠 다운의 서장.', 'https://s4.anilist.co/file/anilistcdn/character/large/b22618-ki6mxLc2f9Tm.png'),
        ('엠포리오 이반코프', '기적의 인물', '혁명군', NULL, '호르호르 열매', NULL, '정상전쟁', '임펠 다운에서 루피를 치료하고 탈옥을 돕는다.', 'https://s4.anilist.co/file/anilistcdn/character/large/22646.jpg'),
        ('에드워드 뉴게이트', '흰수염', '흰수염 해적단', NULL, '흔들흔들 열매', NULL, '알라바스타', '에이스를 구하기 위해 마린포드에 군을 이끌고 온 선장.', 'https://s4.anilist.co/file/anilistcdn/character/large/b2751-NnzW0N2vCTjX.jpg'),
        ('마르코', '불사조', '흰수염 해적단', NULL, '새새 열매 모델 불사조', NULL, '알라바스타', '회복 능력을 가진 흰수염 해적단 1번대 대장.', 'https://s4.anilist.co/file/anilistcdn/character/large/b9323-tGArly93xBZv.png'),
        ('마셜 D. 티치', '검은수염', '검은수염 해적단', NULL, '어둠어둠 열매', NULL, '알라바스타', '자신의 해적단을 이끌고 정상전쟁에 나타난다.', 'https://s4.anilist.co/file/anilistcdn/character/large/b3331-7ZJDc4BNv9Yp.jpg'),
        ('몽키 D. 가프', '해군의 영웅', '해군', '이스트 블루', '없음', NULL, '이스트 블루', '루피의 할아버지로 정상전쟁에서 해군으로 참전한다.', 'https://s4.anilist.co/file/anilistcdn/character/large/b8064-dPltKaZ8RAsj.jpg'),
        ('센고쿠', '부처님', '해군', NULL, '사람사람 열매 모델 대불', NULL, '알라바스타', '정상전쟁 당시 마린포드의 해군을 지휘한 원수.', 'https://s4.anilist.co/file/anilistcdn/character/large/b13018-kJjHsIg6Zw7Q.png'),
        ('사카즈키', '아카이누', '해군', NULL, '마그마그 열매', NULL, '워터 세븐·에니에스 로비', '마그마의 능력을 사용하는 해군 대장.', 'https://s4.anilist.co/file/anilistcdn/character/large/b22687-tCQVpj6wZhRk.jpg'),
        ('쿠잔', '아오키지', '해군', NULL, '얼음얼음 열매', NULL, '워터 세븐·에니에스 로비', '바다까지 얼릴 수 있는 해군 대장.', 'https://s4.anilist.co/file/anilistcdn/character/large/b2752-0ENS2a39muDz.png'),
        ('볼사리노', '키자루', '해군', NULL, '번쩍번쩍 열매', NULL, '정상전쟁', '빛의 능력을 사용하는 해군 대장.', 'https://s4.anilist.co/file/anilistcdn/character/large/b21093-Pc4kOjUn3ZkZ.png')
        )
        INSERT INTO OnePieces (Name, Nickname, Affiliation, Origin, DevilFruit, Bounty, FirstAppearanceArc, Description, ImageUrl)
        SELECT Name, Nickname, Affiliation, Origin, DevilFruit, Bounty, FirstAppearanceArc, Description, ImageUrl
        FROM Seed
        WHERE NOT EXISTS (SELECT 1 FROM OnePieceSeedHistory WHERE Version = 1)
          AND NOT EXISTS (SELECT 1 FROM OnePieces WHERE OnePieces.Name = Seed.Name);
        INSERT OR IGNORE INTO OnePieceSeedHistory (Version) VALUES (1);
        """;


    public SqlOnePieceRepository()
    {
        using SqliteConnection conn = Open();

        using SqliteCommand create = new(CreateTable, conn);
        create.ExecuteNonQuery();

        using SqliteTransaction transaction = conn.BeginTransaction();
        using SqliteCommand seed = new(SeedCharacters, conn, transaction);
        seed.ExecuteNonQuery();
        // 기존 기본 주소만 교체하고 사용자가 수정한 주소는 유지합니다.
        using SqliteCommand migrate = new("""
            WITH Images(Name, OldUrl, NewUrl) AS (
                VALUES
                ('몽키 D. 루피', 'https://i.namu.wiki/i/NX_Xtk6v6MiKYrIu-pJIo1OzGRerXGofHuFSOUUf72yjY1iDLsRz5AFSQmd8oua5nndAEbF9xQaYPbvIg4qMopslUnTDv0TiHD12ExJGy7A3S1qhaO6o_qoxXNCX0mGspYFgHHyQAmbVk6d3QCtnfg.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b40-MNypXsxSRb1R.png'),
                ('몽키 D. 루피', 'https://raw.githubusercontent.com/hynsick/Gui26TermProjectOnepieceDb/master/Images/luffy.png', 'https://s4.anilist.co/file/anilistcdn/character/large/b40-MNypXsxSRb1R.png'),
                ('롤로노아 조로', 'https://i.namu.wiki/i/NoSkeok_wuRgfaaCYVsjugQk0KUL3qkUDoMODqZtDi55HFivIrFZJe80ilzurdb0qoLu2JfdJhv_lMEG6m81HJT48tgrg0MQ43c_GvQei1_3Jj80dcaBBNlBYT3inM5OqS33nvBsouL6wFa8H4XQJQ.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b62-S7oAeA9WInjV.png'),
                ('나미', 'https://i.namu.wiki/i/PttxtrXobM1GhlUse9NbMHdfCHwB_J971OM3e7-2IXg_aCzmwHEiiU6a43PWx6Pjy2mx-uTTdgp6bf8U8_2wbqXTq2YOYPkkELmnoa2nAP52Eeu_-PZN0boRbbCvbyqnDRTMOSPjaUtFJB2TDEvvIg.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b723-vp5hPptgnNEC.png'),
                ('우솝', 'https://i.namu.wiki/i/syEzwoPQWYbRGL5tmjDpboOV-owTm6gBX9I2oP_-4djX-7wAKs-T9nAzdcglUjmFeB5BzQPof-rPbke4JzIqzB7mSRnR1DkvXmfmyUXrAWI4EKWTqsLTZoy9mqM2oRAP7N51zFjsbZSH_G508FC1TQ.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b724-GFGgI9AJQkfy.jpg'),
                ('상디', 'https://i.namu.wiki/i/QRCvYPFCeqXX2FTTMcergfqsjnE1ll1e9Z9UwVby-l76Ygx85ke0qivwbbJ84xo2vNDBJ-ggQsJ3HrQTKRrxLgy_-ufN-Z_WPNzWIEErl5drMpNCrhn1qT_yvliqcCgRhRk45HFiaQNhIMu9azamXg.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b305-6lisPmHtCnLT.png'),
                ('토니토니 쵸파', 'https://i.namu.wiki/i/QilzEhSKLatbXccgOrzkaClLmBKse-7JXjmE3HWbSTEAVwuhK6XtLNSeMRMk9omd-4LcHDPNKyOPUJkY8b1ecR9bKfViE2VE9rSqDfQJtKcV6GDXV5UcMPecwZgLXWn-4cnDUms_55xSKv9keaxEAw.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b309-H64NhbJ2ywIQ.jpg'),
                ('니코 로빈', 'https://i.namu.wiki/i/7RrZsE2xlwZM5DOCVsdVscX42U8W8u8OGvRZ8PwAE5UJR_8aVy9V_qdMWNmbup6bfXkxMtE7ob-yIIhV8WWSb0ZHkG7aa-_Ltajq-tzbykUhll9JdCOvN9ltvizEFuIUkGOMrRlkGlbyXziB29foVA.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b61-ywXUyyocEEqt.png'),
                ('프랑키', 'https://i.namu.wiki/i/Va_vplbx7-Ky4NGj1GeB4PO9wOfT2V4Leop2_rBES6M-stzkcy9RminleeCUqAJgYRxSi5NOjB-St5y7CT6OoCUrheNwDXPLOQN2bblW6-CahhTyxDab0os8W8Tg5cJlSMP-zrFieITZ8F-vLMZiLQ.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/n64-ChX6ZzHHjXqA.png'),
                ('브룩', 'https://simkl.net/episodes/45/457113473e2aed0a5_0.jpg', 'https://s4.anilist.co/file/anilistcdn/character/large/b5627-av8oD3zhKvDl.png'),
                ('샹크스', 'https://i.namu.wiki/i/CUAB8zxBwO7Xce7VsdlUpPFMfO-JRkX4l2c-c6zxUM3JDNlp8SwPlsVfThnAI8ZqPcoOo9Rthji5ivNbCGA0ymgIaLfdv0aSyD6pAfxqVKOH6bQZtK_a81V9be7bI8ig1IIs0CA9N0ATLjAsKB2AGw.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b727-wUJx7M1z5xON.png'),
                ('버기', 'https://i.namu.wiki/i/HU_RbrTeKpFhC4ryumHg3reyHJI_xWG061Hi1LXyVqmABlgkbKxoeXbA8wUBeM7KVbmjvOAUf9-ey7JDANo4tL_LLZng5ai8AxG-um_Ajj5xTs2qkKD4mr18M6VMDsc2xWn7FrUTCJWzCL9yu13bDQ.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/n725-g04AaiaK5f9B.png'),
                ('쥬라큘 미호크', 'https://i.namu.wiki/i/pWsMEDqgQpuMFdzFH2LB0YdKulmvSzbZeC-_zjLzOcbCQ1U1xbIUgtzTruwTw4cCNPqM06CJ2EmMtYXntVE7Hz_bFg4AvHzNMG3FleMMCPh7iZcX1jiSqKn3UEsUMePhunU-WJFUXJu2N_85s6jbVQ.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/n2064-OpnF4nLi6bvL.png'),
                ('아론', 'https://i.namu.wiki/i/GXrKVc4ndsZtgYIowTgLYsEoL3V1NJQwbS5VDtoAxEsn5DpzIrDUdF9uC7Yi-yoGzl7q11n1tPBGKEHQOXqXpCK7iSSVSR0yp4Jpus4CxhUh6Hri1DqN9ZyllmUGYY4FI2eYIMq3PtgB9hlit6VXrA.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b4887-hMOqSSpR5jFc.jpg'),
                ('코비', 'https://i.namu.wiki/i/8UC6a0l8BnpDuTdaFlKTCqvLy-qBSHKsgh1FjG-WvVh8Qk86kyBs1ebyg5jaBFfpfhJuKLbXowR2eUzx6emcSIoGNKeiDmcTtf_8AbQ-X7l54IqT_e3z2G5Luc7jixYfjWpvbMshuNQ_hAS_cLwVXg.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b12361-H0SmgKxZ9T61.png'),
                ('네펠타리 비비', 'https://i.namu.wiki/i/BVABz8_Vlvsgaj3qGTAR077S3DtmLMoG8Wcy2G15CKzKijHlVTfboBD2MDnZqnra4l3p6zlXXFu4xAKT-bNJkK1Ih_5YbHf6q4nu7NPt6X0DDEjou1YpgCpjMQU9dh9emMRr0ZLd2U7xwmflit0DeQ.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b726-DqAIpscMuYYx.png'),
                ('크로커다일', 'https://i.namu.wiki/i/3yWtCSojF2sWkYwkfDwqev8aISTu9zOL5JI_s40yRR5Q6hYpS5J7NEMV7kHRuKP3UNYnjliUapoJwybNIBjSlKDAH85oFKac4-6eeKoDxyFWpEPHz42ddfaHnpqg6dwCxhqptfEwh2MtA6d6_wWCOA.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b2749-e8ebEBN1SlS2.png'),
                ('포트거스 D. 에이스', 'https://i.namu.wiki/i/G2LtH2MzCXT5GgPO7O37tcNZSmR9iIGX1r5gHbAPv2jEkxCFKsqFJhdaMLkyPHICE2bYGGen-RMGNVTMzUMtyrn91fV7L0Q2lGUpkyza5x7kCEgP7eF3fhl0zd7VK2UCMWVCVemW8yMHn1dyf03Grg.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b2072-Lc6jEdsueJUK.jpg'),
                ('에넬', 'https://i.namu.wiki/i/BlfdadkN_eO5RlxZVYCFOPdbBkxTexg8Izx0I8Bm6DkDx263GEG9APO5jjmVzronVsN_gY7ipzL4SlbWFvp4rV2R-_7veztekDDzT6_WRuEw8M401phoNhMqfJnypCw0PHAXw53jLfo11z9hCDysQQ.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b1541-6c8RouunoL88.jpg'),
                ('로브 루치', 'https://i.namu.wiki/i/w9_VzkPBTRZG5dfPrbmSqiOfbWRttyAVP_-8ILmKZ_Au5bTa3UPL8tk1j3fSxksB95RRl34rmIeMlstDPj3A8K_rqn8IO1XWEuBlPF0wfrg_h-oTsAiHzpHpvp9f1dlTY9ygFkPAsyDojR9jTnHnZg.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b5677-ZrZunVe7Kq5P.png'),
                ('아이스버그', 'https://i.namu.wiki/i/ZagkPXicqAj8hQg1Bqo_ybnN9vdSW81_th517QJnLhypl0V6qVHyHQDzu7uYcFOiQMs_HOQy7IWpGEAhl25DXQk1TviKoBhx62fWRsjnSPa57olkBOX7HExXcx9iM0nFtoCWG6o1pNZbf2s--U_Rgg.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b5750-Li0UhhHyfGtL.jpg'),
                ('겟코 모리아', 'https://i.namu.wiki/i/0yVtjAxgdzqp0wjIRrVrgoNZvGKhlmVcIkZZxXhxUBQdyfkB219on67Y0GymlZtlxH_aB-wPGXrFcVMkpsYiCNyX-S1yl_ZHHxA5EEqggNfx5My9XnKhmkUNfaEL8w5VHpGstlhsKwwX28EgNF6E-Q.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b7454-WN77wNFvGtp8.png'),
                ('페로나', 'https://i.namu.wiki/i/BoJRUYL6SkEHcETOZcfH4lNKyuxjuSvt0_MSTqnkTUnG6zzob8YXrusW8ywvQ0UwXMZY31khHxdej80ciZcZqia0p170-yU6Dod5GvcyM92mfxvL2XStc35_AW2PAmkcaw5pFL4inccTsns9Wpha0g.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b7467-0xxnaxQGfhkY.jpg'),
                ('보아 행콕', 'https://i.namu.wiki/i/kUm6ZKwm7eF6UjyhW8DDF7MNEbVsLi-odtKaZdrdABxvQaUzb5eWcv5zWEedSgV0ofemuHV8-muAUc_b0fttSaPM9cS8bmHhCx7fNdg6_hKPlnUZHtp-6EtCdM2uMgTUK64tDQSfpPJqAfWHrE2vyQ.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b16342-kVOF6V5Q94go.png'),
                ('징베', 'https://i.namu.wiki/i/SbOlkSvse8EnKwIQK9xrWRR0pch8-Cf7WycrzdPFDlviqrlrfcuCYwFND3yqVTetRKY9gh1tpkI4qjxxMHzEYE0Ax_2euNaOOJaKouLdgWWoeeGk7DMVlp3Jh1O0-tEPFiMDweVf_1bEU1ceSmJuUQ.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b18938-yZANEfjsVhW4.png'),
                ('트라팔가 로', 'https://i.namu.wiki/i/3LBCS_2eGfyBXFTwmrwwMo2cOo_eQjq5aPxnRv3DHpaouXr17KUAjQkkUArjU1ZrVaSm2W2cwVhlE2MYVyfzmqZ8NN7PNC5c6KDHxsEsUSvSx8xbUmfPGYpBAO1z621bRl1lB_YAMOFBxQl31agZag.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b13767-U604OJN9dxCn.jpg'),
                ('유스타스 키드', 'https://i.namu.wiki/i/gwljrC3xgPk7n89WXmhLPpclGKLVC_mSgY6ysS_024XNVbPhYXA9cRRZBb_M6J7_XcTet1hzsrQQZ5Z-W1QU3vUI5f8cEM2rr1LKo-VhNHFzZTHwYz-V2gVxk4MSP8faKHmy8A07HqNpZigcI8llmw.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b14989-uykLqnBTdAc2.jpg'),
                ('실버즈 레일리', 'https://i.namu.wiki/i/LqZqpvRxNf-bZCsrRCdhU1v1L8QPTGab8-6WmfTmxpiy3Ysb3USe2suxoANILHOA-K89d7b6jljwOjMmHR2gofLRBWSrP0HfSMxnYLFQL2Qcehk0xUx1AMCKp4gPwd9V6n7ZMiDzbvgeQDJ8jMVMBw.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b17142-OXOpztWZIE2A.png'),
                ('마젤란', 'https://i.namu.wiki/i/4NBIac-RATo3YoiGWE4U7H3qk00nKTnwdKJn3lDPf0E1BgHy3Xlqh89gyDyWQf0v9NV3AYcWNsS7baJi3LHNZs0zTd_uFeyNew33DaS4x16QXIW-2ihiRl8gOvh_mKKuE5aYxlvOcaeiZNzarKEWtw.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b22618-ki6mxLc2f9Tm.png'),
                ('엠포리오 이반코프', 'https://i.namu.wiki/i/rdC6ougsVlcOzKSfFx2WQAEc35hQKkwSDAStvSix5OkCqlqy156xaIt_BsJQ3koarzd7BUoyDvbFQrS0USembNK02qMCbH9Z7sRrHQxOELmg-bFjvZFHeY-0FfUqzuNRmfYezIvCuMHpD9_PfPc7oQ.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/22646.jpg'),
                ('에드워드 뉴게이트', 'https://i.namu.wiki/i/ZWXzItZJDz4AGSyieAlX3wedr4dl_Km1_a5WW9z-RzEyYq0YE5ksmPj23l_qO4BbRL74ulT04uqC909pelArOHZzOmhbwKWWlpCm0RXK-K3lBZP_l04U3pbmadH6hskiN8yqLnFcRbUSQgJ4h2KD8g.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b2751-NnzW0N2vCTjX.jpg'),
                ('마르코', 'https://i.namu.wiki/i/InCKkOSEY2bjRLJZCWLAAEiQZuglLy7EZ4iN7uuCQ9mCkKJ1gGmZY5g2ChYsyFL7xA4V0WaMbq4KhrdgMwA6OFPlo9ZvVq-SZ0gvQhqREbwSOJ0Zfsv7Ry7XGxxOUDeVRGnNGukClXMSYt7oEDMaSQ.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b9323-tGArly93xBZv.png'),
                ('마셜 D. 티치', 'https://i.namu.wiki/i/ZA8fK-Z_K0qVXHZSW44Hwj097E4IPhtaN0jnTy5kiVYTqXBULmhqbvgIoNSvKp047NqLMGdz_8eqFGYBh1TgtyKGh_iprAyZ9CgUwbSdWMMPzURqH8VUNYQLQPNan-ZqI3cSAeS0tAbcQgtN2CbQ7w.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b3331-7ZJDc4BNv9Yp.jpg'),
                ('몽키 D. 가프', 'https://i.namu.wiki/i/-HFJJuzndjnH-ksnny58w6w0Vg0eh5KCHfzE9iGx4GFsZ9UtRuK7s4SLnx-JJczqiim1HSF57M1HquR9XqKVrkWvxT0L1EBZ9EEh5suvJB86D7EiBn5x2p7W3QHoquiatPJy9pxKxYVESL92gsXm4Q.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b8064-dPltKaZ8RAsj.jpg'),
                ('센고쿠', 'https://i.namu.wiki/i/E3pJB1Ih555HubcxiQRRuKsjaOVLMPQvvjZ6RgXgrHZCFR_vdywnr_cqRO7wsU3OYvkGy_FESOvKBr9qLrhM3sJjw93j7nftwxKb5VYPM-gjbB04Fgju3zWlYlTd2iSlzKmj1QmXjkOhv7UJbfinVQ.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b13018-kJjHsIg6Zw7Q.png'),
                ('사카즈키', 'https://i.namu.wiki/i/XT-SHKJGPs6XO7GDhgC_GT84j3HQBZi03DJW4vhwmTO7VFYEPs7_5re3w16MjmFA9ioQfzcoobi4OpFc4V3fPz2p1FehVXHSwhAKGI5piU_M4sjW8QvNG84V-SycpeJeCE7leAgl2m1lYpZ8fz8btA.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b22687-tCQVpj6wZhRk.jpg'),
                ('쿠잔', 'https://i.namu.wiki/i/c_KIM9eF__vmx54gwueFt9azT-aGeRf7fPAHasZ7uMMaAQBuxTQTB3HwTAN-Wt10Z2xQFZXpFFIR6x-xChtcmO0oDnDtmKaEEjHT5CVM-cEbeM1XgGm1sWht7kvGgI_8B3qW2M-K-Nfrln6O_PswJQ.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b2752-0ENS2a39muDz.png'),
                ('볼사리노', 'https://i.namu.wiki/i/aZAqZkpBZQOSigaPna6HEbmZen-f-svegHrHuaG_DI48ERavpyCQE6j7KKxLMgPo-GJG0geteV7umNJ5ksnw3q0LYjSXbgEz49ipZ5lEzcNNcVpq7HFZbR2NCirNJtFOPEY5kVyuLWJR8FWTxccAGA.webp', 'https://s4.anilist.co/file/anilistcdn/character/large/b21093-Pc4kOjUn3ZkZ.png')
            )
            UPDATE OnePieces SET ImageUrl = Images.NewUrl
            FROM Images
            WHERE OnePieces.Name = Images.Name AND OnePieces.ImageUrl = Images.OldUrl;
            """, conn, transaction);
        migrate.ExecuteNonQuery();
        transaction.Commit();
    }

    private static SqliteConnection Open()
    {
        SqliteConnection conn = new("Data Source=onepiece.db");
        conn.Open();
        return conn;
    }

    public List<OnePiece> GetAll()
    {
        using SqliteConnection conn = Open();
        using SqliteCommand cmd = new("""
            SELECT Id, Name, Nickname, Affiliation, Origin, DevilFruit,
                   Bounty, FirstAppearanceArc, Description, ImageUrl
            FROM OnePieces
            ORDER BY Id;
            """, conn);

        using SqliteDataReader reader = cmd.ExecuteReader();

        List<OnePiece> result = [];
        while (reader.Read())
        {
            result.Add(new OnePiece(
                Id: reader.GetInt32(0),
                Name: reader.GetString(1),
                Nickname: reader.IsDBNull(2) ? null : reader.GetString(2),
                Affiliation: reader.GetString(3),
                Origin: reader.IsDBNull(4) ? null : reader.GetString(4),
                DevilFruit: reader.GetString(5),
                Bounty: reader.IsDBNull(6) ? null : reader.GetInt64(6),
                FirstAppearanceArc: reader.IsDBNull(7) ? null : reader.GetString(7),
                Description: reader.IsDBNull(8) ? null : reader.GetString(8),
                ImageUrl: reader.IsDBNull(9) ? null : reader.GetString(9)
            ));
        }

        return result;
    }

    public void Add(OnePiece onePiece)
    {
        using SqliteConnection conn = Open();
        using SqliteCommand cmd = new("""
            INSERT INTO OnePieces
                (Name, Nickname, Affiliation, Origin, DevilFruit,
                 Bounty, FirstAppearanceArc, Description, ImageUrl)
            VALUES
                (@name, @nickname, @affiliation, @origin, @devilFruit,
                 @bounty, @firstAppearanceArc, @description, @imageUrl);
            """, conn);

        cmd.Parameters.AddWithValue("@name", onePiece.Name);
        cmd.Parameters.AddWithValue("@nickname", (object?)onePiece.Nickname ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@affiliation", onePiece.Affiliation);
        cmd.Parameters.AddWithValue("@origin", (object?)onePiece.Origin ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@devilFruit", onePiece.DevilFruit);
        cmd.Parameters.AddWithValue("@bounty", (object?)onePiece.Bounty ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@firstAppearanceArc", (object?)onePiece.FirstAppearanceArc ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@description", (object?)onePiece.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@imageUrl", (object?)onePiece.ImageUrl ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    public void Remove(int id)
    {
        using SqliteConnection conn = Open();
        using SqliteCommand cmd = new("DELETE FROM OnePieces WHERE Id = @id;", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
    public void Update(OnePiece onePiece)
    {
        using SqliteConnection conn = Open();
        using SqliteCommand cmd = new("""
        UPDATE OnePieces
        SET Name = @name, Nickname = @nickname, Affiliation = @affiliation,
            Origin = @origin, DevilFruit = @devilFruit, Bounty = @bounty,
            FirstAppearanceArc = @firstAppearanceArc, Description = @description,
            ImageUrl = @imageUrl
        WHERE Id = @id;
        """, conn);

        BindCharacterParameters(cmd, onePiece);
        cmd.Parameters.AddWithValue("@id", onePiece.Id);
        cmd.ExecuteNonQuery();
    }
    private static void BindCharacterParameters(SqliteCommand cmd, OnePiece onePiece)
    {
        cmd.Parameters.AddWithValue("@name", onePiece.Name);
        cmd.Parameters.AddWithValue("@nickname", (object?)onePiece.Nickname ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@affiliation", onePiece.Affiliation);
        cmd.Parameters.AddWithValue("@origin", (object?)onePiece.Origin ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@devilFruit", onePiece.DevilFruit);
        cmd.Parameters.AddWithValue("@bounty", (object?)onePiece.Bounty ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@firstAppearanceArc", (object?)onePiece.FirstAppearanceArc ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@description", (object?)onePiece.Description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@imageUrl", (object?)onePiece.ImageUrl ?? DBNull.Value);
    }

}
