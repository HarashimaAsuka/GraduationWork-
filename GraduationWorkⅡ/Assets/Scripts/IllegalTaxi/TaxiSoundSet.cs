using UnityEngine;

namespace ShoryoumaTaxi
{
    /// <summary>
    /// β版：効果音とBGMの差し替え。Project で右クリック →「Create > 精霊馬タクシー > 音の差し替え」で作り、IllegalTaxi の「Sounds」欄に入れる。
    /// 空の欄は Assets/Resources/SE（効果音）・Assets/Resources/BGM（曲）にある同じ名前のファイル、それも無ければプログラムで作った音を使う。
    /// </summary>
    [CreateAssetMenu(menuName = "精霊馬タクシー/音の差し替え", fileName = "TaxiSounds")]
    public class TaxiSoundSet : ScriptableObject
    {
        [Header("BGM")]
        [Tooltip("行き（Resources/BGM/sneak）")] public AudioClip bgmGo;
        [Tooltip("帰り（Resources/BGM/chase）")] public AudioClip bgmBack;
        [Tooltip("決戦（Resources/BGM/boss）")] public AudioClip bgmBoss;

        [Header("自機")]
        [Tooltip("塩を撃つ")] public AudioClip salt;
        [Tooltip("塩が当たる")] public AudioClip hit;
        [Tooltip("警察を祓う")] public AudioClip kill;
        [Tooltip("魂が乗る")] public AudioClip board;
        [Tooltip("小銭・運賃")] public AudioClip coins;
        [Tooltip("被弾")] public AudioClip hurt;
        [Tooltip("帰りの体当たり")] public AudioClip ram;
        [Tooltip("車掌のスリ")] public AudioClip suri;
        [Header("警察・大警部")]
        [Tooltip("笛")] public AudioClip whistle;
        [Tooltip("手錠がかかる")] public AudioClip cuffs;
        [Tooltip("敵の弾")] public AudioClip shoot;
        [Tooltip("手錠を投げる")] public AudioClip cuffShot;
        [Tooltip("脇から飛び込む")] public AudioClip swoosh;
        [Tooltip("サイレン（長い）")] public AudioClip siren;
        [Tooltip("サイレン（短い）")] public AudioClip sirenShort;
        [Tooltip("大警部の吠え声")] public AudioClip roar;
        [Tooltip("大警部に当たる")] public AudioClip bossHit;
        [Tooltip("決戦の予告の音（低い）")] public AudioClip beep0;
        [Tooltip("決戦の予告の音（高い）")] public AudioClip beep1;
        [Header("画面（β版で追加）")]
        [Tooltip("ボタンを押す（Resources/SE/click）")] public AudioClip click;
        [Tooltip("一時停止（Resources/SE/pause）")] public AudioClip pause;
        [Tooltip("再開（Resources/SE/resume）")] public AudioClip resume;
        [Header("アイテム・場面")]
        [Tooltip("追い風")] public AudioClip wind;
        [Tooltip("お守り")] public AudioClip charm;
        [Tooltip("お供えの水（β版では使わない）")] public AudioClip water;
        [Tooltip("現世の門（りん）")] public AudioClip orin;
        [Tooltip("ナスの牛に化ける煙")] public AudioClip puff;
        [Tooltip("鐘（負け・時間）")] public AudioClip bell;
        [Tooltip("勝ち")] public AudioClip win;
        [Tooltip("歓声")] public AudioClip cheer;
    }
}
