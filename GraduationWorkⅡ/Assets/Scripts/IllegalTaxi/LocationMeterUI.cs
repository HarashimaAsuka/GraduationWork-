
using UnityEngine;
using UnityEngine.UI;

public class LocationMeterUI : MonoBehaviour
{
    [Header("現在地メーター")]
    [SerializeField] RectTransform marker;

    /// <summary>
    /// 現在地を更新する
    /// currentY : 現在のY座標
    /// startY   : スタート地点
    /// goalY    : ゴール地点
    /// </summary>
    public void SetLocation(float currentY, float startY, float goalY)
    {
        if (marker == null) return;

        // 進行度を0～1に変換
        float progress = Mathf.InverseLerp(
            startY,
            goalY,
            currentY
        );

        // マーカーを上下に移動
        marker.anchorMin = new Vector2(0.5f, progress);
        marker.anchorMax = new Vector2(0.5f, progress);
        marker.anchoredPosition = Vector2.zero;
    }
}
