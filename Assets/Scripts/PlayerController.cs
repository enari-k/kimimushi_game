using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("ステータス")]
    public int maxHP;
    public int currentHP;
    public int humanAttackCount = 3;

    [Header("クリティカル設定")]
    [Range(0f, 1f)]
    public float criticalChance = 1.0f;
    public float criticalMultiplier = 0.1f;

    [Header("状態")]
    public bool isDemonForm = false;
    public bool isOvercharged = false;

    private Animator animator;
    private bool isAnimating = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }
    
    public void Setup(int startingHP)
    {
        maxHP = startingHP;
        currentHP = maxHP;
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        if (currentHP < 0) currentHP = 0;
        if (animator != null) animator.SetTrigger("TakeDamage");
        BattleSFXManager.instance.PlaySound(BattleSFXManager.instance.takeDamageClip);
        BattleManager.instance.uiController.UpdatePlayerUI(this);
    }
    
    public void PerformAction(string actionType, EnemyController target)
    {
        StartCoroutine(ActionCoroutine(actionType, target));
    }

    private IEnumerator ActionCoroutine(string actionType, EnemyController target)
    {
        int totalDamage = 0;
        int totalBreakReduction = 0;
        int gaugeChange = 0;
        bool didCritical = false;

        switch (actionType)
        {
            case "HumanAttack":
                if (target == null) break;
                for (int i = 0; i < humanAttackCount; i++)
                {
                    if (animator != null) animator.SetTrigger("Attack");
                    BattleSFXManager.instance.PlaySound(BattleSFXManager.instance.playerAttackClip);
                    totalDamage += 1;
                    totalBreakReduction += 1;
                    yield return new WaitForSeconds(0.3f); 
                }
                if (Random.value < criticalChance)
                {
                    totalDamage = Mathf.RoundToInt(totalDamage * criticalMultiplier);
                    didCritical = true;
                }
                break;

            case "HumanSkill1": // Blade Dance
                if (animator != null) animator.SetTrigger("Skill1");
                BattleSFXManager.instance.PlaySound(BattleSFXManager.instance.playerSkillClip);
                humanAttackCount++;
                yield return new WaitForSeconds(1.0f);
                break;

            case "HumanSkill2": // Recollection
                if (animator != null) animator.SetTrigger("Skill2");
                BattleSFXManager.instance.PlaySound(BattleSFXManager.instance.playerSkillClip);
                GameManager.instance.progress.demonGauge -= 2;
                if (GameManager.instance.progress.demonGauge < 0) GameManager.instance.progress.demonGauge = 0;
                yield return new WaitForSeconds(1.0f);
                break;
            
            case "DemonAttack": // Assault or Annihilation
                if (target == null) break;
                if (isOvercharged)
                {
                    if (animator != null) animator.SetTrigger("DemonSkill1");
                    totalDamage = 60;
                    totalBreakReduction += 1;
                    gaugeChange = 4;
                    isOvercharged = false;
                    target.HandleRage(true);
                    yield return new WaitForSeconds(1.5f);
                    if (Random.value < criticalChance * 3)
                    {
                        totalDamage = Mathf.RoundToInt(totalDamage * criticalMultiplier);
                        didCritical = true;
                    }
                }
                else
                {
                    if (animator != null) animator.SetTrigger("DemonAttack");
                    totalDamage = 20;
                    gaugeChange = 4;
                    totalBreakReduction += 1;
                    target.HandleRage(true);
                    yield return new WaitForSeconds(1.2f);
                    if (Random.value < criticalChance)
                    {
                        totalDamage = Mathf.RoundToInt(totalDamage * criticalMultiplier);
                        didCritical = true;
                    }
                }
                if (!didCritical) BattleSFXManager.instance.PlaySound(BattleSFXManager.instance.demonAttackClip);
                break;

            case "DemonSkill1": // Overcharge
                if (isOvercharged) { isOvercharged = false; }
                else
                {
                    if (animator != null) animator.SetTrigger("Skill2");
                    BattleSFXManager.instance.PlaySound(BattleSFXManager.instance.playerSkillClip);
                    isOvercharged = true;
                    totalBreakReduction += 1;
                    gaugeChange = 5;
                }
                yield return new WaitForSeconds(1.0f);
                break;

            case "DemonSkill2": // Devour
                if (animator != null) animator.SetTrigger("Skill2");
                BattleSFXManager.instance.PlaySound(BattleSFXManager.instance.playerSkillClip);
                currentHP = maxHP; gaugeChange = 3;
                if(target != null) target.HandleRage(true);
                yield return new WaitForSeconds(1.0f);
                break;
        }

        GameManager.instance.progress.demonGauge += gaugeChange;
        
        if (didCritical && target != null)
        {
            BattleManager.instance.uiController.ShowFeedbackImage("Critical");
            BattleSFXManager.instance.PlaySound(BattleSFXManager.instance.criticalHitClip);
            target.ForceBreak();
            yield return new WaitForSeconds(1.0f);
        }

        // ダメージ確定処理
if (totalDamage > 0 && target != null)
{
    // クリティカルでブレイクさせた場合は ×1.2 のみ
    if (target.isBroken && !(didCritical && target.justBroken))
    {
        totalDamage *= 2;
    }

    target.TakeDamage(totalDamage);
    yield return new WaitForSeconds(0.5f);
}

        if (totalBreakReduction > 0 && !didCritical && target != null)
        {
            bool isNewlyBroken = target.ReduceBreakGauge(totalBreakReduction);
            if (isNewlyBroken)
            {
                BattleManager.instance.uiController.ShowFeedbackImage("Break");
                BattleSFXManager.instance.PlaySound(BattleSFXManager.instance.breakClip);
                yield return new WaitForSeconds(1.0f);
            }
        }
        
        BattleManager.instance.uiController.UpdateAllUI(this, target);
        BattleManager.instance.PlayerActionFinished();
    }

    public void PlayDodgeAnimation() 
    {
        if (!isAnimating)
        {
            StartCoroutine(DodgeAnimationCoroutine());
        }
    }

    private IEnumerator DodgeAnimationCoroutine() 
    {
        isAnimating = true;
        Vector3 startPos = transform.position;
        Vector3 dodgePos = startPos + new Vector3(-0.8f, 0f, 0);
        float durationToDodge = 0.1f;
        float durationToReturn = 0.2f;
        float timer = 0f;
        while (timer < durationToDodge)
        {
            transform.position = Vector3.Lerp(startPos, dodgePos, timer / durationToDodge);
            timer += Time.deltaTime;
            yield return null;
        }
        transform.position = dodgePos;
        timer = 0f;
        while (timer < durationToReturn)
        {
            transform.position = Vector3.Lerp(dodgePos, startPos, timer / durationToReturn);
            timer += Time.deltaTime;
            yield return null;
        }
        transform.position = startPos;
        isAnimating = false;
        yield break;
    }

    public void PlayVictoryAnimation() 
    {
        if (animator != null) animator.SetTrigger("Victory");
    }

    public IEnumerator PlayDefeatSequence() 
    {
        if (animator != null) animator.SetTrigger("Defeat");
        yield return new WaitForSeconds(2.0f);
    }
}