using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace KioskTableClient.Services;

public interface IApiService
{
    Task<T> GetAsync<T>(string endpoint);
    Task<T> PostAsync<T>(string endpoint, object data);
}