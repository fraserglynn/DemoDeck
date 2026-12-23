namespace DemoDeck.ViewModels
{
    public class Option<T>
    {
        public T Value { get; }
        public string Name { get; }

        public Option(T value, string name)
        {
            Value = value;
            Name = name;
        }
    }
}
