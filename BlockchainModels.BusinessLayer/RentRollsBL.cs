using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using BlockchainModels.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.BusinessLayer
{
   public class RentRollsBL
    {
        RentRollRepository rentRollRepository = new RentRollRepository();
        public List<RentRoll> getRentRoll()
        {
            var lstRentRoll = new List<RentRoll>();
            lstRentRoll = rentRollRepository.getRentRoll();
            return lstRentRoll;
        }
        public RentRoll RentRollsDelete(int Id)
        {
            RentRoll objRentRoll = new RentRoll();

            using (var dbContext = new DataContext())
            {
                try
                {
                    objRentRoll = dbContext.RentRolls.Where(x => x.Id == Id).FirstOrDefault();
                    dbContext.RentRolls.Remove(objRentRoll);
                    dbContext.SaveChanges();

                }
                catch (Exception ex)
                {
                    throw ex;
                }

                return objRentRoll;
            }
        }

    }
}
