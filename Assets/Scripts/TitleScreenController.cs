using UnityEngine;
using UnityEngine.UI;
using System.Collections; // コルーチンを使うために必須

public class TitleScreenController : MonoBehaviour
{
    [Header("UI要素")]
    public GameObject questionObject;     // 問いかけとPressAnyKeyを両方含む親オブジェクト
    public GameObject pressAnyKeyImage;   // 点滅させる「Press Any Key」の画像オブジェクト
    public GameObject difficultySelectUI;
    public GameObject normalSelectImage; 
    public GameObject hardSelectImage;   

    [Header("サウンド設定")]
    public AudioSource bgmSource;      
    public AudioSource seSource;       
    public AudioClip titleBGM;         
    public AudioClip anyKeySE;         
    public AudioClip difficultySelectSE; 

    private enum TitleState { Question, DifficultySelect }
    private TitleState currentState;

    private bool isTransitioning = false; 
    private Coroutine blinkCoroutine; // 点滅コルーチンの参照を保持するための変数

    void Start()
    {
        currentState = TitleState.Question;
        questionObject.SetActive(true);
        difficultySelectUI.SetActive(false);

        if (pressAnyKeyImage != null)
        {
            // 点滅を開始し、その処理の参照を保持しておく
            blinkCoroutine = StartCoroutine(BlinkObject(pressAnyKeyImage));
        }

        if (bgmSource != null && titleBGM != null)
        {
            bgmSource.clip = titleBGM;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    void Update()
    {
        if (isTransitioning) return;

        switch (currentState)
        {
            case TitleState.Question:
                if (Input.anyKeyDown)
                {
                    isTransitioning = true; // 連続入力を防ぐ
                    StartCoroutine(ShowDifficultySelect());
                }
                break;

            case TitleState.DifficultySelect:
                if (Input.GetKeyDown(KeyCode.A))
                {
                    StartCoroutine(SelectDifficulty(GameProgress.Difficulty.Normal, normalSelectImage));
                }
                if (Input.GetKeyDown(KeyCode.D))
                {
                    StartCoroutine(SelectDifficulty(GameProgress.Difficulty.Hard, hardSelectImage));
                }
                break;
        }
    }
    
    // <<< ここの演出フローを全面的に更新しました！ >>>
    private IEnumerator ShowDifficultySelect()
    {
        // 1. これまでのゆっくりとした点滅を停止させる
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
        }
        // 点滅開始前に、必ず表示状態にしておく
        pressAnyKeyImage.SetActive(true);

        // 2. SEを再生する
        seSource.PlayOneShot(anyKeySE);
        
        // 3. 「Press Any Key」の画像を素早く点滅させる
        StartCoroutine(FlashObject(pressAnyKeyImage, 5, 0.05f)); // 5回、0.05秒間隔で高速点滅

        // 4. SEの再生が終わるのを待つ
        yield return new WaitForSeconds(anyKeySE.length);

        // 5. UIを切り替える
        questionObject.SetActive(false);
        pressAnyKeyImage.SetActive(false); // <<< 修正点：ここで明示的に非表示にします
        difficultySelectUI.SetActive(true);
        // TODO: ここに難易度UIが左右から入ってくるアニメーションを追加

        // 6. 状態を更新し、入力受付を再開
        currentState = TitleState.DifficultySelect;
        isTransitioning = false;
    }

    // 難易度を決定し、ゲームを開始する演出コルーチン
    private IEnumerator SelectDifficulty(GameProgress.Difficulty difficulty, GameObject targetObject)
    {
        isTransitioning = true; 

        bgmSource.Stop();
        seSource.PlayOneShot(difficultySelectSE);
        StartCoroutine(FlashObject(targetObject, 3, 0.1f));
        yield return new WaitForSeconds(difficultySelectSE.length);
        GameManager.instance.StartGame(difficulty);
    }

    // 「Press Any Key」をゆっくり点滅させるためのコルーチン
    private IEnumerator BlinkObject(GameObject obj)
    {
        // この処理は外部から停止されるので、無限ループでOK
        while (true) 
        {
            obj.SetActive(true);
            yield return new WaitForSeconds(0.7f);
            obj.SetActive(false);
            yield return new WaitForSeconds(0.5f);
        }
    }

    // オブジェクトを素早く点滅させるためのコルーチン
    private IEnumerator FlashObject(GameObject obj, int flashCount, float interval)
    {
        for (int i = 0; i < flashCount; i++)
        {
            obj.SetActive(false);
            yield return new WaitForSeconds(interval);
            obj.SetActive(true);
            yield return new WaitForSeconds(interval);
        }
    }
}
