using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QRCodeApp.Core.ViewModels;

// partial: mehrere teile werden generiert, ein Teil das MainViewModel, anderer Teil ObservableObject
public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _firstname = string.Empty;

    [ObservableProperty]
    private string _surname = string.Empty;

    [ObservableProperty]
    private string _tel = string.Empty;

    [ObservableProperty]
    private string _mail = string.Empty;

    [ObservableProperty]
    private string _url = string.Empty;

    [ObservableProperty]
    private string _code = "";

    [RelayCommand]
    private void Generate()
    {
        string qrCode = $"BEGIN:VCARD\nVERSION:2.1\nFN:{this.Firstname} {this.Surname}\nN:{Surname};{Firstname}\nTEL;CELL:{Tel}\nEMAIL;WORK;INTERNET:{Mail}\nURL:{Url}\nEND:VCARD";
        
        this.Code = qrCode;    
    }

}

