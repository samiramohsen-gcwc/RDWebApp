using Template.Configuration.Dto;

namespace Template.UiCustomization.Dto
{
    public class UiCustomizationSettingsDto
    {
        public bool IsLeftMenuUsed { get; set; }

        public bool IsTopMenuUsed { get; set; }

        public bool IsTabMenuUsed { get; set; }

        public bool AllowMenuScroll { get; set; } = true;
    }
}
