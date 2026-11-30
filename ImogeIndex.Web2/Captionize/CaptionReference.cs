using System;
using System.Collections.Generic;
using System.Text;

namespace ImogeIndex.Web2.Captionize;

internal static class CaptionReference
{
    #region std
    public const string STD = """
time_of_day = "midday"
dominant_color_palette = "暖色系の木目と白い容器、茶色のスープ"
people_count = 0
keywords = ["ラーメン", "カップ麺", "箸", "容器", "木目"]
details.scene = "昼間の室内で、木目調のテーブルに置かれたカップ麺の容器。"
details.subjects = "ラーメンが入った容器と箸が配置されている。"
details.action = "ラーメンはスープに浸かっており、箸で食べようとしている状態。"
details.mood = "日常的でシンプルな食事の瞬間。"
details.shot_type = "close-up"
details.impression = "手軽な食事の風景をリアルに捉えた写真。"
details.costume = []
details.objects = ["ラーメン", "箸", "容器", "スープ", "木目調のテーブル"]
details.use_cases = ["食事", "即席食品", "携帯食", "撮影素材"]
""";
    #endregion

    #region 01
    public const string GEMMA_01 = """
"time_of_day = "afternoon""
"dominant_color_palette = "緑色の背景に白文字"
"people_count = 0"
"keywords = ["Google Play", "わたあめやきそばどっちが好き"]"

"details.scene = "緑色の背景にGoogle Playのロゴとアプリ名が表示された画面。""
"details.subjects = "画像内には人物はいない。""
"details.action = "静止画として、Google Playのアプリページを示している状態。""
"details.mood = "明確で情報的。""
"details.shot_type = "static""
"details.impression = "Google Playのアプリページを示すシンプルな画面。""
"details.costume = []"
"details.objects = ["Google Playロゴ", "テキスト"]"
"details.use_cases = ["アプリの紹介", "ダウンロード案内", "ゲームの宣伝"]"
""";

    public const string GEMMA_01_C = """
time_of_day = "afternoon"
dominant_color_palette = "緑色の背景に白文字"
people_count = 0
keywords = ["Google Play", "わたあめやきそばどっちが好き"]
details.scene = "緑色の背景にGoogle Playのロゴとアプリ名が表示された画面。"
details.subjects = "画像内には人物はいない。"
details.action = "静止画として、Google Playのアプリページを示している状態。"
details.mood = "明確で情報的。"
details.shot_type = "static"
details.impression = "Google Playのアプリページを示すシンプルな画面。"
details.costume = []
details.objects = ["Google Playロゴ", "テキスト"]
details.use_cases = ["アプリの紹介", "ダウンロード案内", "ゲームの宣伝"]
""";
    #endregion

    #region 02
    public const string GEMMA_02 = """
"time_of_day = "golden_hour"
dominant_color_palette = "白とオレンジ"
people_count = 0
keywords = ["枠", "白い背景", "オレンジ色の線"]

details.scene = "白い背景にオレンジ色の枠が描かれたシンプルな構図で、時間帯は不明。"
details.subjects = "画像内には人物はいない。"
details.action = "静止状態の空のフレーム。"
details.mood = "無機質でミニマル。"
details.shot_type = "static"
details.impression = "シンプルな枠だけの画像で、視覚的に落ち着いている。"
details.costume = []
details.objects = ["オレンジ色の線", "白い背景"]
details.use_cases = ["デザインテンプレート", "プレゼンテーション用背景", "ウェブサイトのフレーム"]
""";

    public const string GEMMA_02_C = """
time_of_day = "golden_hour"
dominant_color_palette = "白とオレンジ"
people_count = 0
keywords = ["枠", "白い背景", "オレンジ色の線"]

details.scene = "白い背景にオレンジ色の枠が描かれたシンプルな構図で、時間帯は不明。"
details.subjects = "画像内には人物はいない。"
details.action = "静止状態の空のフレーム。"
details.mood = "無機質でミニマル。"
details.shot_type = "static"
details.impression = "シンプルな枠だけの画像で、視覚的に落ち着いている。"
details.costume = []
details.objects = ["オレンジ色の線", "白い背景"]
details.use_cases = ["デザインテンプレート", "プレゼンテーション用背景", "ウェブサイトのフレーム"]
""";
    #endregion

    #region GEMMA_03
    public const string GEMMA_03 = """
"time_of_day = "dusk""
dominant_color_palette = "暗い青灰色の空と機体のシルエット"
people_count = 0
keywords = ["戦闘機", "AWACS", "夜間飛行", "ゲーム画面"]
details.scene = "夕暮れ時の曇り空を背景に、戦闘機が飛行しているシーン。"
details.subjects = "戦闘機が空中で飛行しており、操縦席には乗員はいない。"
details.action = "戦闘機は一定の高度で水平に飛行している状態。"
details.mood = "緊張感と静けさが混在する空戦の雰囲気。"
details.shot_type = "close-up"
details.impression = "戦闘機の迫力ある姿と、夕暮れの空のコントラストが印象的。"
details.costume = []
details.objects = ["戦闘機", "AWACS表示", "文字「イエス！」"]
details.use_cases = ["ゲームプレイ画面","航空機シミュレーション","軍事訓練"]
""";

    public const string GEMMA_03_C = """
time_of_day = "dusk"
dominant_color_palette = "暗い青灰色の空と機体のシルエット"
people_count = 0
keywords = ["戦闘機", "AWACS", "夜間飛行", "ゲーム画面"]
details.scene = "夕暮れ時の曇り空を背景に、戦闘機が飛行しているシーン。"
details.subjects = "戦闘機が空中で飛行しており、操縦席には乗員はいない。"
details.action = "戦闘機は一定の高度で水平に飛行している状態。"
details.mood = "緊張感と静けさが混在する空戦の雰囲気。"
details.shot_type = "close-up"
details.impression = "戦闘機の迫力ある姿と、夕暮れの空のコントラストが印象的。"
details.costume = []
details.objects = ["戦闘機", "AWACS表示", "文字「イエス！」"]
details.use_cases = ["ゲームプレイ画面", "航空機シミュレーション", "軍事訓練"]
""";
    #endregion

    #region GEMMA_04

    // []補完入れる
    public const string GEMMA_04 = """
time_of_day = "predawn"
dominant_color_palette = "青と黒のコントラスト"
people_count = 0
keywords = ["ゲーム内アイテム", "達成条件", "MRP"
details.scene = "ゲーム内の達成画面で、暗い背景に青い光るアイコンと日本語テキストが表示されている。"
details.subjects = "画像内には人物はいない。"
details.action = "画面に「ありあまる富」という達成メッセージと「累計獲得MRPが25,000,000に達した」という情報が静止して表示されている。"
details.mood = "達成感とゲーム内報酬の提示"
details.shot_type = "static"
details.impression = "ゲーム内で大きな成果を達成したことを示すシンプルな画面だ。"
details.costume = []
details.objects = ["アイコン", "テキスト"]
details.use_cases = ["ゲーム内報酬表示", "達成条件通知"]
""";

    public const string GEMMA_04_C = """
time_of_day = "predawn"
dominant_color_palette = "青と黒のコントラスト"
people_count = 0
keywords = ["ゲーム内アイテム", "達成条件", "MRP"]
details.scene = "ゲーム内の達成画面で、暗い背景に青い光るアイコンと日本語テキストが表示されている。"
details.subjects = "画像内には人物はいない。"
details.action = "画面に「ありあまる富」という達成メッセージと「累計獲得MRPが25,000,000に達した」という情報が静止して表示されている。"
details.mood = "達成感とゲーム内報酬の提示"
details.shot_type = "static"
details.impression = "ゲーム内で大きな成果を達成したことを示すシンプルな画面だ。"
details.costume = []
details.objects = ["アイコン", "テキスト"]
details.use_cases = ["ゲーム内報酬表示", "達成条件通知"]
""";

    #endregion

    #region GEMMA_05

    // string, string, int, arryのﾊﾟﾀーﾝでｷー挿入
    public const string GEMMA_05 = """
"predawn"
"ダークな背景に金色のメダルが際立つ"
0
["メダル", "ゲーム画面", "受賞通知", "OKボタン"]
details.scene = "ゲーム内の受賞画面で、暗い背景に金色のメダルと日本語のテキストが表示されている。"
details.subjects = "画像内には人物は存在しない。"
details.action = "メダルの受賞を示す静止画で、OKボタンが操作可能状態である。"
details.mood = "達成感とゲーム内の報酬の提示"
details.shot_type = "static"
details.impression = "ゲーム内で獲得した栄誉を示すシンプルな画面だね。"
details.costume = []
details.objects = ["メダル", "テキスト", "OKボタン"]
details.use_cases = ["ゲーム内報酬表示", "ユーザー操作確認", "ゲーム内通知"]
""";

    public const string GEMMA_05_C = """
time_of_day = "predawn"
dominant_color_palette = "ダークな背景に金色のメダルが際立つ"
people_count = 0
keywords = [ "メダル", "ゲーム画面", "受賞通知", "OKボタン"]
details.scene = "ゲーム内の受賞画面で、暗い背景に金色のメダルと日本語のテキストが表示されている。"
details.subjects = "画像内には人物は存在しない。"
details.action = "メダルの受賞を示す静止画で、OKボタンが操作可能状態である。"
details.mood = "達成感とゲーム内の報酬の提示"
details.shot_type = "static"
details.impression = "ゲーム内で獲得した栄誉を示すシンプルな画面だね。"
details.costume = []
details.objects = ["メダル", "テキスト", "OKボタン"]
details.use_cases = ["ゲーム内報酬表示", "ユーザー操作確認", "ゲーム内通知"]
""";

    #endregion

    #region GEMMA_06
    public const string GEMMA_06 = """
`time_of_day = 'midday'`
`dominant_color_palette = "背番号10"`
people_count = "5"
keywords = ["女性", "水着", "海", "ボート", "水"

details.scene = "晴れた日の海で、複数の女性が水に立っている。背景にはボートと遠くの陸地がある。"
details.subjects = "複数の女性が水に立っており、一部は背中を向けていて、別の女性は水に腰を下ろしている。"
details.action = "女性たちは水に立っており、一部は手を水面に触れている。"
details.mood = "リラックスした雰囲気"
details.shot_type = "wide"
details.impression = "海で楽しんでいる女性たちの様子が見える。"
"details.costume = ["水着", "水着", "水着", "水着", "水着"]"
details.objects = ["ボート", "水", "陸地", "空", "波"]
details.use_cases = ["海水浴", "写真撮影", "レジャー", "観光", "スポーツ"]
""";

    public const string GEMMA_06_C = """
time_of_day = "midday"
dominant_color_palette = "背番号10"
people_count = 5
keywords = ["女性", "水着", "海", "ボート", "水"]

details.scene = "晴れた日の海で、複数の女性が水に立っている。背景にはボートと遠くの陸地がある。"
details.subjects = "複数の女性が水に立っており、一部は背中を向けていて、別の女性は水に腰を下ろしている。"
details.action = "女性たちは水に立っており、一部は手を水面に触れている。"
details.mood = "リラックスした雰囲気"
details.shot_type = "wide"
details.impression = "海で楽しんでいる女性たちの様子が見える。"
details.costume = ["水着", "水着", "水着", "水着", "水着"]
details.objects = ["ボート", "水", "陸地", "空", "波"]
details.use_cases = ["海水浴", "写真撮影", "レジャー", "観光", "スポーツ"]
""";

    #endregion

    #region GEMMA_07
    public const string GEMMA_07 = """
"time_of_day = "wide""
"dominant_color_palette = "モノクローム（黒と白）""
"people_count = 2"
"keywords = ["男性", "少年", "漫画風", "弱肉強食", "対比"]"

"details.scene = "漫画の二分割構図で、左側に筋肉質の男性、右側に驚いた少年が描かれた室内シーン。""
"details.subjects = "二人の人物が画面に配置され、男性は笑顔で少年を睨みつけており、少年は恐怖と驚きで叫んでいる。""
"details.action = "男性は上半身裸で胸を張り、少年はポロシャツを着てドアの前で叫んでいる状態。""
"details.mood = "緊迫感と危険な空気。""
"details.shot_type = "wide""
"details.impression = "弱肉強食の世界を象徴する、漫画的でコントラストの強いシーン。""
"details.costume = ["上半身裸", "ポロシャツ"]"
"details.objects = ["ドア", "背景の壁"]"
"details.use_cases = ["漫画のシーン", "アニメーション素材", "SNS投稿用画像"]"
""";
    public const string GEMMA_07_C = """
time_of_day = "wide"
dominant_color_palette = "モノクローム（黒と白）"
people_count = 2
keywords = ["男性", "少年", "漫画風", "弱肉強食", "対比"]

details.scene = "漫画の二分割構図で、左側に筋肉質の男性、右側に驚いた少年が描かれた室内シーン。"
details.subjects = "二人の人物が画面に配置され、男性は笑顔で少年を睨みつけており、少年は恐怖と驚きで叫んでいる。"
details.action = "男性は上半身裸で胸を張り、少年はポロシャツを着てドアの前で叫んでいる状態。"
details.mood = "緊迫感と危険な空気。"
details.shot_type = "wide"
details.impression = "弱肉強食の世界を象徴する、漫画的でコントラストの強いシーン。"
details.costume = ["上半身裸", "ポロシャツ"]
details.objects = ["ドア", "背景の壁"]
details.use_cases = ["漫画のシーン", "アニメーション素材", "SNS投稿用画像"]
""";
    #endregion

    #region GEMMA_08
    public const string GEMMA_08 = """
"time_of_day = "emergency""
"dominant_color_palette = "白、黒、青、ピンクのコントラスト"
"people_count = 2"
"keywords = ["アニメキャラクター", "H要素", "ファンザゲームス", "抱擁"]"

"details.scene = "室内で、二人のアニメキャラクターが抱き合うシーン。照明は明るく、背景はぼかされている。""
"details.subjects = "二人の女性キャラクターが密接に体を寄せ合っている。一人は黒髪で赤いヘッドバンド、もう一人は青髪で白い制服風の衣装を着ている。""
"details.action = "二人は激しく抱き合い、身体を重ねて性的なポーズをとっている。表情は情熱的で、口を開けており、動きは静止している。""
"details.mood = "情熱的で性的な雰囲気。"
"details.shot_type = "close-up""
"details.impression = "アニメ風のイラストで、性的な描写が目立つ。タイトルに「勝ってもH」とあるため、ゲームの宣伝画像と思われる。""
"details.costume = ["黒いトップスとショートパンツ", "白い制服風の衣装", "赤いヘッドバンド", "青い髪"]"
"details.objects = ["腕時計", "背景の家具"]"
"details.use_cases = ["ゲームの宣伝画像", "成人向けコンテンツの表紙", "ウェブサイトのバナー"]"
""";
    public const string GEMMA_08_C = """
time_of_day = "emergency"
dominant_color_palette = "白、黒、青、ピンクのコントラスト"
people_count = 2
keywords = ["アニメキャラクター", "H要素", "ファンザゲームス", "抱擁"]

details.scene = "室内で、二人のアニメキャラクターが抱き合うシーン。照明は明るく、背景はぼかされている。"
details.subjects = "二人の女性キャラクターが密接に体を寄せ合っている。一人は黒髪で赤いヘッドバンド、もう一人は青髪で白い制服風の衣装を着ている。"
details.action = "二人は激しく抱き合い、身体を重ねて性的なポーズをとっている。表情は情熱的で、口を開けており、動きは静止している。"
details.mood = "情熱的で性的な雰囲気。"
details.shot_type = "close-up"
details.impression = "アニメ風のイラストで、性的な描写が目立つ。タイトルに「勝ってもH」とあるため、ゲームの宣伝画像と思われる。"
details.costume = ["黒いトップスとショートパンツ", "白い制服風の衣装", "赤いヘッドバンド", "青い髪"]
details.objects = ["腕時計", "背景の家具"]
details.use_cases = ["ゲームの宣伝画像", "成人向けコンテンツの表紙", "ウェブサイトのバナー"]
""";
    #endregion

    #region GEMMA_09
    public const string GEMMA_09 = """
"predawn"
"パープルとピンクのグラデーション"
0
["アートワーク", "ゲーム広告", "アニメ風キャラクター"]
details.scene = "暗い背景にピンク色の文字でゲームの広告が表示されている。"
details.subjects = "アニメ風の女性キャラクターが描かれており、その右側にはゲームのタイトルと制作会社のロゴが表示されている。"
details.action = "女性キャラクターは横になっており、手を胸元に当てている姿勢で、目を閉じてリラックスしているように見える。"
details.mood = "性的なトーンで、ゲームの宣伝としての意図が強い。"
details.shot_type = "static"
details.impression = "ゲームの広告で、性的な要素が強調されている。"
["アニメ風の服", "下着"]
["女性キャラクター", "テキスト", "ロゴ"]
["ゲームの宣伝", "アートワークの展示", "広告"]
""";
    public const string GEMMA_09_C = """
time_of_day = "predawn"
dominant_color_palette = "パープルとピンクのグラデーション"
people_count = 0
keywords = ["アートワーク", "ゲーム広告", "アニメ風キャラクター"]
details.scene = "暗い背景にピンク色の文字でゲームの広告が表示されている。"
details.subjects = "アニメ風の女性キャラクターが描かれており、その右側にはゲームのタイトルと制作会社のロゴが表示されている。"
details.action = "女性キャラクターは横になっており、手を胸元に当てている姿勢で、目を閉じてリラックスしているように見える。"
details.mood = "性的なトーンで、ゲームの宣伝としての意図が強い。"
details.shot_type = "static"
details.impression = "ゲームの広告で、性的な要素が強調されている。"
details.costume = ["アニメ風の服", "下着"]
details.objects = ["女性キャラクター", "テキスト", "ロゴ"]
details.use_cases = ["ゲームの宣伝", "アートワークの展示", "広告"]
""";
    #endregion

    #region GEMMA_10
    // 変なｴｽｹーﾌﾟ
    public const string GEMMA_10 = """
"time_of_day = \"emergency\""
"dominant_color_palette = \"暖色系のトーン\""
"people_count = 1"
"keywords = [\"バーチャル風俗\", \"マッサージ\", \"VR\", \"広告\"]"

"details.scene = \"室内で、温かみのある照明の下でマッサージが行われている様子。\""
"details.subjects = \"3Dアバターが仰向けに寝ており、別の人物が背中をマッサージしている。\""
"details.action = \"マッサージ師が手を使って3Dアバターの背中をマッサージしている静止状態。\""
"details.mood = \"リラックスした雰囲気\""
"details.shot_type = \"close-up\""
"details.impression = \"落ち着いた雰囲気で、バーチャル風俗のサービスを紹介する広告画像。\""
"details.costume = [\"裸の上半身\", \"マッサージ師の服は見えない\"]"
"details.objects = [\"マッサージの道具\", \"布団\", \"広告のテキスト\"]"
"details.use_cases = [\"バーチャル風俗の広告\", \"サービス紹介\", \"リラクゼーションのイメージ作成\"]"
""";
    public const string GEMMA_10_C = """
time_of_day = "emergency"
dominant_color_palette = "暖色系のトーン"
people_count = 1
keywords = ["バーチャル風俗", "マッサージ", "VR", "広告"]

details.scene = "室内で、温かみのある照明の下でマッサージが行われている様子。"
details.subjects = "3Dアバターが仰向けに寝ており、別の人物が背中をマッサージしている。"
details.action = "マッサージ師が手を使って3Dアバターの背中をマッサージしている静止状態。"
details.mood = "リラックスした雰囲気"
details.shot_type = "close-up"
details.impression = "落ち着いた雰囲気で、バーチャル風俗のサービスを紹介する広告画像。"
details.costume = ["裸の上半身", "マッサージ師の服は見えない"]
details.objects = ["マッサージの道具", "布団", "広告のテキスト"]
details.use_cases = ["バーチャル風俗の広告", "サービス紹介", "リラクゼーションのイメージ作成"]
""";
    #endregion


    #region GEMMA_11
    // arrayに,が抜けてる
    public const string GEMMA_11 = """
time_of_day = "emergency"
dominant_color_palette = "虹色のグラデーションと輝く光"
people_count = 0
keywords = ["最大5,000,000キャッシュバッ" "閃光" "ゲーム画面"]

details.scene = "虹色の背景に光が放射状に広がるゲーム画面で、大きな文字が表示されている。"
details.subjects = "画像内には人物はいない。"
details.action = "画面に「最大5,000,000キャッシュバッ」というテキストが表示されている。"
details.mood = "華やかで賑やかな印象。"
details.shot_type = "emergency"
details.impression = "ゲームの報酬画面で、目を引くカラフルなデザインと数字が特徴的。"
details.costume = []
details.objects = ["テキスト" "光のエフェクト"]
details.use_cases = ["ゲームの報酬表示" "イベント告知"]
""";
    public const string GEMMA_11_C = """
time_of_day = "emergency"
dominant_color_palette = "虹色のグラデーションと輝く光"
people_count = 0
keywords = ["最大5,000,000キャッシュバッ", "閃光", "ゲーム画面"]

details.scene = "虹色の背景に光が放射状に広がるゲーム画面で、大きな文字が表示されている。"
details.subjects = "画像内には人物はいない。"
details.action = "画面に「最大5,000,000キャッシュバッ」というテキストが表示されている。"
details.mood = "華やかで賑やかな印象。"
details.shot_type = "emergency"
details.impression = "ゲームの報酬画面で、目を引くカラフルなデザインと数字が特徴的。"
details.costume = []
details.objects = ["テキスト", "光のエフェクト"]
details.use_cases = ["ゲームの報酬表示", "イベント告知"]
""";
    #endregion

    #region GEMMA_NN
    public const string GEMMA_NN = """

""";
    public const string GEMMA_NN_C = """

""";
    #endregion
}
