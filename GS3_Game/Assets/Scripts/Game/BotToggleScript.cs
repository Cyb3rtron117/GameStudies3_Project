using UnityEngine;

public class BotToggleScript : MonoBehaviour
{
    public static bool BotsJoin = true;
    public static bool DisableBotToggle = false;
    public GameObject YesPrompt;
    public GameObject NoPrompt;
    public GameObject TankIcon;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DisableBotToggle = false;
        BotsJoin = true;
        YesPrompt.SetActive(BotsJoin);
        NoPrompt.SetActive(!BotsJoin);
        TankIcon.SetActive(BotsJoin);
    }

    public void ToggleBots()
    {
        BotsJoin = !BotsJoin;
        YesPrompt.SetActive(BotsJoin);
        NoPrompt.SetActive(!BotsJoin);
        TankIcon.SetActive(BotsJoin);
    }
}
