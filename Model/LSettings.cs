using MauiApp25.Lang;

using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp25.Model
{

    public enum LangSelect
    {
        Turkish=0,
        English=1,
    }

    // Model/LSettings.cs - değiştirilecek bölüm
    public static class LSettings
    {
        private static LangSelect _langSelect = LangSelect.Turkish;
        public static LangSelect langSelect
        {
            get => _langSelect;
            set
            {
                if (_langSelect == value)
                    return;
                _langSelect = value;

                var culture = value == LangSelect.Turkish
                    ? new System.Globalization.CultureInfo("tr-TR")
                    : new System.Globalization.CultureInfo("en-US");

                // thread culture ve strongly-typed resource sınıflarını ayarla
                System.Globalization.CultureInfo.CurrentUICulture = culture;
                LangTR.Culture = culture;
                LangEN.Culture = culture;
            }
        }

        public static System.Resources.ResourceManager lang
        {
            get
            {
                switch (langSelect)
                {
                    case LangSelect.Turkish:
                        return LangTR.ResourceManager;
                    case LangSelect.English:
                        return LangEN.ResourceManager;
                    default:
                        return LangTR.ResourceManager;
                }
            }
        }
    }
}
