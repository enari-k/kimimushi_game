using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class BattleUIController : MonoBehaviour
{
    [Header("アニメーションさせるUIパネル")]
    public GameObject playerInfoPanel;
    public GameObject enemyUIPanel;
    public GameObject commandUIParent;

    [Header("プレイヤーUI")]
    public Slider playerHPSlider;
    public TextMeshProUGUI playerHPText;
    public Slider demonGaugeSlider;
    public TextMeshProUGUI demonGaugeText;

    [Header("敵UI")]
    public TextMeshProUGUI enemyNameText;
    public Slider enemyHPSlider;
    public TextMeshProUGUI enemyHPText;
    public TextMeshProUGUI enemyBreakText;

    [Header("コマンドUI")]
    public CanvasGroup commandUICanvasGroup;
    public GameObject humanCommandPanel;
    public GameObject demonCommandPanel;

    public GameObject stage1panel;

    public GameObject stage2panel;
    public TextMeshProUGUI humanAttackDescriptionText;

    [Header("その他")]
    public GameObject messagePanel;
    public TextMeshProUGUI messageText;
    public GameObject evadePrompt;
    public GameObject evadeInfoPanel;
    public GameObject gameOverPanel;

    public GameObject gameover1;

    public GameObject gameover2;

    public GameObject gameover3;

    public GameObject gameover4;

    public GameObject gameover5;

    [Header("フィードバック画像")]
    public GameObject perfectImage;
    public GameObject breakImage;
    public GameObject criticalImage;

    private Vector2 playerInfo_OnScreenPos;
    private Vector2 enemyInfo_OnScreenPos;
    private Vector2 commandUI_OnScreenPos;

    [Header("回避リングUI")]
    public Image evadeRingSlider;        // 円形スライダー
    public Image justWindowHighlightRing; // ジャスト回避範囲を可視化


    private Coroutine evadeRoutine;
    private float justStart;
    private float justEnd;
    void Awake()
    {
        RectTransform playerRect = playerInfoPanel?.GetComponent<RectTransform>();
        if (playerRect != null) playerInfo_OnScreenPos = playerRect.anchoredPosition;

        RectTransform enemyRect = enemyUIPanel?.GetComponent<RectTransform>();
        if (enemyRect != null) enemyInfo_OnScreenPos = enemyRect.anchoredPosition;

        RectTransform commandRect = commandUIParent?.GetComponent<RectTransform>();
        if (commandRect != null) commandUI_OnScreenPos = commandRect.anchoredPosition;
    }

    public void SetupUI(PlayerController player, EnemyController enemy)
    {
        RectTransform playerRect = playerInfoPanel?.GetComponent<RectTransform>();
        if (playerRect != null) playerRect.anchoredPosition = new Vector2(-800, playerInfo_OnScreenPos.y);

        RectTransform enemyRect = enemyUIPanel?.GetComponent<RectTransform>();
        if (enemyRect != null) enemyRect.anchoredPosition = new Vector2(800, enemyInfo_OnScreenPos.y);

        RectTransform commandRect = commandUIParent?.GetComponent<RectTransform>();
        if (commandRect != null) commandRect.anchoredPosition = new Vector2(commandUI_OnScreenPos.x, -500);

        playerHPSlider.maxValue = player.maxHP;
        demonGaugeSlider.maxValue = GameManager.instance.progress.maxDemonGauge;

        messagePanel.SetActive(false);
        evadePrompt.SetActive(false);
        if (evadeInfoPanel != null) evadeInfoPanel.SetActive(false);
        if (perfectImage != null) perfectImage.SetActive(false);
        if (breakImage != null) breakImage.SetActive(false);
        if (criticalImage != null) criticalImage.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (enemy != null)
        {
            enemyUIPanel.SetActive(true);
            enemyNameText.text = enemy.data.enemyName;
            enemyHPSlider.maxValue = enemy.data.maxHp;
        }
        else
        {
            enemyUIPanel.SetActive(false);
        }

        UpdateAllUI(player, enemy);
    }

    public IEnumerator AnimateAllUIIn()
    {
        RectTransform playerRect = playerInfoPanel?.GetComponent<RectTransform>();
        if (playerRect != null) StartCoroutine(SlideUI(playerRect, playerInfo_OnScreenPos, 0.4f));
        yield return new WaitForSeconds(0.1f);

        RectTransform enemyRect = enemyUIPanel?.GetComponent<RectTransform>();
        if (enemyRect != null) StartCoroutine(SlideUI(enemyRect, enemyInfo_OnScreenPos, 0.4f));
        yield return new WaitForSeconds(0.1f);

        RectTransform commandRect = commandUIParent?.GetComponent<RectTransform>();
        if (commandRect != null) StartCoroutine(SlideUI(commandRect, commandUI_OnScreenPos, 0.4f));

        yield return new WaitForSeconds(0.4f);
    }

    private IEnumerator SlideUI(RectTransform uiElement, Vector2 targetPos, float duration)
    {
        Vector2 startPos = uiElement.anchoredPosition;
        float timer = 0f;
        while (timer < duration)
        {
            float t = 1 - Mathf.Pow(1 - (timer / duration), 3);
            uiElement.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            timer += Time.deltaTime;
            yield return null;
        }
        uiElement.anchoredPosition = targetPos;
    }

    public void UpdateAllUI(PlayerController player, EnemyController enemy)
    {
        UpdatePlayerUI(player);
        if (enemy != null)
        {
            UpdateEnemyUI(enemy);
        }
        else
        {
            if (enemyUIPanel != null) enemyUIPanel.SetActive(false);
        }
        UpdateCommandGuide(player);
    }

    public void UpdatePlayerUI(PlayerController player)
    {
        playerHPSlider.value = player.currentHP;
        playerHPText.text = player.currentHP + " / " + player.maxHP;

        int gauge = GameManager.instance.progress.demonGauge;
        int maxGauge = GameManager.instance.progress.maxDemonGauge;
        demonGaugeSlider.value = gauge;
        demonGaugeText.text = gauge + " / " + maxGauge;
    }

    public void UpdateEnemyUI(EnemyController enemy)
    {
        enemyHPSlider.value = enemy.currentHP;
        enemyHPText.text = enemy.currentHP + " / " + enemy.data.maxHp;
        enemyBreakText.text = "ブレイク: " + enemy.currentBreakGauge + " / " + enemy.data.breakGaugeMax;
    }

    public void UpdateCommandGuide(PlayerController player)
    {
        if (humanCommandPanel == null || demonCommandPanel == null) return;
        int stageIndex = GameManager.instance.progress.currentStageIndex;
        humanCommandPanel.SetActive((stageIndex > 1)&&(!player.isDemonForm));
        demonCommandPanel.SetActive((stageIndex > 1)&&player.isDemonForm);
        stage1panel.SetActive(stageIndex == 0);
        stage2panel.SetActive(stageIndex == 1);

        if (!player.isDemonForm && humanAttackDescriptionText != null)
        {
            humanAttackDescriptionText.text = "" + player.humanAttackCount + "";
        }
    }

    public void SetCommandGuideActive(bool isActive)
    {
        StartCoroutine(FadeCanvasGroup(commandUICanvasGroup, isActive ? 1f : 0f, 0.2f));
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup cg, float targetAlpha, float duration)
    {
        if (cg == null) yield break;
        float startAlpha = cg.alpha;
        float timer = 0f;
        while (timer < duration)
        {
            cg.alpha = Mathf.Lerp(startAlpha, targetAlpha, timer / duration);
            timer += Time.deltaTime;
            yield return null;
        }
        cg.alpha = targetAlpha;
        cg.interactable = targetAlpha > 0;
        cg.blocksRaycasts = targetAlpha > 0;
    }

    public void SetEvadeInfoActive(bool isActive)
    {
        if (evadeInfoPanel != null) evadeInfoPanel.SetActive(isActive);
    }

    public void SetEvadePromptActive(bool isActive)
    {
        if (evadePrompt != null) evadePrompt.SetActive(isActive);
    }

    public void ShowMessage(string text)
    {
        if (messagePanel == null || messageText == null) return;
        messageText.text = text;
        messagePanel.SetActive(true);
    }

    public void HideMessage()
    {
        if (messagePanel != null) messagePanel.SetActive(false);
    }

    public void ShowGameOverUI()
    {
        if (gameOverPanel != null)
        {
            int stageIndex = GameManager.instance.progress.currentStageIndex;
            gameOverPanel.SetActive(true);
            if (stageIndex == 0)
            {
                gameover1.SetActive(true);
            }
            else if (stageIndex == 1)
            {
                gameover2.SetActive(true);
            }
            else if (stageIndex == 2)
            {
                gameover3.SetActive(true);
            }
            else if (stageIndex == 3)
            {
                gameover4.SetActive(true);
            }
            else if (stageIndex == 4)
            {
                gameover5.SetActive(true);
            }
        }
    }

    public void ShowFeedbackImage(string type)
    {
        GameObject targetImage = null;
        if (type == "Perfect" && perfectImage != null)
        {
            targetImage = perfectImage;
        }
        else if (type == "Break" && breakImage != null)
        {
            targetImage = breakImage;
        }
        else if (type == "Critical" && criticalImage != null)
        {
            targetImage = criticalImage;
        }

        if (targetImage != null)
        {
            StartCoroutine(AnimateFeedbackImage(targetImage));
        }
    }

    private IEnumerator AnimateFeedbackImage(GameObject imageObject)
    {
        imageObject.SetActive(true);
        RectTransform rect = imageObject.GetComponent<RectTransform>();

        float duration = 0.2f;
        float timer = 0f;
        while (timer < duration)
        {
            rect.localScale = Vector3.one * Mathf.Lerp(0.5f, 1.1f, timer / duration);
            timer += Time.deltaTime;
            yield return null;
        }
        rect.localScale = Vector3.one * 1.1f;

        rect.localScale = Vector3.one;
        yield return new WaitForSeconds(0.05f);

        yield return new WaitForSeconds(0.5f);

        duration = 0.3f;
        timer = 0f;
        CanvasGroup cg = imageObject.GetComponent<CanvasGroup>();
        if (cg == null) cg = imageObject.AddComponent<CanvasGroup>();

        while (timer < duration)
        {
            cg.alpha = Mathf.Lerp(1f, 0f, timer / duration);
            timer += Time.deltaTime;
            yield return null;
        }

        imageObject.SetActive(false);
        cg.alpha = 1f;
    }


    public void StartEvadeRing(float leadIn, float evadeWindow)
    {
        if (evadeRoutine != null)
        {
            StopCoroutine(evadeRoutine);
        }
        // 古いコルーチンがオブジェクトを非アクティブにする前に、新しいコルーチンを開始するために
        // 回避リングをアクティブにしておく
        if (evadeRingSlider != null) evadeRingSlider.gameObject.SetActive(true);
        if (justWindowHighlightRing != null) justWindowHighlightRing.gameObject.SetActive(true);

        evadeRoutine = StartCoroutine(EvadeRingRoutine(leadIn, evadeWindow));
    }

    private IEnumerator EvadeRingRoutine(float leadIn, float evadeWindow)
    {
        if (evadeRingSlider == null || justWindowHighlightRing == null) yield break;

        // ジャスト回避のタイミングを定義（ここでは固定値）

        float totalDuration = leadIn + evadeWindow + 0.2f;

        // fillAmount (0~1) に基づいてジャスト範囲を計算
        justStart = (leadIn + 0.2f) / totalDuration;
        justEnd = (leadIn + evadeWindow) / totalDuration;

        // --- ジャスト範囲ハイライトの設定 ---
        // 1. fillAmountで扇形の「大きさ」を設定
        justWindowHighlightRing.fillAmount = justEnd - justStart;

        // 2. transform.localEulerAnglesで「開始位置」を回転させて設定
        // Fill OriginがTopの場合、時計回りに回転させるためマイナスをつけます。
        float startAngle = justStart * 360f;
        justWindowHighlightRing.transform.localEulerAngles = new Vector3(0, 0, -startAngle);

        // --- スライダーを動かす ---
        float timer = 0f;
        while (timer < totalDuration)
        {
            // .value を .fillAmount に変更
            evadeRingSlider.fillAmount = Mathf.Clamp01(timer / totalDuration);
            timer += Time.deltaTime;
            yield return null;
        }

        evadeRingSlider.fillAmount = 1f;

        // 終了処理
        evadeRingSlider.gameObject.SetActive(false);
        justWindowHighlightRing.gameObject.SetActive(false);
        evadeRoutine = null;
    }

    /// <summary>
    /// プレイヤーが回避入力したとき判定
    /// </summary>
    public bool CheckEvadeRingInput()
    {
        if (evadeRingSlider == null || !evadeRingSlider.gameObject.activeSelf) return false;

        // .value を .fillAmount に変更
        float currentFill = evadeRingSlider.fillAmount;
        return (currentFill >= justStart && currentFill <= justEnd);
    }
    /// <summary>
    /// 回避リングの現在の状態で成功したか判定し、結果を文字列で返す
    /// </summary>
    /// <returns>"Perfect", "Just", "Fail" のいずれか</returns>
    public string GetEvadeRingResult()
    {
        if (evadeRingSlider == null || !evadeRingSlider.gameObject.activeSelf)
        {
            return "Fail";
        }

        float currentFill = evadeRingSlider.fillAmount;

        // justStartとjustEndはEvadeRingRoutine内で計算された値
        if (currentFill >= justStart && currentFill <= justEnd)
        {
            // ジャスト範囲内だった場合、さらにPerfectかどうかを判定
            // 例: ジャスト範囲の前半40%をPerfectとする
            float justWindowSize = justEnd - justStart;
            if (currentFill < justStart + justWindowSize * 0.4f)
            {
                return "Perfect";
            }
            else
            {
                return "Just";
            }
        }

        return "Fail"; // ジャスト範囲外
    }
}