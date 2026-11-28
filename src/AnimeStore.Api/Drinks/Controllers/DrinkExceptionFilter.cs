using Koi.Web.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using DrinkCategory = Koi.Web.Models.Category;
using DrinkStoreCity = Koi.Web.Models.StoreCity;

namespace AnimeStore.Api.Drinks.Controllers;

internal sealed class DrinkExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var error = context.Exception switch
        {
            AppException exception => exception.Error,
            DbUpdateConcurrencyException => ErrorCode.DATA_CONFLICT,
            DbUpdateException
            {
                InnerException: PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation } postgres,
            } exception when postgres.ConstraintName == "FK_Drinks_Category_CategoryId"
                && exception.Entries.Any(entry => entry.State == EntityState.Deleted && entry.Entity is DrinkCategory)
                => ErrorCode.CATEGORY_HAS_DRINKS,
            DbUpdateException
            {
                InnerException: PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation } postgres,
            } exception when postgres.ConstraintName == "FK_Stores_StoreCities_CityId"
                && exception.Entries.Any(entry => entry.State == EntityState.Deleted && entry.Entity is DrinkStoreCity)
                => ErrorCode.STORE_CITY_HAS_STORES,
            _ => null,
        };

        if (error is not null)
        {
            context.Result = new ObjectResult(new { error.Code, error.Message }) { StatusCode = error.StatusCode };
        }
    }
}
