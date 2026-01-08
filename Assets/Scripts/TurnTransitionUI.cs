using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro; // <<< TextMesh Proを使うために必須！

public class TurnTransitionUI : MonoBehaviour
{
    public TextMeshProUGUI transitionText; // <<< TextからTextMeshProUGUIに変更
    public RectTransform textRectTransform;
    public float slideDuration = 0.3f;
    public float displayDuration = 0.8f;

    private Vector2 startPos;
    private Vector2 middlePos;
    private Vector2 endPos;

    void Awake()
    {
        float screenWidth = ((RectTransform)transform).rect.width;
        middlePos = textRectTransform.anchoredPosition;
        startPos = new Vector2(-screenWidth, middlePos.y);
        endPos = new Vector2(screenWidth, middlePos.y);
        
        gameObject.SetActive(false);
    }

    public void ShowTurnText(string message)
    {
        gameObject.SetActive(true);
        transitionText.text = message;
        StartCoroutine(AnimateTransition());
    }

    private IEnumerator AnimateTransition()
    {
        float timer = 0f;
        
        while (timer < slideDuration)
        {
            textRectTransform.anchoredPosition = Vector2.Lerp(startPos, middlePos, timer / slideDuration);
            timer += Time.deltaTime;
            yield return null;
        }
        textRectTransform.anchoredPosition = middlePos;

        yield return new WaitForSeconds(displayDuration);

        timer = 0f;
        while (timer < slideDuration)
        {
            textRectTransform.anchoredPosition = Vector2.Lerp(middlePos, endPos, timer / slideDuration);
            timer += Time.deltaTime;
            yield return null;
        }
        
        gameObject.SetActive(false);
    }
}
