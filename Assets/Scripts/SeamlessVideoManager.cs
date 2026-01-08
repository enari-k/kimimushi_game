using UnityEngine;
using UnityEngine.Video;

public class SeamlessVideoManager : MonoBehaviour
{
    public VideoPlayer playerA;
    public VideoPlayer playerB;

    private VideoPlayer currentPlayer;
    private VideoPlayer nextPlayer;

    void Start()
    {
        // 初期状態の設定
        currentPlayer = playerA;
        nextPlayer = playerB;

        // 再生終了時に次のクリップの準備をするように設定
        currentPlayer.loopPointReached += PrepareNext;
        nextPlayer.loopPointReached += PrepareNext;
    }

    // Fungusから最初に呼び出す
    public void PlayInitialVideo(VideoClip clip)
    {
        // 最初の動画を再生
        currentPlayer.clip = clip;
        currentPlayer.Play();
    }
    
    // Fungusから2番目以降の動画を再生する際に呼び出す
    public void PlayNextVideo(VideoClip nextClip)
    {
        // 次のプレイヤーにクリップをセットしてプリロードを開始
        nextPlayer.clip = nextClip;
        nextPlayer.Prepare();
    }

    // 現在の動画の再生が（ほぼ）終了したときに自動で呼び出される
    private void PrepareNext(VideoPlayer source)
    {
        // 再生が完了したのが現在アクティブなプレイヤーだったら
        if (source == currentPlayer)
        {
            // 次のプレイヤー（プリロード済み）を再生
            nextPlayer.Play();
            
            // プレイヤーの役割を交代する
            var temp = currentPlayer;
            currentPlayer = nextPlayer;
            nextPlayer = temp;
        }
    }
}