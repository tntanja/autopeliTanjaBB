using UnityEngine;
using TMPro;
public class Maali : MonoBehaviour
{
    public bool voittajaSelvilla = false;
    public TMP_Text winnerTeksti;

    void Start()
    {
        winnerTeksti.text ="";
    }

    void OnTriggerEnter(Collider other)
    {

        if (other.name == "PelaajaYELLOW")
        {
            var kierrostarkistaja = other.GetComponentInParent<PelaajanKierrokset>();
            if (!kierrostarkistaja.AllVisitedThisLap)
            {
                Debug.Log("Pelaaja ylitti maaliviivan. Kaikki checkpointit ei ole käytynä -> EI VOITTOA!");
                return;
            }
        }

        if (!voittajaSelvilla)
        {
            Debug.Log($"{other.name} on voittaja!!");
            voittajaSelvilla = true;
            winnerTeksti.text = $"WINNER: {other.name}";
            GameManager.Instance.Phase = RacePhase.Finished;
        }
    }
}
