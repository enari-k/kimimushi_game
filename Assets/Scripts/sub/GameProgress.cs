using UnityEngine;

/// <summary>
/// ゲーム全体の進行状況や状態を保存するための、データ専用のアセットです。
/// このスクリプトからアセットを作成し、GameManagerに設定して使います。
/// </summary>
[CreateAssetMenu(fileName = "GameProgress", menuName = "MyGame/Game Progress")]
public class GameProgress : ScriptableObject
{
    [Header("現在のゲーム進行度")]
    public int currentStageIndex; // どの戦闘かを示す番号 (0=教徒戦, 1=幹部A戦...)
    
    [Header("プレイヤーの状態")]
    public int demonGauge; // 現在の魔王化ゲージの値
    public int maxDemonGauge = 40; // 魔王化ゲージの最大値
    public bool trueEndFlag; // TRUE ENDに進むためのフラグ
    
    // 難易度の種類を定義
    public enum Difficulty { Easy, Normal, Hard }

    [Header("難易度")]
    public Difficulty currentDifficulty;

    /// <summary>
    /// ゲーム開始時やタイトルに戻った時に、全ての値を初期状態に戻します。
    /// </summary>
    public void ResetToDefault()
    {
        currentStageIndex = 0;
        demonGauge = 0;
        trueEndFlag = false;
        currentDifficulty = Difficulty.Normal; // デフォルトはNormal
    }
}
