using System;
using System.Collections;
using UnityEngine;

namespace FieldNotes
{
    /// <summary>
    /// ヘッドホンの方向確認。前→右→後ろ→左→上の順に、頭のまわり 6m の所で小鳥のような声を鳴らす。
    /// 設定画面の「方向の確認」ボタンから DirectionTest.Run() を呼ぶ。
    /// 鳴っている方向の名前は onStep で受け取り、画面に出す（日本語・英語・中国語のキーを渡す）。
    /// </summary>
    public class DirectionTest : MonoBehaviour
    {
        public static event Action<string> onStep; // "front" "right" "back" "left" "up" "" (終わり)

        static DirectionTest running;
        static AudioClip chirp;

        static readonly (string key, Vector3 dir)[] Steps =
        {
            ("front", Vector3.forward),
            ("right", Vector3.right),
            ("back",  Vector3.back),
            ("left",  Vector3.left),
            ("up",    (Vector3.forward + Vector3.up * 2.2f).normalized),
        };

        public static void Run()
        {
            if (running != null) return;
            var go = new GameObject("DirectionTest");
            running = go.AddComponent<DirectionTest>();
        }

        IEnumerator Start()
        {
            var listener = FindFirstObjectByType<AudioListener>();
            if (listener == null) { Finish(); yield break; }
            if (chirp == null) chirp = MakeChirp();

            var src = gameObject.AddComponent<AudioSource>();
            BirdVoice3D.Configure(src, "中");
            src.playOnAwake = false;
            src.clip = chirp;

            foreach (var (key, dir) in Steps)
            {
                onStep?.Invoke(key);
                for (int i = 0; i < 3; i++)
                {
                    // 聞き手の向きに合わせて置く（頭を回しても「前」は画面の前）
                    var t = listener.transform;
                    transform.position = t.position + t.rotation * dir * 6f;
                    src.Play();
                    yield return new WaitForSecondsRealtime(0.75f);
                }
                yield return new WaitForSecondsRealtime(0.5f);
            }
            Finish();
        }

        void Finish()
        {
            onStep?.Invoke("");
            running = null;
            Destroy(gameObject);
        }

        // 方向が分かりやすいよう、高い音と雑音を混ぜた短い「チチッ」
        static AudioClip MakeChirp()
        {
            const int rate = 44100;
            int n = (int)(rate * 0.32f);
            var data = new float[n];
            var rnd = new System.Random(7);
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)rate;
                float local = t % 0.16f;
                if (local > 0.09f) continue;
                float env = Mathf.Sin(Mathf.PI * local / 0.09f);
                float hz = Mathf.Lerp(5200f, 3400f, local / 0.09f);
                float tone = Mathf.Sin(2f * Mathf.PI * hz * t);
                float noise = (float)(rnd.NextDouble() * 2 - 1);
                data[i] = env * (0.7f * tone + 0.3f * noise) * 0.8f;
            }
            var clip = AudioClip.Create("direction_chirp", n, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
