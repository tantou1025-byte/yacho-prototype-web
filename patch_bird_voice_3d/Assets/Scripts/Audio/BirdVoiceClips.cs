using System.Collections.Generic;
using UnityEngine;

namespace FieldNotes
{
    /// <summary>
    /// 合成ではなく、音のファイルで鳴らす声の一覧。
    /// Resources/BirdVoiceClips/{種ID}__{声ID}.wav があれば、BirdCallSynth の合成の代わりにそれを鳴らす。
    /// 2026-12-09 に聞き比べページで作り直した声（トキ・トビ・ウミネコ・シマフクロウ・ツグミ）をここに入れている。
    /// </summary>
    public static class BirdVoiceClips
    {
        const string Folder = "BirdVoiceClips/";
        static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

        public static bool TryGet(string speciesId, string soundId, out AudioClip clip)
        {
            string key = speciesId + "__" + soundId;
            if (!cache.TryGetValue(key, out clip))
            {
                clip = Resources.Load<AudioClip>(Folder + key);
                cache[key] = clip;
            }
            return clip != null;
        }
    }
}
