// 野鳥手帖：ブラウザ版の立体音響（HRTF）
// Unity の WebGL は 3D の声を Web Audio の PannerNode で鳴らすが、
// 何も指定しないと panningModel が "equalpower"（左右の音量差だけ）になり、
// 前後・上下・斜めの方向が耳で分からない。
// ここで作られる PannerNode をすべて "HRTF"（頭と耳の形で方向を付ける方式）にする。
// ヘッドホン設定を切ったときは window.__fnHrtfOn = false になり、従来の方式に戻る。
(function () {
  if (typeof window === 'undefined') return;
  if (window.__fnHrtfOn === undefined) {
    var saved = null;
    try { saved = window.localStorage.getItem('fn_headphone3d'); } catch (e) {}
    window.__fnHrtfOn = saved !== '0';
  }
  function patch(Ctx) {
    if (!Ctx || !Ctx.prototype || Ctx.prototype.__fnHrtfPatched) return;
    var orig = Ctx.prototype.createPanner;
    if (typeof orig !== 'function') return;
    Ctx.prototype.createPanner = function () {
      var p = orig.apply(this, arguments);
      try { p.panningModel = window.__fnHrtfOn ? 'HRTF' : 'equalpower'; } catch (e) {}
      return p;
    };
    Ctx.prototype.__fnHrtfPatched = true;
  }
  patch(window.AudioContext);
  patch(window.webkitAudioContext);
})();
