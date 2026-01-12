using BlockchainModels.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Interface
{
  public interface IUWInformationRepository
    {
        List<UWDealDetail> getUWDealDetailInformation();
    }
}
