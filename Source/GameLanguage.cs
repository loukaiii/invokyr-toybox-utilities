using System;
using I2.Loc;

namespace Invokyr
{
    internal static class GameLanguage
    {
        internal static string Code
        {
            get
            {
                try { return LocalizationManager.CurrentLanguageCode ?? "en"; }
                catch (Exception) { return "en"; }
            }
        }
    }
}
