

using System.Linq.Expressions;
using corr.ctidb.dbcontext;

namespace corr.integration.ctidb.model
{
    public partial class CTIDBEntities
    {
        public const int BoolTrue = 1;
        public const int BoolFalse = 0;

        public static bool IsFieldValueUnique<T>(
            CorrDataDbContext context,
            Func<CorrDataDbContext, IQueryable<T>> getBaseQuery,
            Expression<Func<T, bool>> predicate) where T : class
        {
            var query = getBaseQuery(context);
            return !query.Any(predicate);
        }
    }


}
