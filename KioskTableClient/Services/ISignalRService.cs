namespace KioskTableClient.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ISignalRService
{
    Task StartAsync();
    Task StopAsync();
}