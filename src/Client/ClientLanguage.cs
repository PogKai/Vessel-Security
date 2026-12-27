using KSP.Localization;
using LmpClient.Systems.SettingsSys;

namespace Retooled.Security
{
    internal static class ClientLanguage
    {
        internal static int Current
        {
            get
            {
                if(Words.TryLanguage(SettingsSystem.CurrentSettings?.Language,out var language))return language;
                return Words.TryLanguage(Localizer.CurrentLanguage,out language)?language:0;
            }
        }
        internal static string T(string key)=>Words.Get(Current,key);
    }
}
