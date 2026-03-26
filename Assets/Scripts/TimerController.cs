using UnityEngine;
using TMPro; 

public class TimerController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _timerLabel; 

    private float _timeLeft = 30f; 
    private bool _isTimerRunning = false; 

    void Update()
    {
        if (!_isTimerRunning) return;

        if (_timeLeft > 0)
        {
            _timeLeft -= Time.deltaTime;
            UpdateTimerDisplay(); 
        }
        else
        {
            _timeLeft = 0;
            _isTimerRunning = false;
            _timerLabel.text = "ВРЕМЯ ВЫШЛО!";
        }
    }

    public void StartCountdown()
    {
        _isTimerRunning = true;
    }

    private void UpdateTimerDisplay()
    {
        _timerLabel.text = string.Format("00:{0:00}", Mathf.CeilToInt(_timeLeft));
    }
}
