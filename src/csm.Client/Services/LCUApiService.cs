using csm.Client.DTO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;

namespace csm.Client.Services
{
    class LCUApiService : ILCUApiService
    {
        private readonly string lockPath = "C:\\Riot Games\\League of Legends\\lockfile";

        private readonly HttpClient _httpClient;

        public LCUApiService()
        {
            var handler = new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback =
                    HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };
            _httpClient = new HttpClient(handler);
        }

        private string Connect()
        {
            using var stream = new FileStream(lockPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream);
            var lockFileParts = reader.ReadToEnd().Split(':');
            var port = lockFileParts[2];
            var password = lockFileParts[3];

            var auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"riot:{password}"));
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", auth);

            return $"https://127.0.0.1:{port}";
        }

        public async Task DeleteCurrentRunePage()
        {
            var baseUrl = Connect();

            var curr = await _httpClient.GetFromJsonAsync<Runepage>($"{baseUrl}/lol-perks/v1/currentpage");

            if (curr == null)
            {
                return;
            }

            await _httpClient.DeleteAsync($"{baseUrl}/lol-perks/v1/pages/{curr.Id}");
        }

        public async Task GetCurrentRunePage()
        {
            var baseUrl = Connect();

            var curr = await _httpClient.GetAsync($"{baseUrl}/lol-perks/v1/currentpage");
        }

        public async Task<Runepage?> SetRunePage(Build build)
        {
            await DeleteCurrentRunePage();

            var baseUrl = Connect();

            var runepage = new Runepage
            {
                Name = "CSM",
                PrimaryStyle = build.PrimaryStyle,
                Perk1 = build.Perk1,
                Perk2 = build.Perk2,
                Perk3 = build.Perk3,
                Perk4 = build.Perk4,
                SecondaryStyle = build.SecondaryStyle,
                SubPerk1 = build.SubPerk1,
                SubPerk2 = build.SubPerk2,
                Defense = build.Defense,
                Flex = build.Flex,
                Offense = build.Offense,
            };
            var response = await _httpClient.PostAsJsonAsync($"{baseUrl}/lol-perks/v1/pages", runepage);
            if (!response.IsSuccessStatusCode)
            {
               return null; //page limit reached and current page wasn't deletable
            }
                
            var created = await response.Content.ReadFromJsonAsync<Runepage>();
            runepage.Id = created?.Id ?? 0;
            return runepage;
        }
    }
}
