using UnityEngine;

namespace ShoryoumaTaxi
{
    /// <summary>
    /// β版：効果音とBGMを差し替えられるようにする（新しいファイル。ほかのスクリプトとは別）。
    /// 順番：Sounds 欄（TaxiSoundSet）→ Resources/SE・Resources/BGM の同じ名前のファイル → プログラムで作った音
    /// </summary>
    public partial class IllegalTaxi
    {
        [Header("音の差し替え（β版）")]
        [Tooltip("Create > 精霊馬タクシー > 音の差し替え。空でもよい（そのときは Resources/SE・Resources/BGM のファイル）")]
        public TaxiSoundSet sounds;

        static readonly string[] SE_NAMES = { "salt", "hit", "board", "kill", "whistle", "cuffs", "coins", "ram", "orin", "puff", "siren", "sirenShort", "roar",
            "shoot", "cuffShot", "hurt", "swoosh", "water", "wind", "charm", "bossHit", "win", "bell", "beep0", "beep1", "suri", "cheer" };

        AudioClip uiClick, uiPause, uiResume;
        static AudioClip PickSe(AudioClip a, string n) => a != null ? a : Resources.Load<AudioClip>("SE/" + n);
        void PlayUi(AudioClip c) { if (c != null && se != null) se.Play(c, 0.8f); }

        void ApplySounds()
        {
            if (se == null) return;
            foreach (var n in SE_NAMES)
            {
                AudioClip c = null;
                if (sounds != null) { var f = typeof(TaxiSoundSet).GetField(n); if (f != null) c = f.GetValue(sounds) as AudioClip; }
                if (c == null) c = Resources.Load<AudioClip>("SE/" + n);
                se.Override(n, c);   // c が空なら今までの音のまま
            }
            // 画面の音（ボタン・一時停止・再開）。今までプログラムに無かった音
            uiClick = PickSe(sounds != null ? sounds.click : null, "click");
            uiPause = PickSe(sounds != null ? sounds.pause : null, "pause");
            uiResume = PickSe(sounds != null ? sounds.resume : null, "resume");
            // シーンにあるボタン（Canvas）すべてに、押したときの音を付ける（ボタン側の設定は変えない）
            foreach (var b in FindObjectsByType<UnityEngine.UI.Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                b.onClick.AddListener(() => PlayUi(uiClick));
            TaxiBgm.Override["sneak"] = sounds != null ? sounds.bgmGo : null;
            TaxiBgm.Override["chase"] = sounds != null ? sounds.bgmBack : null;
            TaxiBgm.Override["boss"] = sounds != null ? sounds.bgmBoss : null;
        }
    }
}
