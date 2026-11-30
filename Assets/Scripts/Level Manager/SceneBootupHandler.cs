using SaveSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SceneBootupHandler : MonoBehaviour
{
    public Transform[] sceneEntryPoints;
    public void SpawnPlayerOnPoint(GameObject playerPrefab, int entryPoint)
    {
        Debug.Log($"Spawning player on pos: {entryPoint}");
        GameObject player = Instantiate(playerPrefab, sceneEntryPoints[entryPoint].position, Quaternion.identity);

        GameManager.Singleton.SetAsCurrentPlayer(player);
        if (PlayerDataHandler.Singleton.currentPlayerData.characters.Count > 1)
        {
            GameManager.Singleton.BriarFollower = GameManager.Singleton.SpawnFollower(GameManager.Singleton.Briar, player.transform);
            if (PlayerDataHandler.Singleton.currentPlayerData.characters.Count > 2)
            {
                GameManager.Singleton.SpawnFollower(GameManager.Singleton.Adam, GameManager.Singleton.BriarFollower);
            }
        }
    }
    public void SpawnPlayerOnPoint(GameObject playerPrefab, Vector2 position)
    {
        Debug.Log($"Spawning player on pos: {position}");
        GameObject player = Instantiate(playerPrefab, position, Quaternion.identity);

        GameManager.Singleton.SetAsCurrentPlayer(player);
        if (PlayerDataHandler.Singleton.currentPlayerData.characters.Count > 1)
        {
            GameManager.Singleton.BriarFollower = GameManager.Singleton.SpawnFollower(GameManager.Singleton.Briar, player.transform);
            if (PlayerDataHandler.Singleton.currentPlayerData.characters.Count > 2)
            {
                GameManager.Singleton.SpawnFollower(GameManager.Singleton.Adam, GameManager.Singleton.BriarFollower);
            }
        }
        
    }

}
