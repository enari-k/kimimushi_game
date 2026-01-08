using UnityEngine;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    public EnemyData data { get; private set; }
    public int currentHP { get; private set; }
    public int currentBreakGauge { get; private set; }
    public bool isBroken { get; set; } = false;
    public bool justBroken { get; set; } = false;
    public int turnCount { get; set; } = 0;
    public int rageStacks = 0;
    private int currentBreakGaugeMax;
    private Animator animator;
    public bool justBrokenThisTurn = false; // ←追加


    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Setup(EnemyData enemyData)
    {
        data = enemyData;
        currentHP = data.maxHp;
        currentBreakGauge = data.breakGaugeMax;
        currentBreakGaugeMax = data.breakGaugeMax;
    }

    public void TakeDamage(int damage) 
    {
        if (data.gimmick == GimmickType.AbsoluteArmor && !isBroken)
        {
            damage = 1;
        }
        currentHP -= damage;
        if (currentHP < 0) currentHP = 0;
        if (animator != null) animator.SetTrigger("TakeDamage");
        BattleManager.instance.uiController.UpdateEnemyUI(this);
    }

    public bool ReduceBreakGauge(int amount) 
    {
        if (isBroken) return false;
        currentBreakGauge -= amount;
        if (currentBreakGauge <= 0)
        {
            currentBreakGauge = 0;
            isBroken = true;
            justBroken = true;
            justBrokenThisTurn = true; 
            if (animator != null) animator.SetTrigger("BreakStart");
            BattleManager.instance.uiController.UpdateEnemyUI(this);
            return true;
        }
        BattleManager.instance.uiController.UpdateEnemyUI(this);
        return false;
    }
    
    public void RecoverFromBreak()
    {
        if (data.gimmick == GimmickType.AdaptiveBreak)
        {
            currentBreakGaugeMax = (int)(currentBreakGaugeMax * 1.5f);
        }
        isBroken = false;
        currentBreakGauge = currentBreakGaugeMax;
        if (animator != null) animator.SetTrigger("BreakRecover");
        BattleManager.instance.uiController.UpdateEnemyUI(this);
    }

public IEnumerator PerformActionSequence(EnemyAction action)
{
    // このメソッドの役割はアニメーションを再生するだけです。
    if (animator != null && !string.IsNullOrEmpty(action.animationTrigger))
    {
        animator.SetTrigger(action.animationTrigger);
    }

    // ==========================================================
    //
    // 以下の処理はすべて BattleManager が担当するため、
    // EnemyController からは完全に削除します。
    //
    // - 回避リングの開始指示 (StartEvadeRing)
    // - リードインの待機 (WaitForSeconds)
    // - 回避判定 (CheckEvadeRingInput)
    // - ダメージ処理 (TakeDamage)
    //
    // ==========================================================

    // アニメーションのトリガーを引いたら、このコルーチンの役割は終わりです。
    yield break;
}


    // 待機時間は従来通り
    public void HandleRage(bool isDemonSkill)
    {
        if (data.gimmick == GimmickType.Rage && isDemonSkill)
        {
            rageStacks++;
        }
    }
    
    public void RegenerateHP()
    {
        currentHP = data.maxHp;
        BattleManager.instance.uiController.UpdateEnemyUI(this);
    }

    public IEnumerator PlayDefeatSequence()
    {
        if (animator != null) animator.SetTrigger("Defeat");
        yield return new WaitForSeconds(1.5f);
        gameObject.SetActive(false);
    }

    public void ForceBreak()
    {
        if (isBroken) return;
        currentBreakGauge = 0;
        isBroken = true;
        justBroken = true;
        justBrokenThisTurn = true;
        if (animator != null) animator.SetTrigger("BreakStart");
        BattleManager.instance.uiController.UpdateEnemyUI(this);
    }
}