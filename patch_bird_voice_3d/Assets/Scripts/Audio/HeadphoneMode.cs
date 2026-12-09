using System.Runtime.InteropServices;
using UnityEngine;

namespace FieldNotes
{
    /// <summary>
    /// ヘッドホン立体音響の入/切。初期値は入。
    /// ・ブラウザ版：Web Audio の HRTF（HrtfPanner.jspre / .jslib）
    /// ・PC版（Steam）：Steam Audio の HRTF（Project Settings > Audio > Spatializer Plugin に設定したとき）
    /// スピーカーで遊ぶ人は切にすると、従来の左右の振り分けになる。
    /// </summary>
    public static class HeadphoneMode
    {
        const string Key = "headphone3d";

        public static bool On { get; private set; } = true;

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void FN_SetHrtf(int on);
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init()
        {
            Set(PlayerPrefs.GetInt(Key, 1) == 1, false);
        }

        /// <summary>PC版で Steam Audio などの空間化プラグインを使うかどうか。</summary>
        public static bool UseSpatializer
        {
            get
            {
#if UNITY_WEBGL
                return false; // ブラウザ版は Web Audio 側の HRTF を使う
#else
                return On && !string.IsNullOrEmpty(AudioSettings.GetSpatializerPluginName());
#endif
            }
        }

        public static void Set(bool on, bool save = true)
        {
            On = on;
            if (save)
            {
                PlayerPrefs.SetInt(Key, on ? 1 : 0);
                PlayerPrefs.Save();
            }
#if UNITY_WEBGL && !UNITY_EDITOR
            FN_SetHrtf(on ? 1 : 0);
#endif
            bool spatialize = UseSpatializer;
            foreach (var s in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
            {
                if (s.spatialBlend >= 0.99f) s.spatialize = spatialize;
            }
        }
    }
}
