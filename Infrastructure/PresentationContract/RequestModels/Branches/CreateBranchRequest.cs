using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.PresentationContract.RequestModels.Branches
{
    public class CreateBranchRequest
    {
        public string BranchName { get; set; }
        public string Address { get; set; }
    }
}
