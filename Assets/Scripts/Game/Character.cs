public static class Character
{
    public static float Speed => GetSpeedMultiplier(CurrentPlayerId);
    public static float WeaponSpeed => GetWeaponSpeedMultiplier(CurrentPlayerId);

    private static int CurrentPlayerId => GameManager.Instance?.Session?.PlayerId ?? 0;

    public static float GetSpeedMultiplier(int playerId)
    {
        return playerId == 0 ? 1.1f : 1f;
    }

    public static float GetWeaponSpeedMultiplier(int playerId)
    {
        return playerId == 1 ? 1.1f : 1f;
    }
}
