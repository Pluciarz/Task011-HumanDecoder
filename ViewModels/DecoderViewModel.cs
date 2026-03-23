using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HumanDecoder.Exceptions;
using HumanDecoder.Models;
using HumanDecoder.Services;

namespace HumanDecoder.ViewModels
{
    public partial class DecoderViewModel : ObservableObject
    {
        private readonly PeselDecoder _decoder;

        public DecoderViewModel(PeselDecoder decoder)
        {
            _decoder = decoder;
        }

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(DecodePeselCommand))]
        private string? _pesel;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Gender))]
        [NotifyPropertyChangedFor(nameof(BirthDate))]
        [NotifyPropertyChangedFor(nameof(Age))]
        [NotifyPropertyChangedFor(nameof(NextBirthdayDays))]
        [NotifyPropertyChangedFor(nameof(Decoded))]
        [NotifyPropertyChangedFor(nameof(ValidityIcon))]
        [NotifyPropertyChangedFor(nameof(ValidityIconColor))]
        [NotifyPropertyChangedFor(nameof(ValidityText))]
        [NotifyPropertyChangedFor(nameof(GenderIcon))]
        [NotifyPropertyChangedFor(nameof(GenderIconColor))]
        private Human? _human;

        public string Gender
        {
            get
            {
                if (Human != null)
                {
                    return Human.Gender switch
                    {
                        Data.Gender.Man => "Mężczyzna",
                        _ => "Kobieta"
                    };
                }

                return string.Empty;
            }
        }

        public string BirthDate
        {
            get
            {
                if (Human != null)
                {
                    return Human.BirthDate.ToString("dd. MMMM yyyy");
                }

                return string.Empty;
            }
        }

        public string Age
        {
            get
            {
                if (Human != null)
                {
                    var today = DateTime.Today;
                    int age = today.Year - Human.BirthDate.Year;
                    if (Human.BirthDate.Date > today.AddYears(-age))
                        age--;
                    return $"{age} lat";
                }

                return string.Empty;
            }
        }

        public string NextBirthdayDays
        {
            get
            {
                if (Human != null)
                {
                    var today = DateTime.Today;
                    int month = Human.BirthDate.Month;
                    int day = Math.Min(Human.BirthDate.Day, DateTime.DaysInMonth(today.Year, month));
                    var nextBirthday = new DateTime(today.Year, month, day);
                    if (nextBirthday < today)
                    {
                        int nextYear = today.Year + 1;
                        day = Math.Min(Human.BirthDate.Day, DateTime.DaysInMonth(nextYear, month));
                        nextBirthday = new DateTime(nextYear, month, day);
                    }
                    int days = (nextBirthday - today).Days;
                    return $"{days} dni";
                }

                return string.Empty;
            }
        }

        public bool Decoded => Human != null;

        public string ValidityIcon => Human?.IsValid == true ? "circle_check_solid_full.png" : "circle_xmark_solid_full.png";

        public Color ValidityIconColor => Human?.IsValid == true ? Colors.Green : Colors.Red;

        public string ValidityText => Human?.IsValid == true ? "Numer PESEL jest prawidłowy." : "Numer PESEL jest nieprawidłowy.";

        public string GenderIcon => Human?.Gender == Data.Gender.Man ? "mars_solid_full.png" : "venus_solid_full.png";

        public Color GenderIconColor => Human?.Gender == Data.Gender.Man ? Colors.Blue : Colors.DeepPink;

        private bool CanDecodePesel() => !string.IsNullOrWhiteSpace(Pesel);

        [RelayCommand(CanExecute = nameof(CanDecodePesel))]
        public async Task DecodePeselAsync()
        {
            try
            {
                var decoded = _decoder.Decode(Pesel!);

                Human = decoded;
                await Task.Yield();
                Human = null;
                await Task.Yield();
                Human = decoded;
            }
            catch (InvalidPeselLengthException ex)
            {
                await Shell.Current.DisplayAlert("Błąd", ex.Message, "OK");
            }
            catch (InvalidPeselMonthException ex)
            {
                await Shell.Current.DisplayAlert("Błąd", ex.Message, "OK");
            }
            catch (InvalidPeselFormatException ex)
            {
                await Shell.Current.DisplayAlert("Błąd", ex.Message, "OK");
            }
            catch (InvalidPeselBirthDateException ex)
            {
                await Shell.Current.DisplayAlert("Błąd", ex.Message, "OK");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Błąd", $"Wystąpił nieoczekiwany błąd podczas dekodowania numeru PESEL: {ex.Message}", "OK");
            }
        }
    }
}
