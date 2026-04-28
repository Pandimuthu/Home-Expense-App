using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp2.Interfaces
{
    public interface IConnectivityService
    {
        bool IsConnected();
        event EventHandler<bool> ConnectivityChanged;
    }
}
