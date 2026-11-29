using BattleSystem;
using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Provoked", menuName = "Battle System/Status Effects/Provoked")]
public class StatusEffect_Provoked : StatusEffectData
{
    public Color color = new Color(0.443f, 0.663f, 0.749f);
    public override void ApplyStatusEffect(BattleCharacters target)
    {
        AudioManager.instance.PlaySFX(33);
        NotificationPanel.Singleton.ShowNotification($"{target.CharacterName} focuses on {target.priorityTarget.CharacterName}!");
        target.FlickerColor(this.color, 0.5f, 2);
        target.FlickerScale(new Vector2(1.05f, 1.1f), 0.25f);
    }
    public override bool OnTurnStart(BattleCharacters target)
    {
        AudioManager.instance.PlaySFX(33);
        NotificationPanel.Singleton.ShowNotification($"{target.CharacterName} focuses on {target.priorityTarget.CharacterName}!");
        target.FlickerColor(this.color, 0.5f, 2);
        target.FlickerScale(new Vector2(1.05f, 1.1f), 0.25f);
        return true;
    }

    public override bool RemoveStatusEffect(BattleCharacters target)
    {
        target.SetPriorityTarget(null);
        return false;
    }
}
