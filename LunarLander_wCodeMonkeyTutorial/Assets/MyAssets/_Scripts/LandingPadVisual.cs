using TMPro;
using UnityEngine;

public class LandingPadVisual : MonoBehaviour
{
    
    [SerializeField] private TextMeshPro ScoreTextMultiplier;

    

    private void Awake()
    {
       LandingPad landingpad = GetComponent<LandingPad>();
       ScoreTextMultiplier.text = "X" + landingpad.GetScoreMultiplier().ToString();
    }
}
