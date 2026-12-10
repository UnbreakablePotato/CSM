using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Text;

namespace csm.Client.Services
{
    public class ClientCache
    {
        private readonly IMemoryCache _cache;

        public ClientCache(IMemoryCache cache)
        {
            _cache = cache;
        }

        public void Set<T>(string key, T value, TimeSpan? expiration = null)
        {
            var cacheEntryOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(30)
            };
            _cache.Set(key, value, cacheEntryOptions);
        }

        public T Get<T>(string key)
        {

            return _cache.Get<T>(key);
        }
    }
}
