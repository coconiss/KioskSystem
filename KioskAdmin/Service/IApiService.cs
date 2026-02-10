namespace KioskAdmin.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IApiService
{
    Task<T> GetAsync<T>(string endpoint);
    Task<T> PostAsync<T>(string endpoint, object data);
    Task<T> PutAsync<T>(string endpoint, object data);
    Task<T> PatchAsync<T>(string endpoint, object data);
    Task<T> DeleteAsync<T>(string endpoint);
}