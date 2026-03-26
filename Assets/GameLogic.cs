using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameLogic : MonoBehaviour
{
    [Header("Объекты интерфейса")]
    public GameObject menuPanel;   // Сюда перетащи объект, в котором лежат кнопки меню
    public GameObject gamePanel;   // Сюда перетащи объект, в котором будет идти игра
    public TextMeshProUGUI timerText;

    [Header("Настройки")]
    public GameObject shapePrefab;

    private float _timeLeft;
    private int _score;
    private bool _gameActive;

    // Этот метод привяжи к кнопке PLAY
    public void StartGame()
    {
        menuPanel.SetActive(false); // Прячем меню
        gamePanel.SetActive(true);  // Показываем игровое поле

        _timeLeft = 5f;
        _score = 0;
        _gameActive = true;

        // Очистка поля от старых фигур, если они остались
        foreach (Transform child in gamePanel.transform)
        {
            // Чтобы случайно не удалить сам текст таймера, если он внутри панели
            if (child.gameObject != timerText.gameObject) Destroy(child.gameObject);
        }

        SpawnShape();
    }

    void Update()
    {
        if (!_gameActive) return;

        _timeLeft -= Time.deltaTime;
        timerText.text = "Время: " + _timeLeft.ToString("F1");

        if (_timeLeft <= 0)
        {
            StopGameAndReturn();
        }
    }

    void StopGameAndReturn()
    {
        _gameActive = false;

        // Магия возврата:
        gamePanel.SetActive(false); // Прячем игру
        menuPanel.SetActive(true);  // Включаем меню обратно

        Debug.Log("Игра окончена! Счет: " + _score);
    }

    void SpawnShape()
    {
        if (!_gameActive) return;

        GameObject newShape = Instantiate(shapePrefab, gamePanel.transform);
        RectTransform rect = newShape.GetComponent<RectTransform>();
        rect.anchoredPosition = new Vector2(Random.Range(-400, 400), Random.Range(-300, 300));
        newShape.GetComponent<Image>().color = new Color(Random.value, Random.value, Random.value);

        newShape.GetComponent<Button>().onClick.AddListener(() => {
            if (!_gameActive) return;
            _score++;
            _timeLeft += 2f;
            Destroy(newShape);
            SpawnShape();
        });
    }
}