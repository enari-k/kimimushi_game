using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SceneFader : MonoBehaviour
{
    [Header("UI用のカーテン")]
    public Image fadeImage; 

    [Header("舞台セット用のカーテン")]
    public SpriteRenderer fadeSprite; // <<< 新しく追加！

    public float defaultFadeTime = 1.0f;

    void Awake()
    {
        // <<< ここを更新！ >>>
        // シーンが始まる前に、両方のカーテンを完全に不透明にする
        SetAlpha(1f);
    }

    // BattleManagerなど、外部の監督から呼ばれるための命令
    public IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        float timer = 0f;
        while (timer < duration)
        {
            float alpha = Mathf.Lerp(startAlpha, endAlpha, timer / duration);
            SetAlpha(alpha); // 両方のカーテンの透明度を同時に変更
            timer += Time.deltaTime;
            yield return null;
        }
        SetAlpha(endAlpha);
    }

    // <<< 新しい関数を追加！ >>>
    // UIとSprite、両方の透明度を一度に設定するためのヘルパー関数
    private void SetAlpha(float alpha)
    {
        if (fadeImage != null)
        {
            Color imageColor = fadeImage.color;
            imageColor.a = alpha;
            fadeImage.color = imageColor;
        }

        if (fadeSprite != null)
        {
            Color spriteColor = fadeSprite.color;
            spriteColor.a = alpha;
            fadeSprite.color = spriteColor;
        }
    }
}
