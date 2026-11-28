using Koi.Web.Data;
using Koi.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace Koi.Web.Services;

public class StoreService(ApplicationDbContext database)
{
    public Task<List<Store>> GetStoresAcceptingOrdersAsync() =>
        StoresAcceptingOrders()
            .OrderBy(store => store.Name)
            .ToListAsync();

    public Task<Store?> GetStoreAcceptingOrdersAsync(Guid id) =>
        StoresAcceptingOrders().SingleOrDefaultAsync(store => store.Id == id);

    private IQueryable<Store> StoresAcceptingOrders() =>
        database.Stores.AsNoTracking().Where(store => store.AcceptsOrders);
}
