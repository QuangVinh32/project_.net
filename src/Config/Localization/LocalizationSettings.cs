namespace Project3.Config.Localization;

public class LocalizationSettings
{
    public const string SectionName = "Localization";

    public string DefaultCulture { get; set; } = "en-US";
    public string[] SupportedCultures { get; set; } = ["en-US", "vi-VN"];
}
