using CodaQue.Request;
using System.Data.Common;
using System.Threading.Tasks;

namespace CodaQue.Connect
{
    /// <summary>Provides static and extension methods for querying data from a database.</summary>
    public static class Select
    {
        /// <summary>Selects a data table from the database.</summary>
        /// <param name="dbProviderFactory">The database provider factory.</param>
        /// <param name="queryInfo">Query information which includes connection details.</param>
        /// <param name="resultTableInfoUnit">Query execution information unit.</param>
        /// <param name="queryAdditionalInfo">Additional query information.</param>
        /// <returns>True if the data table was obtained successfully.</returns>
        public static bool SelectDataTable(
            this DbProviderFactory dbProviderFactory,
            DbQueryInfo queryInfo,
            ResultTableUnit resultTableInfoUnit,
            string? queryAdditionalInfo = null)
        {
            if (!queryInfo.IsValid(resultTableInfoUnit))
                return false;

            return dbProviderFactory.SelectDataTable(
                queryInfo.ConnectionInfo!.ConnectionString,
                queryInfo,
                resultTableInfoUnit,
                queryAdditionalInfo);
        }

        /// <summary>Asynchronously selects a data table from the database.</summary>
        /// <param name="dbProviderFactory">The database provider factory.</param>
        /// <param name="queryInfo">Query information which includes connection details.</param>
        /// <param name="resultTableInfoUnit">Query execution information unit.</param>
        /// <param name="queryAdditionalInfo">Additional query information.</param>
        /// <returns>True if the data table was obtained successfully.</returns>
        public static async Task<bool> SelectDataTableAsync(
            this DbProviderFactory dbProviderFactory,
            DbQueryInfo queryInfo,
            ResultTableUnit resultTableInfoUnit,
            string? queryAdditionalInfo = null)
        {
            if (!queryInfo.IsValid(resultTableInfoUnit))
                return false;

            return await dbProviderFactory.SelectDataTableAsync(
                queryInfo.ConnectionInfo!.ConnectionString,
                queryInfo,
                resultTableInfoUnit,
                queryAdditionalInfo);
        }
    }
}