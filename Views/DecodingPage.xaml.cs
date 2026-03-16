using HumanDecoder.ViewModels;

namespace HumanDecoder
{
    public partial class DecodingPage : ContentPage
    {
        public DecodingPage()
        {
            InitializeComponent();
            var vm = new DecoderViewModel();
            BindingContext = vm;
        }
    }
}
