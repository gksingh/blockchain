using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Repository
{
    public class RentRollRepository
    {
        public List<RentRoll> getRentRoll()
        {
            var lstRentRoll = new List<RentRoll>();
            using (var dbContext = new DataContext())
            {
                lstRentRoll = dbContext.RentRolls.ToList();
            }
            return lstRentRoll;
        }

    }
}
