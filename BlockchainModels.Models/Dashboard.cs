using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlockchainModels.Models
{
    public class Dashboard
    {
        public int? BlockBorrowers { get; set; }
        public int? StaticBorrowers { get; set; }
        public int? TotalBorrowers { get; set; }
        public int? BlockProperty { get; set; }
        public int? StaticProperty { get; set; }
        public int? TotalProperty { get; set; }
        public int? TotalBlock { get; set; }

    }
}
