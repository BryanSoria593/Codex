using Corex.Debugging;

namespace Corex;

public class CorexConsts
{
    public const string LocalizationSourceName = "Corex";

    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = true;


    /// <summary>
    /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
    /// </summary>
    public static readonly string DefaultPassPhrase =
        DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "7f60628d078b4c57ae1d1d808cfff72c";
}
