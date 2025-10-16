using QRCodeApp.Core.ViewModels;
using Syncfusion.Maui.Barcode;

namespace QRCode.Gui
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage(MainViewModel viewModel)
        {
            InitializeComponent();
            this.BindingContext = viewModel;

            viewModel.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(viewModel.Code) &&
                    !string.IsNullOrWhiteSpace(viewModel.Code))
                {
                    Barcode.Value = viewModel.Code; // erst jetzt setzen
                }
            };
        }
    }

}
