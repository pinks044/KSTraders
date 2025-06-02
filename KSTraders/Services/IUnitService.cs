using KSTraders.Models;
using System.Collections.Generic;

namespace KSTraders.Services
{
    public interface IUnitService
    {
        List<UnitModel> GetAllUnits();
    }
}
