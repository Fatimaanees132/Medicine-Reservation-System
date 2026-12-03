using MediReserve.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;

namespace MediReserve.Repositories;

public class CachedMedicineRepository : IMedicineRepository
{
    private readonly IMedicineRepository _inner;
    private readonly IMemoryCache _cache;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(3);
    private static CancellationTokenSource _resetToken = new();
    private const string SearchPrefix = "medicines:search:";
    private const string PharmacyPrefix = "medicines:pharmacy:";
    public CachedMedicineRepository(IMedicineRepository inner, IMemoryCache cache) { _inner = inner; _cache = cache; }
    public async Task<IReadOnlyList<MedicineSearchResult>> SearchAsync(string query) { var key = SearchPrefix + (query ?? string.Empty).Trim().ToLowerInvariant(); if (_cache.TryGetValue(key, out IReadOnlyList<MedicineSearchResult>? value) && value is not null) return value; value = await _inner.SearchAsync(query ?? string.Empty); _cache.Set(key, value, new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = CacheDuration }.AddExpirationToken(new CancellationChangeToken(_resetToken.Token))); return value; }
    public async Task<IReadOnlyList<Medicine>> GetByPharmacyAsync(string id) { var key = PharmacyPrefix + id; if (_cache.TryGetValue(key, out IReadOnlyList<Medicine>? value) && value is not null) return value; value = await _inner.GetByPharmacyAsync(id); _cache.Set(key, value, new MemoryCacheEntryOptions { AbsoluteExpirationRelativeToNow = CacheDuration }.AddExpirationToken(new CancellationChangeToken(_resetToken.Token))); return value; }
    public static void InvalidateAll() { var previous = Interlocked.Exchange(ref _resetToken, new CancellationTokenSource()); previous.Cancel(); previous.Dispose(); }
    public async Task<int> AddAsync(Medicine medicine) { var id = await _inner.AddAsync(medicine); InvalidateAll(); return id; }
    public Task<Medicine?> GetByIdAsync(int id) => _inner.GetByIdAsync(id);
    public Task<Medicine?> GetByIdForPharmacyAsync(int id, string pharmacyUserId) => _inner.GetByIdForPharmacyAsync(id, pharmacyUserId);
    public async Task<bool> UpdateAsync(Medicine medicine, string pharmacyUserId) { var result = await _inner.UpdateAsync(medicine, pharmacyUserId); if (result) InvalidateAll(); return result; }
    public async Task<bool> DeleteAsync(int id, string pharmacyUserId) { var result = await _inner.DeleteAsync(id, pharmacyUserId); if (result) InvalidateAll(); return result; }
}

