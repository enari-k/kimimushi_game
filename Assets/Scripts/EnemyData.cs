using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class EnemyAction
{
    public enum ActionType { Attack, Charge }
    public ActionType type;
    public string message;
    public int damage;

    [Header("回避タイミング設定")]
    public float animationLeadIn = 1.0f;
    public float evadeWindow = 0.2f;

    [Header("アニメーション設定")]
    public string animationTrigger = "Attack"; // <<< 新しい変数を追加！
}

[CreateAssetMenu(fileName = "New Enemy Data", menuName = "MyGame/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string enemyName;
    public int maxHp;
    public int breakGaugeMax;
    public GameObject battlePrefab;
    public List<EnemyAction> actions; 
    
    [Header("ギミック設定")]
    public GimmickType gimmick = GimmickType.None;
}
