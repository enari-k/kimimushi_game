using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    public static BattleManager instance;
    public enum BattleState { START, PLAYERTURN, ENEMYTURN, ACTION, WIN, LOSE, EVENT }
    public BattleState currentState;

    [Header("データ")]
    public EnemyData[] enemyStageData;

    [Header("プレハブ")]
    public GameObject playerPrefab;

    [Header("シーン内オブジェクト")]
    public Transform playerSpawnPoint;
    public Transform enemySpawnPoint;
    public Transform playerBattlePosition;
    public Transform enemyBattlePosition;
    public BattleUIController uiController;
    public GameManagerCaller caller;
    public SceneFader sceneFader;

    public PlayerController player;
    private EnemyController enemy;

    public bool wasEnemyBrokenBeforePlayerTurn { get; private set; } = false;

    void Awake() { instance = this; }
    void Start() { currentState = BattleState.START; StartCoroutine(SetupBattle()); }
    public PlayerController GetPlayer() { return player; }
    public EnemyController GetEnemy() { return enemy; }

    IEnumerator SetupBattle()
{
    int stageIndex = GameManager.instance.progress.currentStageIndex;
    EnemyData currentEnemyData = enemyStageData[stageIndex];

    GameObject playerObj = Instantiate(playerPrefab, playerSpawnPoint.position, Quaternion.identity);
    player = playerObj.GetComponent<PlayerController>();
    
    GameObject enemyObj = Instantiate(currentEnemyData.battlePrefab, enemySpawnPoint.position, Quaternion.identity);
    enemy = enemyObj.GetComponent<EnemyController>();
    enemy.Setup(currentEnemyData);

    // 難易度反映
    ApplyDifficultySettings(GameManager.instance.progress.currentDifficulty);

    // ★ Human/Demon固定処理を追加 ★
    if (stageIndex == 0)
    {
        player.isDemonForm = false;  // Human固定
        player.isOvercharged = false;
    }
    else if (stageIndex == 1)
    {
        player.isDemonForm = true;   // Demon固定
        player.isOvercharged = false;
    }

    uiController.SetupUI(player, enemy);
    
    yield return StartCoroutine(sceneFader.Fade(1f, 0f, sceneFader.defaultFadeTime));
    yield return StartCoroutine(AnimateCharacterIn(player.transform, playerBattlePosition));
    yield return StartCoroutine(AnimateCharacterIn(enemy.transform, enemyBattlePosition));
    yield return StartCoroutine(uiController.AnimateAllUIIn());

    uiController.ShowMessage("戦闘開始！");
    yield return new WaitForSeconds(1.5f);
    
    StartPlayerTurn();
}
    
    private IEnumerator AnimateCharacterIn(Transform character, Transform targetPos) 
    {
        float duration = 0.5f;
        float timer = 0f;
        Vector3 startPos = character.position;
        while(timer < duration)
        {
            character.position = Vector3.Lerp(startPos, targetPos.position, timer / duration);
            timer += Time.deltaTime;
            yield return null;
        }
        character.position = targetPos.position;
    }

    void ApplyDifficultySettings(GameProgress.Difficulty difficulty) 
    {
        int startingHP = 20;
        switch (difficulty)
        {
            case GameProgress.Difficulty.Easy: startingHP = 30; break;
            case GameProgress.Difficulty.Normal: startingHP = 20; break;
            case GameProgress.Difficulty.Hard: startingHP = 15; break;
        }
        player.Setup(startingHP);
    }

    void Update() 
    { 
        if (currentState == BattleState.PLAYERTURN)
        {
            HandlePlayerInput();
        }
        else if (currentState == BattleState.LOSE) 
        {
            HandleGameOverInput();
        }
    }

void HandlePlayerInput()
{
    int stageIndex = GameManager.instance.progress.currentStageIndex;

    // ★ Stage0と1では切り替え禁止 ★
    if (stageIndex > 1 && Input.GetKeyDown(KeyCode.S)) 
    {
        player.isDemonForm = !player.isDemonForm;
        player.isOvercharged = false;
        uiController.UpdateCommandGuide(player);
        return;
    }

    string actionType = "";

    if (player.isDemonForm)
    {
        if (Input.GetKeyDown(KeyCode.W)) { actionType = "DemonAttack"; }
        else if (Input.GetKeyDown(KeyCode.D)) { actionType = "DemonSkill1"; }
        else if (Input.GetKeyDown(KeyCode.A)) { actionType = "DemonSkill2"; }
    }
    else
    {
        if (Input.GetKeyDown(KeyCode.W)) { actionType = "HumanAttack"; }
        else if (Input.GetKeyDown(KeyCode.D)) { actionType = "HumanSkill1"; }
        else if (Input.GetKeyDown(KeyCode.A)&&(stageIndex!=0)) { actionType = "HumanSkill2"; }
    }

    if (actionType != "")
    {
        InitiatePlayerAction(actionType);
    }
}

    
    void InitiatePlayerAction(string actionType) 
    {
        if (currentState != BattleState.PLAYERTURN) return;
        currentState = BattleState.ACTION;
        uiController.SetCommandGuideActive(false);
        player.PerformAction(actionType, enemy);
    }

    void StartPlayerTurn() 
    {
        currentState = BattleState.PLAYERTURN;
        wasEnemyBrokenBeforePlayerTurn = enemy.isBroken;
        uiController.ShowMessage("プレイヤーのターン");
        uiController.SetCommandGuideActive(true);
        uiController.SetEvadeInfoActive(false);
        uiController.UpdateCommandGuide(player);
    }

    public void PlayerActionFinished() 
    {
        if (enemy.currentHP <= 0)
        {
            currentState = BattleState.WIN;
            StartCoroutine(WinCoroutine());
        }
        else
        {
            currentState = BattleState.ENEMYTURN;
            StartCoroutine(EnemyTurnCoroutine());
        }
    }

    IEnumerator EnemyTurnCoroutine()
    {
        uiController.SetCommandGuideActive(false);
        uiController.ShowMessage("敵のターン");
        yield return new WaitForSeconds(1.5f);

        if (enemy.isBroken)
        {
            if (wasEnemyBrokenBeforePlayerTurn)
            {
                uiController.ShowMessage(enemy.data.enemyName + "は体勢を立て直した！");
                enemy.RecoverFromBreak();
                yield return new WaitForSeconds(1.5f);
            }
            else
            {
                uiController.ShowMessage(enemy.data.enemyName + "は動けない！");
                yield return new WaitForSeconds(1.5f);
            }
        }
        else
        {
            if (enemy.data.gimmick == GimmickType.Regeneration && enemy.turnCount > 0 && enemy.turnCount % 5 == 0)
            {
                uiController.ShowMessage(enemy.data.enemyName + "が大回復の詠唱を始めた！");
                yield return StartCoroutine(enemy.PerformActionSequence(new EnemyAction { type = EnemyAction.ActionType.Charge }));
                enemy.RegenerateHP();
            }

            EnemyAction action = enemy.data.actions[enemy.turnCount % enemy.data.actions.Count];
            enemy.turnCount++;
            uiController.ShowMessage(action.message);
            
            StartCoroutine(enemy.PerformActionSequence(action));
            
            if (action.type == EnemyAction.ActionType.Attack)
            {
                
                uiController.SetEvadeInfoActive(true);
                yield return new WaitForSeconds(action.animationLeadIn);

                // ★変更後：UIコントローラーにリングの開始を指示★
                // animationLeadIn: リングが動き出すまでの待機時間
                // evadeWindow: リングが0から1になるまでの時間
                uiController.StartEvadeRing(action.animationLeadIn, action.evadeWindow);

                // animationLeadInの時間だけ待機してから、回避入力受付を開始
                yield return new WaitForSeconds(action.animationLeadIn);

                string evadeResult = "Fail";
                // JustEvadeCoroutineには回避受付時間(evadeWindow)を渡す
                yield return StartCoroutine(JustEvadeCoroutine(action.evadeWindow, (result) => { evadeResult = result; }));
                
                if (evadeResult == "Fail")
                {
                    int finalDamage = action.damage + enemy.rageStacks;
                    player.TakeDamage(finalDamage);
                }
                else
                {
                    // 成功メッセージはJustEvadeCoroutine内で表示されるため、ここでは不要
                    // uiController.ShowMessage("回避成功！");
                }
            }
            else
            {
                yield return new WaitForSeconds(1.5f); // Chargeモーションなどを待つ
            }
        }
        
        if (player.currentHP <= 0)
        {
            currentState = BattleState.LOSE;
            StartCoroutine(LoseCoroutine());
        }
        else
        {
            StartPlayerTurn();
        }
    }
    
IEnumerator JustEvadeCoroutine(float window, System.Action<string> onResult)
{
    float timer = 0f;
    string result = "Fail"; // デフォルトはタイムアップによる失敗
    bool inputReceived = false;

        // window秒間、プレイヤーの入力を待ち受ける
        while (timer < window && !inputReceived)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                inputReceived = true; // 入力があったのでループを抜ける

                // ★UIコントローラーに判定を問い合わせる★
                result = uiController.GetEvadeRingResult();

                if (result == "Fail")
                {
                    // 早すぎたり遅すぎたりした場合のメッセージ
                    uiController.ShowMessage("タイミングが違う！");
                }
            }

            timer += Time.deltaTime;
            yield return null;
        
    }
    
    // --- ループ後の処理 ---

    // 成功時（Perfect or Just）の演出
    if (result != "Fail")
    {
        player.PlayDodgeAnimation();
        // 成功音やフィードバックイメージの表示
        if(BattleSFXManager.instance != null)
        {
            BattleSFXManager.instance.PlaySound(BattleSFXManager.instance.evadeSuccessClip);
        }
        uiController.ShowFeedbackImage(result); 
    }
    uiController.SetEvadeInfoActive(false);

    // ★重要★ リングの終了処理はBattleUIControllerのEvadeRingRoutineに任せる
        // このコルーチンではUIの表示/非表示を直接操作しない

        // 最終的な結果をEnemyTurnCoroutineに返す
        onResult(result);
}
    IEnumerator WinCoroutine()
    {
        currentState = BattleState.WIN;
        uiController.SetCommandGuideActive(false);
        uiController.SetEvadeInfoActive(false);
        
        yield return StartCoroutine(enemy.PlayDefeatSequence());

        player.PlayVictoryAnimation();
        BattleSFXManager.instance.PlaySound(BattleSFXManager.instance.victoryFanfare);
        uiController.ShowMessage(enemy.data.enemyName + "を倒した！");
        yield return new WaitForSeconds(3.0f);
        caller.CallGoToNextAdvScene();
    }

    IEnumerator LoseCoroutine()
    {
        uiController.SetCommandGuideActive(false);
        uiController.SetEvadeInfoActive(false);
        yield return StartCoroutine(player.PlayDefeatSequence());
        uiController.ShowGameOverUI();
    }

    void HandleGameOverInput()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {
            GameManager.instance.RetryBattle();
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            GameManager.instance.ReturnToTitle();
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            if (GameManager.instance.progress.currentDifficulty == GameProgress.Difficulty.Hard)
            {
                GameManager.instance.progress.currentDifficulty = GameProgress.Difficulty.Normal;
            }
            else
            {
                GameManager.instance.progress.currentDifficulty = GameProgress.Difficulty.Easy;
            }
            GameManager.instance.RetryBattle();
        }
    }
}