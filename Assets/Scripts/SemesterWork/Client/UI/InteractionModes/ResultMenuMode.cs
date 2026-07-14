using TMPro;
using UnityEngine;

public class ResultMenuMode : InteractionMode
{
    [SerializeField] private TMP_Text resultText;
    private string _scoreText;
    
    protected override void OnEnable()
    {
        base.OnEnable();
        resultText.text = _scoreText;
    }

    public void SetResult(bool result)
    {
        if(result)
        {
            _scoreText = "Вы победили, адмирал!";
            return;
        }

        _scoreText = "Проиграна битва, но не война...";
    }
}
