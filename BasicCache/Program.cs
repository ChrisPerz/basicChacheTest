
using Microsoft.Extensions.Caching.Memory;

IMemoryCache cache = new MemoryCache(new MemoryCacheOptions
{
    SizeLimit = 1024
});

string key = "ProductList";
var data = new List<string> { "Apple", "Banana", "Orange" };

var cacheEntryOptions = new MemoryCacheEntryOptions()
    .SetSize(1) // Size of the cache entry
    .SetSlidingExpiration(TimeSpan.FromMinutes(5)) // Expire if not accessed for 5 minutes
    .SetAbsoluteExpiration(TimeSpan.FromHours(1)); // Expire after 1 hour regardless of access

cache.Set(key, data, cacheEntryOptions);

if (!cache.TryGetValue(key, out List<string> cachedData))
{
    Console.WriteLine("Cache miss. Retrieving data from source...");
    cachedData = data; // Simulate data retrieval
    cache.Set(key, cachedData, cacheEntryOptions);
    Console.WriteLine("Data added to cache.");
    foreach (var item in cachedData)
    {
        Console.WriteLine(item);
    }
}
else
{
    Console.WriteLine("Cache hit. Retrieved data from cache.");
    foreach (var item in cachedData)
    {
        Console.WriteLine(item);
    }
}

Console.WriteLine("Cache timeout, removing it");
cache.Remove(key);
if (!cache.TryGetValue(key, out _))
{
    Console.WriteLine("Cache entry successfully removed.");
}
else
{
    Console.WriteLine("Cache entry still exists.");
}