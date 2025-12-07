using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.PresentationContract.ResponseModels.Branches
{
    public class BranchResponse
    {
        public int Id { get; set; }
        public string BranchName { get; set; }
        public string Address { get; set; }

        public int CustomerCount { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
