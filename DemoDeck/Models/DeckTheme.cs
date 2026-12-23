namespace DemoDeck.Models
{
    public class DeckTheme
    {
        public string Background { get; set; } = "#F3F4F6";
        public string SectionBackground { get; set; } = "#FFFFFF";
        public string Text { get; set; } = "#1F2937";
        public string Accent { get; set; } = "#2563EB";
        public string AccentText { get; set; } = "#FFFFFF";
        public string FontFamily { get; set; } = "Segoe UI";
        public double TextSize { get; set; } = 24;
        public double SectionGap { get; set; } = 12;
        public double SectionCornerRadius { get; set; } = 12;
        public HomeButtonPosition HomeButtonPosition { get; set; } = HomeButtonPosition.BottomLeft;
    }
}
