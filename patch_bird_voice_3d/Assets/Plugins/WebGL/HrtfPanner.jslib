// 野鳥手帖：ヘッドホン立体音響の切り替え（ブラウザ版）
// C# の HeadphoneMode.Set から呼ばれる。今鳴っている声も、これから鳴る声も切り替える。
mergeInto(LibraryManager.library, {
  FN_SetHrtf: function (on) {
    var useHrtf = on !== 0;
    window.__fnHrtfOn = useHrtf;
    try { window.localStorage.setItem('fn_headphone3d', useHrtf ? '1' : '0'); } catch (e) {}
    var model = useHrtf ? 'HRTF' : 'equalpower';
    if (typeof WEBAudio !== 'undefined' && WEBAudio.audioInstances) {
      for (var k in WEBAudio.audioInstances) {
        var c = WEBAudio.audioInstances[k];
        if (c && c.panner) {
          try { c.panner.panningModel = model; } catch (e) {}
        }
      }
    }
  }
});
