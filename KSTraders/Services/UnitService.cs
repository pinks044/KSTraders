using Dapper;
using KSTraders.Models;
using System.Collections.Generic;

namespace KSTraders.Services
{
    public class UnitService : IUnitService
    {
        private readonly ISqlHelper _sqlHelper;

        public UnitService(ISqlHelper sqlHelper)
        {
            _sqlHelper = sqlHelper;
        }

        public List<UnitModel> GetAllUnits()
        {
            return _sqlHelper.QuerySP<UnitModel>("usp_GetUnits", new DynamicParameters()).ToList();
        }
    }
}
