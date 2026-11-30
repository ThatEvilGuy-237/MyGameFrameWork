namespace OrbitDemo;

internal sealed class Hero(ContentLibrary content, string package)
{
    public CharacterModel Dressed(WorldObject world)
    {
        CharacterModel hero = world.Add(content.Character(package));
        if (hero.Outfits.Count > 0)
        {
            hero.WearOutfit(hero.Outfits[0]);
        }

        return hero;
    }
}
