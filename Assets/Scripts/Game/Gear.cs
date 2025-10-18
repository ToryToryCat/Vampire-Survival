using UnityEngine;

public class Gear : MonoBehaviour
{
    public ItemData.ItemType type;
    public float rate;

    public void Init(ItemData data)
    {
        name = $"Gear {data.itemId}";
        transform.SetParent(GameManager.Instance.Player.transform);
        transform.localPosition = Vector3.zero;

        type = data.itemType;
        rate = data.baseDamage;

        ApplyGear();
    }

    public void LevelUp(float rate)
    {
        this.rate = rate;
        ApplyGear();
    }

    private void ApplyGear()
    {
        switch (type)
        {
            case ItemData.ItemType.Glove:
                IncreaseWeaponRate();
                break;
            case ItemData.ItemType.Shoe:
                IncreasePlayerSpeed();
                break;
        }
    }

    private void IncreaseWeaponRate()
    {
        Weapon[] weapons = transform.parent.GetComponentsInChildren<Weapon>();

        foreach (Weapon weapon in weapons)
        {
            switch (weapon.Id)
            {
                case 0:
                    weapon.Speed = weapon.BaseSpeed + (weapon.BaseSpeed * rate);
                    break;
                case 1:
                    weapon.Speed = weapon.BaseSpeed * (1f - rate);
                    break;
            }
        }
    }

    private void IncreasePlayerSpeed()
    {
        Player player = GameManager.Instance.Player;

        if (player == null)
        {
            return;
        }

        int playerId = GameManager.Instance.Session?.PlayerId ?? 0;
        float characterMultiplier = Character.GetSpeedMultiplier(playerId);
        player.OverrideSpeed(rate * characterMultiplier);
    }
}
