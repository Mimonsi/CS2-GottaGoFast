using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;
using System.Collections.Generic;

namespace GottaGoFast
{
    [FileLocation(nameof(GottaGoFast))]
    public class Setting : ModSetting
    {
        public const string kSection = "Main";
        public const string kGroup = "Main";
        public static Setting Instance;

        public Setting(IMod mod) : base(mod)
        {
        }

        private bool _enable = true;

        [SettingsUISection(kSection, kGroup)]
        public bool Enable
        {
            get => _enable;
            set
            {
                _enable = value;
                CitizenSpeedSystem.Instance?.UpdateCitizenSpeed();
            }
        }
        public override void SetDefaults()
        {
            Enable = true;
        }
    }

    public class LocaleEN : IDictionarySource
    {
        private readonly Setting m_Setting;

        public LocaleEN(Setting setting)
        {
            m_Setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors,
            Dictionary<string, int> indexCounts)
        {
            return new Dictionary<string, string>
            {
                { m_Setting.GetSettingsLocaleID(), "Gotta Go Fast" },
                { m_Setting.GetOptionTabLocaleID(Setting.kSection), "Main" },
                

                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.Enable)), "Enable Mod" },
                {
                    m_Setting.GetOptionDescLocaleID(nameof(Setting.Enable)),
                    $"Enable or disable citizens running around"
                },
            };
        }

        public void Unload()
        {
        }
    }
}