public static class CreatureSession
{
    public const int MaxSlots = 12;

    public static CreatureData[] Creatures = new CreatureData[MaxSlots];

    public static int SelectedIndex = 0;

    // Existing scripts keep using this.
    public static CreatureData CurrentCreature
    {
        get => Creatures[SelectedIndex];
        set => Creatures[SelectedIndex] = value;
    }

    // Start with three available creatures.
    static CreatureSession()
    {
        ResetAll();
    }

    // Restores the game's data to its starting state.
    public static void ResetAll()
    {
        Creatures = new CreatureData[MaxSlots];
        SelectedIndex = 0;

        // Start with three available, unedited creatures.
        for (int i = 0; i < 3; i++)
        {
            Creatures[i] = new CreatureData
            {
                creatureName = "Creature " + (i + 1)
            };
        }
    }
}