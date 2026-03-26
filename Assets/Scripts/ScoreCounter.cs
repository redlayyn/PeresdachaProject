using UnityEngine;
using TMPro; 
public class ScoreClicker : MonoBehaviour
{

    private int _currentScore = 0;


    private TextMeshProUGUI _myText;

    void Start()
    {
  
        _myText = GetComponent<TextMeshProUGUI>();
    }

    public void AddFivePoints()
    {
        _currentScore += 5;
        _myText.text = "Счет: " + _currentScore;
    }
}
