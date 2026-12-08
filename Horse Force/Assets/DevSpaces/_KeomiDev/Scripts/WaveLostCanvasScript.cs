using TMPro;
using UnityEngine;

public class WaveLostCanvasScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   

    public TextMeshProUGUI endScoreV;
    public TextMeshProUGUI moneyV;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        endScoreV.text = "FINAL SCORE: " + PlayerPrefs.GetInt("EndScore").ToString();

        moneyV.text = "TOTAL MONEY: " + PlayerPrefs.GetInt("money").ToString();

    }
}
