using System.Data.Common;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    //public static PlayerData Instance;
    public string playerName;
    public Vector3 playerPosition;
    public int playerMaxHealth;
    public int playerMaxMana;
    public int playerExp;

    /*void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }

        DontDestroyOnLoad(gameObject);
    }*/

    public void SaveData()
    {
        /*UserData.playerName = playerName;
        UserData.playerMaxHealth = playerMaxHealth;
        UserData.playerMaxMana = playerMaxMana;
        UserData.playerExp = playerExp;

        UserData.playerPosition = playerPosition;
        Debug.Log("Data saved");
        */

        Stats.userStats.playerName = playerName;
        Stats.userStats.playerPosition = playerPosition;
        Stats.userStats.playerHealth = playerMaxHealth;

        SavingDataSystem.Save();
    }

    public void LoadData()
    {
        /*playerName = UserData.playerName;
        playerMaxHealth = UserData.playerMaxHealth;
        playerMaxMana = UserData.playerMaxMana;
        playerExp = UserData.playerExp;

        playerPosition = UserData.playerPosition;
        Debug.Log("Data loaded");*/

        SavingDataSystem.Load();

        playerName = Stats.userStats.playerName;
        playerPosition = Stats.userStats.playerPosition;
        playerMaxHealth = Stats.userStats.playerHealth;
        playerExp = Stats.userStats.playerExp;        
    }

    public void SavePrefs()
    {
        PlayerPrefs.SetString("Player Name", playerName);
        PlayerPrefs.SetInt("Player Healht", playerMaxHealth);
        PlayerPrefs.SetInt("Player Mana", playerMaxMana);
        PlayerPrefs.SetInt("Player exp", playerExp);

        PlayerPrefs.SetFloat("Player Position X", playerPosition.x);
        PlayerPrefs.SetFloat("Player Position Y", playerPosition.y);
        PlayerPrefs.SetFloat("Player Position Z", playerPosition.z);

    }
    
    public void LoadPrefs()
    {
        playerName = PlayerPrefs.GetString("Player Name", "No name");
        playerMaxHealth = PlayerPrefs.GetInt("Player Health", 1);
        playerMaxMana = PlayerPrefs.GetInt("Player Mana", 1);
        playerExp = PlayerPrefs.GetInt("Player exp", 1);

        playerPosition.x = PlayerPrefs.GetFloat("Player Position X");
        playerPosition.y = PlayerPrefs.GetFloat("Player Position Y");
        playerPosition.z = PlayerPrefs.GetFloat("Player Position Z");

        playerPosition = new Vector3(PlayerPrefs.GetFloat("Player Position X"), PlayerPrefs.GetFloat("Player Position Y"), PlayerPrefs.GetFloat("Player Position Z"));
    }

}
