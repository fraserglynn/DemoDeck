namespace DemoDeck.ViewModels.Sections
{
    // A pair of radio buttons, where the second one has a list to choose from.
    public class OptionalChoiceViewModel : BaseViewModel
    {
        public string Value
        {
            get => Get(string.Empty);
            set
            {
                // A list reports null when its items are replaced, which isn't somebody choosing something.
                if (value != null)
                {
                    if (value.Length > 0)
                    {
                        IsOn = true;
                    }
                    Set(value);
                }
            }
        }

        // Radio buttons also report being cleared, which can arrive while another section is being selected, so only a choice counts.
        public bool IsOn
        {
            get => Get(false);
            set
            {
                if (value)
                {
                    Set(true);
                    OnPropertyChanged(nameof(IsOff));
                }
            }
        }

        public bool IsOff
        {
            get => IsOn == false;
            set
            {
                if (value)
                {
                    Set(false, nameof(IsOn));
                    OnPropertyChanged(nameof(IsOff));
                    Value = string.Empty;
                }
            }
        }

        public OptionalChoiceViewModel(string value)
        {
            Value = value;
        }
    }
}
