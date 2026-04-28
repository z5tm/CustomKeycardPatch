using System.ComponentModel;

namespace CustomKeycardPatch;

public class Config
{
    [Description("Whether to ban users on attempted command abuse.")] public bool BanUsersOnAttemptedAbuse { get; set; } = false;
    [Description("Ban time, in seconds.")] public float BanTime { get; set; } = 6767;

    [Description("Maximum length that is permitted in customkeycard.")]
    public int MaximumCommandLength { get; set; } = 250;
    
}