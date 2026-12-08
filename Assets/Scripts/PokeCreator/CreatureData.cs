using System;

[Serializable]
public class CreatureData
{
    public string creatureName = "My Creature";

    // Stores the selected prefab index
    // for each body part.
    public int[] partIndices;
    public bool hasBeenEdited = false;
}