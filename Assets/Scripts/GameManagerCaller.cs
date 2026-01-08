using UnityEngine;

public class GameManagerCaller : MonoBehaviour
{
    // ADVパートの最後に、Fungusから呼ばれる
    public void CallGoToBattle()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.GoToBattle();
        }
    }

    // 戦闘勝利時に、BattleManagerから呼ばれる
    public void CallGoToNextAdvScene()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.GoToNextAdvScene();
        }
    }

    // --- 【ここからが追加部分】 ---
    // FinalChoiceSceneのFungusから呼ばれる、各エンディングへの命令

    /// <summary>
    /// 人間エンドを呼び出します。
    /// </summary>
    public void CallGoToHumanEnding()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.GoToHumanEnding();
        }
    }

    /// <summary>
    /// TRUE ENDを呼び出します。
    /// </summary>
    public void CallGoToTrueEnding()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.GoToTrueEnding();
        }
    }
    public void CallGoToReturnTitle()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.ReturnToTitle();
        }
    }
}