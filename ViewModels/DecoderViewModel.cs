using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HumanDecoder.Models;
using HumanDecoder.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace HumanDecoder.ViewModels
{
    public partial class DecoderViewModel : ObservableObject
    {
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(DecodePeselCommand))]
        private string? _pesel;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Gender))]
        [NotifyPropertyChangedFor(nameof(BirthDate))]
        [NotifyPropertyChangedFor(nameof(Decoded))]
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

                return String.Empty;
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

                return String.Empty;
            }
        }

        public bool Decoded
        {
            get
            {
                if (_pesel != null)
                {
                    return true;
                }

                return false;
            }
        }

        [RelayCommand]
        public async Task DecodePesel()
        {
            
        }
    }
}
