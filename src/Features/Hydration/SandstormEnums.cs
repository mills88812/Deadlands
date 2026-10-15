namespace Deadlands.Hydration;

public static class SandstormEnums
{
    public static RoomRain.DangerType Sandstorm;

    public static RoomRain.DangerType SandstormWind;

    public static RoomRain.DangerType SandstormHeat;

    public static void Register()
    {
        Sandstorm     = new RoomRain.DangerType("Sandstorm",     true);
        SandstormWind = new RoomRain.DangerType("SandstormWind", true);
        SandstormHeat = new RoomRain.DangerType("SandstormHeat", true);
    }
}
