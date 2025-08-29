using UnityEngine;

namespace Localization
{
    public class TmProLocalizer : BaseTmProLocalizer
    {
        [SerializeField] private string localizationKey;

        protected override string GetTranslatedString()
        {
            if (string.IsNullOrWhiteSpace(localizationKey))
            {
                return string.Empty;
            }
            return LocalizationProvider.GetString(localizationKey);
        }
    }
}