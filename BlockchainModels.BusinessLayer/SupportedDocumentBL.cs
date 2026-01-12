using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.BusinessLayer
{
   public class SupportedDocumentBL
    {
        public void saveSupportedDocument(int borrowerId,string fileNo,string documentName, string comments,  string filename)
        {
            SupportedDocument supportedDocument = new SupportedDocument();
            using (var dbContext = new DataContext())
            {
                supportedDocument.BorrowerId = borrowerId;
                supportedDocument.FileNo = borrowerId+"";
                supportedDocument.DocumentName = documentName;
                supportedDocument.Comments = comments;
                supportedDocument.DocumentFile = filename;
                supportedDocument.CreatedAt = DateTime.Now;
                dbContext.SupportedDocuments.Add(supportedDocument);
                dbContext.SaveChanges();
            }
        }
    }
}
