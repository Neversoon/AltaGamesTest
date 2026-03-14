using TMPro;
using UnityEngine;

public class MainUI : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI textMeshProUGUI;

    void Awake()
    {
        GameEvents.onGameLosed += LoseText;
        GameEvents.onGameWinned += WinText;
    }
    void ChangeText(string text)
    {
        textMeshProUGUI.text = text;
    }
    void WinText()
    {
        ChangeText("You Win");
    }
    void LoseText()
    {
        ChangeText("You Lose");
    }
    void OnDestroy()
    {
        GameEvents.onGameLosed -= LoseText;
        GameEvents.onGameWinned -= WinText;
    }
}
