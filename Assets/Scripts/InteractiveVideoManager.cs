using UnityEngine;
using UnityEngine.Video;
using System.Collections;

public class DirectCameraVideoManager : MonoBehaviour
{
    [Header("ビデオプレイヤー")]
    public VideoPlayer playerA;
    public VideoPlayer playerB;

    [Header("出力先のカメラ")]
    public Camera mainCamera; // 映像を映し出すカメラ

    private VideoPlayer currentPlayer;
    private VideoPlayer nextPlayer;
    private Coroutine loopCoroutine;

    void Start()
    {
        // 初期状態を定義
        currentPlayer = playerA;
        nextPlayer = playerB;

        // 起動時はAだけを有効にし、Bは無効にしておく
        currentPlayer.enabled = true;
        nextPlayer.enabled = false;
    }

    // --- Fungusから呼び出す命令 ---

    public void PrepareNextVideo(VideoClip nextClip)
    {
        // 次のプレイヤーを裏で有効にして準備させる
        nextPlayer.enabled = true; 
        nextPlayer.clip = nextClip;
        nextPlayer.isLooping = false;
        nextPlayer.Prepare();
    }

    public void SwitchToPreparedVideo()
    {
        if (loopCoroutine != null) StopCoroutine(loopCoroutine);

        // 次のプレイヤーを有効化して再生
        nextPlayer.enabled = true;
        nextPlayer.Play();

        // 現在のプレイヤーは無効化する
        currentPlayer.enabled = false;
        
        // プレイヤーの役割を交代
        var tempPlayer = currentPlayer;
        currentPlayer = nextPlayer;
        nextPlayer = tempPlayer;
    }
    
    public void SetCurrentVideoToLoopAfterFinish(VideoClip loopClip)
    {
        if (loopCoroutine != null) StopCoroutine(loopCoroutine);
        loopCoroutine = StartCoroutine(SwitchToLoopCoroutine(loopClip));
    }

    public void StartSceneWithVideo(VideoClip initialClip)
    {
        // 念のためリセット
        if (loopCoroutine != null) StopCoroutine(loopCoroutine);
        playerA.Stop();
        playerB.Stop();
        
        // 役割を初期状態に戻す
        currentPlayer = playerA;
        nextPlayer = playerB;
        currentPlayer.enabled = true;
        nextPlayer.enabled = false;

        StartCoroutine(PrepareAndPlayInitial(initialClip));
    }

    // --- 内部処理 ---
    private IEnumerator PrepareAndPlayInitial(VideoClip clip)
    {
        currentPlayer.clip = clip;
        currentPlayer.isLooping = false;
        currentPlayer.Prepare();
        
        while (!currentPlayer.isPrepared) yield return null;
        
        currentPlayer.Play();
    }

    private IEnumerator SwitchToLoopCoroutine(VideoClip loopClip)
    {
        VideoPlayer oneShotPlayer = currentPlayer;
        VideoPlayer loopPlayer = nextPlayer;

        float prepareBufferSeconds = 0.5f;
        double prepareStartTime = oneShotPlayer.length - prepareBufferSeconds;
        if (prepareStartTime < 0) prepareStartTime = 0;

        while (oneShotPlayer.time < prepareStartTime) yield return null;

        // ループ用プレイヤーを有効にして準備
        loopPlayer.enabled = true;
        loopPlayer.clip = loopClip;
        loopPlayer.isLooping = true;
        loopPlayer.Prepare();

        while (oneShotPlayer.isPlaying) yield return null;
        while (!loopPlayer.isPrepared) yield return null;
        
        // ループ動画に切り替え
        loopPlayer.Play();
        oneShotPlayer.enabled = false;

        currentPlayer = loopPlayer;
        nextPlayer = oneShotPlayer;
    }
}