using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Branches
{
    public class GetBranchQueryResult
    {
        public int Id { get; set; }
        public string BranchName { get; set; }
        public string Address { get; set; }
    }
}
