namespace HoldYourGround.Content.Runtime;

public readonly struct Ore
{
    public Resource Resource { get; }
    public float SpawnChance { get; }

    public Ore(Resource resource, float spawnChance)
    {
        Resource = resource;
        SpawnChance = spawnChance;
    }
}
