using AutoMapper;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Accounts;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Branches;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Customers;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Transactions;
using Project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Project.Application.MappingProfiles
{
    public class CqrsMappingProfile : Profile
    {
        public CqrsMappingProfile()
        {
            CreateMap<Account, GetAccountByIdQueryResult>();
            CreateMap<Account, GetAccountQueryResult>();

            CreateMap<Branch, GetBranchByIdQueryResult>();
            CreateMap<Branch, GetBranchQueryResult>();

            CreateMap<Customer, GetCustomerByIdQueryResult>();
            CreateMap<Customer, GetCustomerQueryResult>();

            CreateMap<Transaction, GetTransactionByIdQueryResult>();
            CreateMap<Transaction, GetTransactionQueryResult>();
        }
    }
}