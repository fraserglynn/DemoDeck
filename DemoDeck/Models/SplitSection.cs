namespace DemoDeck.Models
{
    public class SplitSection : Section
    {
        public SplitDirection Direction { get; set; }
        public double Ratio { get; set; } = 0.5;
        public Section First { get; set; } = new EmptySection();
        public Section Second { get; set; } = new EmptySection();
    }
}
