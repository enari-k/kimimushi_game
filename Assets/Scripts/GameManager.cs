using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameProgress progress; 
    
    [Header("サウンド設定")]
    public AudioMixer masterMixer;

    private int demonGaugeBeforeBattle;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartGame(GameProgress.Difficulty difficulty)
    {
        progress.ResetToDefault();
        progress.currentDifficulty = difficulty;
        SceneManager.LoadScene("01_Opening_1"); 
    }

    public void GoToBattle()
    {
        demonGaugeBeforeBattle = progress.demonGauge;
        SceneManager.LoadScene("06_BattleScene");
    }

    public void GoToNextAdvScene()
    {
        progress.currentStageIndex++;
        switch (progress.currentStageIndex)
        {
            case 1: SceneManager.LoadScene("02_Opening_2"); break;
            case 2: SceneManager.LoadScene("03_Douchu_1"); break;
            case 3: SceneManager.LoadScene("04_Douchu_2"); break;
            case 4: SceneManager.LoadScene("05_Douchu_3"); break;
            case 5: GoToEnding(); break;
            case 6: GoToEnding(); break;
            case 7: GoToEnding(); break;
            default: ReturnToTitle(); break;
        }
    }

    private void GoToEnding()
    {
        if (progress.demonGauge > 20) 
        {
            SceneManager.LoadScene("08_Ending_Demon");
        }
        else 
        {
            SceneManager.LoadScene("10_FinalChoiceScene");
        }
    }

    public void RetryBattle()
    {
        progress.demonGauge = demonGaugeBeforeBattle;
        SceneManager.LoadScene("06_BattleScene");
    }

    public void ReturnToTitle()
    {
        progress.ResetToDefault();
        SceneManager.LoadScene("00_TitleScene");
    }
    
    public void GoToHumanEnding()
    {
        SceneManager.LoadScene("07_Ending_Human");
    }

    public void GoToTrueEnding()
    {
        SceneManager.LoadScene("09_Ending_True");
    }

    public void SetMasterVolume(float volume)
    {
        masterMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
    }
}
