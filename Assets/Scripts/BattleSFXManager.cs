using UnityEngine;

public class BattleSFXManager : MonoBehaviour
{
    public static BattleSFXManager instance;

    [Header("効果音ファイル")]
    public AudioClip playerAttackClip;
    public AudioClip playerSkillClip;
    public AudioClip demonAttackClip;
    public AudioClip evadeSuccessClip;
    public AudioClip takeDamageClip;
    public AudioClip breakClip;
    public AudioClip criticalHitClip;
    public AudioClip victoryFanfare; // <<< 不足していた変数を追加！

    private AudioSource audioSource;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
