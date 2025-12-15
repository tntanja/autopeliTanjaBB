using UnityEngine;
using TMPro;
using System.Collections;
public class Countdown : MonoBehaviour
{
    public int countdownFrom = 3;
    public float sekOdotus = 1f;
    public TMP_Text countdownText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private IEnumerator Start()
    {
        for (int i = countdownFrom; i > 0; i--)
        {
            if(countdownText) countdownText.text = i.ToString();
            yield return new WaitForSecondsRealtime(sekOdotus);
        }

        if(countdownText) countdownText.text = "GO";

        GameManager.Instance.Phase = RacePhase.Racing;

        yield return new WaitForSecondsRealtime(sekOdotus);
        if(countdownText) countdownText.gameObject.SetActive(false);
    }
}
