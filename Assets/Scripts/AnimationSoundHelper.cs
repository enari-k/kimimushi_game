using UnityEngine;

public class AnimationSoundHelper : MonoBehaviour
{
    // このスクリプトは、キャラクターにアタッチされたAudioSourceを自動で見つけます
    private AudioSource audioSource;

    void Awake()
    {
        // 自分自身にアタッチされているAudioSourceを取得。なければ追加する。
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    /// <summary>
    /// Unityのアニメーションイベントから、この命令を呼び出します。
    /// </summary>
    /// <param name="clip">再生したい効果音ファイル</param>
    public void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}