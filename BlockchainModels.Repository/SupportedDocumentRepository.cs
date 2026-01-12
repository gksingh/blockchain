using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Repository
{
   public class SupportedDocumentRepository
    {
        //public PropertyInformation GetPropertyInformationById(int id)
        //{
        //    using (var dbContext = new DataContext())
        //    {
        //        return dbContext.PropertyInformations.Where(x => x.Id == id).FirstOrDefault();
        //    }
        //}

        public List<SupportedDocument> GetSupportedDocumentByFileNo(string fileNo)
        {
            using (var dbContext = new DataContext())
            {
                return dbContext.SupportedDocuments.Where(x => x.FileNo == fileNo).ToList();
            }
        }

    }
}
