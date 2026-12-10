using csm.Client.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace csm.Client.Services
{
    public interface ILCUApiService
    {
        Task GetCurrentRunePage();
        Task DeleteCurrentRunePage();
        Task<Runepage?> SetRunePage(Build build);
    }
}
