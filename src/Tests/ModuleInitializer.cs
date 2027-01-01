static class ModuleInitializer
{
    [ModuleInitializer]
    public static void Initialize()
    {
        InnerEngine.CurrentYear = () => 2026;
        VerifierSettings.AddExtraSettings(_ => _.OmitTrailingIndentSpace = true);
        VerifierSettings.InitializePlugins();
    }
}