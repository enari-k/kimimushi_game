using UnityEngine;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
public class SeamlessVideoPlayer : MonoBehaviour
{
    private VideoPlayer videoPlayer;
    private VideoClip nextClipToPlay;

    void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        // Prepare（準備）が完了したときに、OnPrepareCompletedメソッドを呼び出すように設定
        videoPlayer.prepareCompleted += OnPrepareCompleted;
    }

    // Fungusからこのメソッドを呼び出す
    public void PrepareNextVideo(VideoClip nextClip)
    {
        if (nextClip == null) return;
        
        nextClipToPlay = nextClip;
        videoPlayer.clip = nextClipToPlay;
        
        // 次の動画の準備を開始する
        videoPlayer.Prepare();
    }

    // 準備が完了したときに自動的に呼び出されるメソッド
    void OnPrepareCompleted(VideoPlayer source)
    {
        // 準備が完了したら、再生を開始する
        source.Play();
    }
}