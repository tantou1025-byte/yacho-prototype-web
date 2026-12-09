using UnityEngine;

namespace FieldNotes
{
    /// <summary>
    /// 野鳥の声を「鳴いている鳥の口の位置」から鳴らすための AudioSource 設定。
    /// 左右の振り分けを自前で計算せず、Unity の 3D 音（spatialBlend = 1）に任せる。
    /// これで HRTF（ブラウザ版は Web Audio、PC版は Steam Audio）が
    /// 前後・上下・斜めの方向まで耳に伝える。
    /// </summary>
    public static class BirdVoice3D
    {
        /// <summary>鳥の頭の高さ（体の中心からの上方向のずれ）。鳥の大きさに合わせて掛ける。</summary>
        public const float HeadOffsetRatio = 0.35f;

        /// <param name="loudness">bird_behavior.csv の call_loudness（小・中・大）</param>
        public static void Configure(AudioSource src, string loudness)
        {
            if (src == null) return;

            src.spatialBlend = 1f;   // 完全に 3D。0〜1 の混ぜ方をすると方向がぼやける
            src.panStereo = 0f;      // 自前の左右振りは使わない
            src.spread = 0f;         // 点の音源（広げると方向が分からなくなる）
            src.dopplerLevel = 0f;   // 飛ぶ鳥の声の高さが不自然に変わらないように
            src.rolloffMode = AudioRolloffMode.Logarithmic;

            switch (loudness)
            {
                case "小":
                    src.minDistance = 1.5f;
                    src.maxDistance = 60f;
                    break;
                case "大":
                    src.minDistance = 6f;
                    src.maxDistance = 250f;
                    break;
                default: // 中
                    src.minDistance = 3f;
                    src.maxDistance = 120f;
                    break;
            }

            src.spatialize = HeadphoneMode.UseSpatializer;
            src.spatializePostEffects = false;
        }

        /// <summary>声を出す位置。鳥の体の中心から少し上（頭のあたり）。</summary>
        public static Vector3 MouthPosition(Transform bird, float bodyLength)
        {
            if (bird == null) return Vector3.zero;
            return bird.position + bird.up * (bodyLength * HeadOffsetRatio);
        }
    }
}
