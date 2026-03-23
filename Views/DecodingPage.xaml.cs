using HumanDecoder.ViewModels;

namespace HumanDecoder
{
    public partial class DecodingPage : ContentPage
    {
        public DecodingPage(DecoderViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }
    }
}
