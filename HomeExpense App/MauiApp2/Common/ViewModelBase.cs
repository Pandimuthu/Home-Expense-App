using MauiApp2.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp2.Common
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected IConnectivityService ConnectivityService { get; private set; }

        public ViewModelBase(IConnectivityService connectivityService)
        {
            ConnectivityService = connectivityService;
        }

        public void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        protected async Task<bool> EnsureInternetAsync()
        {
            if (!ConnectivityService.IsConnected())
            {
                await Shell.Current.DisplayAlert("No Internet", "Please check your connection.", "OK");
                return false;
            }
            return true;
        }
    }
}
