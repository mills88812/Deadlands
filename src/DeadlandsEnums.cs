namespace Deadlands;

public static class DeadlandsEnums
{

    public static void RegisterEnums()
    {
        DLCreature.RegisterValues();
        MaskType.RegisterValues();
    }
    public static void Unregister()
    {
        DLCreature.UnregisterValues();
        MaskType.UnregisterValues();
    }
}
public class DLCreature
{
    public static CreatureTemplate.Type Buzzard;
    public static void RegisterValues()
    {
        Buzzard = new CreatureTemplate.Type("Buzzard", true);
    }
    public static void UnregisterValues()
    {
        if (Buzzard != null)
        {
            Buzzard.Unregister();
        }
    }
}

public class UnlockID
{
    public static MultiplayerUnlocks.SandboxUnlockID Buzzard;
    public static void RegisterValues()
    {
        Buzzard = new MultiplayerUnlocks.SandboxUnlockID("Buzzard", true);
    }
    public static void UnregisterValues()
    {
        if (Buzzard != null)
        {
            Buzzard.Unregister();
        }
        
    }
}

public class MaskType
{
    public static VultureMask.MaskType BUZZARD;

    public static void RegisterValues()
    {
        BUZZARD = new VultureMask.MaskType("BUZZARD", true);
    }
    public static void UnregisterValues()
    {
        if (BUZZARD != null)
        {
            BUZZARD.Unregister();
        }
    }
}