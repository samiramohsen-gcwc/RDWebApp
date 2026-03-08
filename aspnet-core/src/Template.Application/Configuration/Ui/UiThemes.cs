using System.Collections.Generic;

namespace Template.Configuration.Ui
{
    public static class UiThemes
    {
        public static List<UiThemeInfo> All { get; }

        static UiThemes()
        {
            All = new List<UiThemeInfo>
            {
                new UiThemeInfo("Light", "light"),
                new UiThemeInfo("Dark", "dark"),
            };
        }
    }
}
