using BattleSystem;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SaveSystem
{
    public class PlayerDataHandler : MonoBehaviour
    {
        public static PlayerDataHandler Singleton;
        private void Awake()
        {
            if (Singleton != null)
            {
                Destroy(gameObject);
                return;
            }
            Singleton = this;
        }
        public PlayerData cachedPlayerData = new();
        public PlayerData currentPlayerData = new();

        #region PlayerData updates
        //Changes the Current player data to the new data, and the current data to the cached data.
        public void LoadData(PlayerData data)
        {
            cachedPlayerData = new(data);
            currentPlayerData = new(cachedPlayerData);
        }
        public void SaveData()
        {
            Debug.Log("PDH: Saved data!");
            LoadData(currentPlayerData);
            SaveGame(currentPlayerData);
        }
        #region File Saving
        private string GetSavePath(string fileName) => Path.Combine(Application.persistentDataPath, fileName + ".json");
        public void SaveGame(PlayerData data) => File.WriteAllText(GetSavePath(data.playerSaveName), JsonUtility.ToJson(data, true));
        public PlayerData LoadGame(string fileName)
        {
            string path = GetSavePath(fileName);
            if (!File.Exists(path)) 
            { 
                Debug.LogWarning($"Save file not found: {fileName}"); 
                return null; 
            }
            PlayerData loadedData = JsonUtility.FromJson<PlayerData>(File.ReadAllText(path));

            return loadedData;

        }
        public void DeleteGame(string fileName)
        {
            string path = GetSavePath(fileName);
            if (File.Exists(path)) File.Delete(path);
        }
        #endregion

        #endregion

        #region  Player Data Updates
        public void AddCharacter(Character character)
        {
            currentPlayerData.characters.Add(character);
        }
        public void FullRefresh()
        {
            foreach(var character in currentPlayerData.characters)
            {
                character.stats.currentHP = character.stats.maxHP;
                character.stats.currentStamina = character.stats.maxStamina;
            }
        }
        public void SavePosition(string asset, Vector2 position)
        {
            currentPlayerData.lastSceneName = asset;
            currentPlayerData.lastPosition = position;
        }
        public void AddDefeatedEnemies(string enemyId)
        {
            Debug.Log($"PDH: defeated {enemyId}");
            currentPlayerData.defeatedEnemies++;
        }

        private void AddXPToCharacter(string character, int xp)
        {
            Character foundCharacter = currentPlayerData.characters.Find(x => x.characterName == character);
            if (foundCharacter == null)
                return;
            if(foundCharacter.stats.AddXP(xp))
            {
                NotificationPanel.Singleton.ShowNotification($"{foundCharacter.characterName} leveled up to {foundCharacter.stats.playerLevel}!");
            }

            List<BattleSkills> unlockedSkills = new();
            foreach (var x in CharacterReferenceConfig.Singleton.GetReference(foundCharacter.characterName).unlockableSkills)
            {
                if (foundCharacter.stats.playerLevel >= x.level)
                {
                    unlockedSkills.Add(x.skill);
                }
            }
            foreach (BattleSkills skill in unlockedSkills)
            {
                if (!foundCharacter.moveSets.Contains(skill.skillName))
                {
                    NotificationPanel.Singleton.ShowNotification($"{foundCharacter.characterName} learned {skill.skillName}!");
                    foundCharacter.AddNewMove(skill);
                }
            }
        }
        public void AddXPToPresentCharacters(int xp)
        {
            foreach (var character in currentPlayerData.characters)
            {
                AddXPToCharacter(character.characterName, xp);
            }
        }
        public void ModifyMoney(int amount)
        {
            currentPlayerData.money += amount;
        }


        public bool IsTriggered(string flagName)
        {
            return currentPlayerData.triggeredFlags.Contains(flagName);
        }
        public void AddToTriggeredFlag(string flagName)
        {
            currentPlayerData.triggeredFlags.Add(flagName);
        }
        #endregion
    }
}