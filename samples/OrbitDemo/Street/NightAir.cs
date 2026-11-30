namespace OrbitDemo;

internal sealed class NightAir(float hazeFrom, float hazeTo)
{
    public static readonly Color Night = Color.FromHex("#0B0F1C");

    public Atmosphere Make()
    {
        Atmosphere air = new Atmosphere();
        air.Background = Background.Solid(Night);
        air.AmbientColor = Color.FromHex("#56607A");
        air.AmbientStrength = 0.35f;
        air.ToneMapping = ToneMapping.Linear;
        air.Glow = 0.6f;
        air.Fog = Fog.Between(Night, hazeFrom, hazeTo);
        return air;
    }
}
