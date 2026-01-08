using UnityEngine;
using UnityEngine.Video;

// このスクリプトをアタッチしたGameObjectに、自動的にVideoPlayerコンポーネントを追加する
[RequireComponent(typeof(VideoPlayer))]
public class CustomVideoPlayer : MonoBehaviour
{
    // VideoPlayerコンポーネントを格納する変数
    private VideoPlayer videoPlayer;

    void Awake()
    {
        // GameObjectにアタッチされているVideoPlayerコンポーネントを取得
        videoPlayer = GetComponent<VideoPlayer>();
    }

    // Fungusから呼び出すための公開メソッド
    // 引数として再生したい動画クリップを受け取る
    public void PlayVideo(VideoClip clipToPlay)
    {
        // 再生するクリップが指定されていなければ何もしない
        if (clipToPlay == null)
        {
            Debug.LogError("再生するVideoClipが指定されていません。");
            return;
        }

        // VideoPlayerに再生したいクリップを設定
        videoPlayer.clip = clipToPlay;
        
        // 動画を再生
        videoPlayer.Play();
    }

    // 動画を停止するためのメソッド
    public void StopVideo()
    {
        videoPlayer.Stop();
    }
}