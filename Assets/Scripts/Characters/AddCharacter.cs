using SaveSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddCharacter : MonoBehaviour
{
    public Character characterToAdd;
    public void AddNewCharacter()
    {
        NotificationPanel.Singleton.ShowNotification($"{characterToAdd.characterName} joined the team!");
        AudioManager.instance.PlaySFX(36);
        PlayerDataHandler.Singleton.AddCharacter(characterToAdd);

        if (characterToAdd.characterName == "Briar")
        {
            Transform Briar = GameManager.Singleton.SpawnFollower(GameManager.Singleton.Briar, GameManager.Singleton.currentPlayer.transform);
        }
        if (characterToAdd.characterName == "Adam")
        {
            Transform Adam = GameManager.Singleton.SpawnFollower(GameManager.Singleton.Briar, GameManager.Singleton.BriarFollower);
        }
    }
}
