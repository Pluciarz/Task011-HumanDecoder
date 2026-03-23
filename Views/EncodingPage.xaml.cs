using HumanDecoder.ViewModels;

namespace HumanDecoder;

public partial class EncodingPage : ContentPage
{
	public EncodingPage(EncoderViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}