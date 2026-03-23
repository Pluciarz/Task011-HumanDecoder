using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HumanDecoder.Data;
using HumanDecoder.Services;

namespace HumanDecoder.ViewModels
{
    public partial class EncoderViewModel : ObservableObject
    {
        private readonly PeselDecoder _decoder;

        public EncoderViewModel(PeselDecoder decoder)
        {
            _decoder = decoder;
            Genders = new List<PickerItem<Gender>>
            {
                new(Gender.Woman, "Kobieta"),
                new(Gender.Man, "Mężczyzna")
            };
        }

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GeneratePeselCommand))]
        private DateTime _birthDate = DateTime.Today;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(GeneratePeselCommand))]
        private PickerItem<Gender>? _genderSelected;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(CopyToClipboardCommand))]
        [NotifyPropertyChangedFor(nameof(Generated))]
        [NotifyPropertyChangedFor(nameof(PeselOpacity))]
        private string? _pesel;

        public List<PickerItem<Gender>> Genders { get; }

        public bool Generated => !string.IsNullOrEmpty(Pesel);

        public double PeselOpacity => Generated ? 1.0 : 0.0;

        private bool CanGeneratePesel() => GenderSelected != null;

        [RelayCommand(CanExecute = nameof(CanGeneratePesel))]
        public async Task GeneratePeselAsync()
        {
            try
            {
                Pesel = _decoder.EncodePesel(BirthDate, GenderSelected!.Value);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Błąd", ex.Message, "OK");
            }
        }

        private bool CanCopyToClipboard() => !string.IsNullOrEmpty(Pesel);

        [RelayCommand(CanExecute = nameof(CanCopyToClipboard))]
        public async Task CopyToClipboardAsync()
        {
            await Clipboard.SetTextAsync(Pesel);
            await Toast.Make("PESEL skopiowany do schowka").Show();
        }
    }
}
