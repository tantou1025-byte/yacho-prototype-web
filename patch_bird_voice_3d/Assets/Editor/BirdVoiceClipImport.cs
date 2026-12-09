using UnityEditor;
using UnityEngine;

namespace FieldNotes.EditorTools
{
    /// <summary>BirdVoiceClips の音のファイルを、立体音響に向いた設定で取り込む（モノラル・ロード時に展開）。</summary>
    public class BirdVoiceClipImport : AssetPostprocessor
    {
        void OnPreprocessAudio()
        {
            if (!assetPath.Replace('\\', '/').Contains("/Resources/BirdVoiceClips/")) return;
            var imp = (AudioImporter)assetImporter;
            imp.forceToMono = true; // 3D の声はモノラルが基本。ステレオのままだと方向が付かない
            imp.loadInBackground = false;
            var s = imp.defaultSampleSettings;
            s.loadType = AudioClipLoadType.DecompressOnLoad;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = 0.7f;
            s.preloadAudioData = true;
            imp.defaultSampleSettings = s;
        }
    }
}
