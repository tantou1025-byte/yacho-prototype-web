# 野鳥手帖：作り直した鳴き声の実装＋ヘッドホン立体音響

この指示書は、PCの Claude Code（Unity プロジェクト「野鳥手帖」本体のフォルダ）に渡して作業させるためのものです。
作業が終わったら、本体のコミットと、ブラウザ版（yacho-prototype-web）のコミットと URL を報告してください。

## 目的

1. 2026-12-09 に聞き比べページで作り直した声を、ゲームに入れる。
   - 合格（そのまま採用）：トキ（ター・カー・飛びながら）、トビ（飛びながら）、ウミネコ（ミャーオ・飛びながら）
   - 実装して、遊びながら判断する：ツグミ（クワ・ケケ・キョキョ）、シマフクロウ（ボー・フー）
2. イヤホン・ヘッドホンで、鳴いている鳥の方向（前後・左右・上下・斜め）と距離が耳で正確に分かるようにする。
   「なんとなくその辺で鳴いている」ではなく、声のする方を向けば鳥がいる、という本物のバードウォッチングの体験にする。

## このフォルダの中身

| ファイル | 役割 |
|---|---|
| `Assets/Resources/BirdVoiceClips/*.wav`（11個） | 作り直した声。名前は `{種ID}__{声ID}.wav` |
| `Assets/Scripts/Audio/BirdVoiceClips.cs` | 声のファイルがあれば合成の代わりに使うための引き出し口 |
| `Assets/Scripts/Audio/BirdVoice3D.cs` | 声の AudioSource を完全な 3D 音にする設定 |
| `Assets/Scripts/Audio/HeadphoneMode.cs` | ヘッドホン立体音響の入/切（初期値は入。保存される） |
| `Assets/Scripts/Audio/DirectionTest.cs` | 方向の確認（前→右→後ろ→左→上の順に鳴らす） |
| `Assets/Plugins/WebGL/HrtfPanner.jspre` / `.jslib` | ブラウザ版の 3D 音を HRTF 方式に切り替える |
| `Assets/Editor/BirdVoiceClipImport.cs` | 声のファイルをモノラル・Vorbis で取り込む設定 |
| `Data/toki_flight.json` | トキの「飛びながら」の声の行（bird_voice_river に足す） |

`Assets/` 以下は、本体の `Assets/` にそのまま重ねてコピーしてください。

## なぜ今は方向が分からないのか（調べて分かったこと）

- 本体の `SpatialAudio.cs`（SpatialAudioDirector）は、聞き手の右方向（listenerRight）を使って声を左右に振り分けているように見える。左右の音量差だけでは、**前と後ろ、上と下の区別がつかない**。
- さらにブラウザ版の Unity は、3D の声を Web Audio の PannerNode で鳴らすが、何も指定しないと方式が `equalpower`（これも左右の音量差だけ）になっている。
- 人が耳で方向を聞き分けるときは、左右の耳に届く時間の差や、頭・耳の形で高い音がどう変わるか（HRTF）を使っている。これを再現しない限り「前から」「後ろの高い枝から」は分からない。

## 作業の手順

### 1. 今の仕組みを読む（変える前に）
`BirdVoice.cs`、`BirdCallSynth.cs`、`SpatialAudio.cs`（SpatialAudioDirector）、`VoiceDirector` / `VoiceLogic` / `VoiceSound` 周りを読み、次を確かめてから進める。
- 声の AudioSource はどこにあるか（鳥ごとか、使い回しのプールか）
- spatialBlend をいくつにしているか、panStereo や音量を自前で計算していないか
- AudioListener はどこに付いているか（カメラか、プレイヤーの体か）

### 2. 声を鳥の口の位置から、完全な 3D 音で鳴らす
- 声を鳴らす AudioSource には、鳴らす前に必ず `BirdVoice3D.Configure(src, call_loudness)` を呼ぶ（call_loudness は bird_behavior.csv の 小・中・大）。
- AudioSource の位置は `BirdVoice3D.MouthPosition(鳥のTransform, 体長)`。飛びながらの声は、鳥と一緒に動くように鳥の子にする（鳴いている途中で鳥が移動したら、声も一緒に移動する）。
- `SpatialAudio.cs` で左右の振り分け（panStereo、listenerRight を使った計算）をしていれば、それは消す。方向は Unity の 3D 音と HRTF に任せる。距離による音量の下げ方を自前でしている場合は、二重にならないよう、どちらか一方にする（Unity の rolloff に任せるのが基本）。
- spatialBlend を 0〜1 の間で混ぜている所は、鳥の声については 1 にする。BGM・効果音・UI の音は今のまま（2D）でよい。
- AudioListener はメインカメラだけに付ける（双眼鏡・カメラを構えたときも、そのカメラの位置と向き）。画面を回すと声の方向も一緒に回るのが正しい。
- MaxVoices / MaxVoicesByBand の上限はそのまま使う（HRTF は声1つずつに計算がかかるので、同時に鳴る数の上限は大事）。

### 3. 作り直した声を鳴らす
- 声を鳴らす直前（BirdCallSynth で合成する前）に `BirdVoiceClips.TryGet(speciesId, soundId, out clip)` を呼び、見つかればそのクリップを鳴らす。見つからなければ今まで通り合成する。
- トキには「飛びながら」の声の行が無いので、`Data/toki_flight.json` の内容を bird_voice_river の toki の sounds の最後に足す。
- 鳥の確認パネル（F8、BirdReview）で、ツグミとシマフクロウの声を鳴らして確認できるようにしておく（あつきさんが遊びながら判断するため）。

### 4. PC版（Steam）は Steam Audio を入れる
- Unity は標準のままだと PC版でも 3D 音が左右の振り分けだけになる。Valve の **Steam Audio**（無料）を入れる。
  - https://github.com/ValveSoftware/steam-audio/releases の最新の Unity 用パッケージ（.unitypackage）を取り込む。
  - Project Settings > Audio > Spatializer Plugin を「Steam Audio Spatializer」にする。
  - Steam Audio Settings で HRTF を有効、Air Absorption（遠い声ほど高い音が弱まる）を有効にする。
  - ブラウザ版では Steam Audio は動かないので、WebGL ビルドではプラグインの部品が入らないよう、プラットフォームの設定を確認する（`BirdVoice3D` は WebGL では spatialize を使わない作りになっている）。
- 木や岩の向こうの声がこもる（遮蔽）のは、Steam Audio の Occlusion で後から足せる。今回は入れなくてよい。

### 5. 設定画面に2つ足す（3言語）
- 「ヘッドホン立体音響」入/切 → `HeadphoneMode.Set(bool)`。初期値は入。
  - ja: ヘッドホン立体音響 / 説明: イヤホン・ヘッドホンで、声のする方向が分かります。スピーカーのときは切にしてください。
  - en: Headphone 3D audio / Hear exactly where each call comes from. Turn off when using speakers.
  - zh: 耳机立体声 / 戴上耳机，就能听出鸟鸣来自哪个方向。使用扬声器时请关闭。
- 「方向の確認」ボタン → `DirectionTest.Run()`。`DirectionTest.onStep` で受け取ったキーを画面に出す。
  - front: 前 / Front / 前方、right: 右 / Right / 右侧、back: 後ろ / Behind / 后方、left: 左 / Left / 左侧、up: 上 / Above / 上方

### 6. 確かめること
- エディタで再生し、ヘッドホンで「方向の確認」を鳴らす。前・後ろ・上が区別できること。
- フィールドで、画面の外で鳴いた鳥の方へ向き直ると、その鳥が画面の中央付近にいること。
- トキ・トビ・ウミネコの声が、聞き比べページの「ゲーム」と同じ声で鳴ること。
- ブラウザ版をスマホのブラウザで開き、イヤホンで同じ確認をすること。

### 7. コミットとビルド
1. 本体をコミットする。メッセージ例：`鳴き声の差し替え（トキ・トビ・ウミネコ・ツグミ・シマフクロウ）とヘッドホン立体音響（HRTF・Steam Audio）`
2. WebGL ビルドを作り、yacho-prototype-web にコピーしてコミット・プッシュする（今までと同じやり方。メッセージの最後に `（本体 <本体のコミットの先頭7文字>）`）。
3. 本体のコミット、yacho-prototype-web のコミット、遊べる URL を報告する。
