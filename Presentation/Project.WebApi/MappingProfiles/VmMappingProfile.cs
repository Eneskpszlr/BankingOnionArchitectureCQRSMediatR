using AutoMapper;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Accounts;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Branches;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Customers;
using Project.Application.CqrsAndMediatr.Cqrs.Commands.Transactions;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Accounts;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Branches;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Customers;
using Project.Application.CqrsAndMediatr.Cqrs.Results.ReadResults.Transactions;
using Project.Application.DTOClasses;
using Project.PresentationContract.RequestModels.Accounts;
using Project.PresentationContract.RequestModels.Branches;
using Project.PresentationContract.RequestModels.Customers;
using Project.PresentationContract.RequestModels.Transactions;
using Project.PresentationContract.ResponseModels.Accounts;
using Project.PresentationContract.ResponseModels.Branches;
using Project.PresentationContract.ResponseModels.Customers;
using Project.PresentationContract.ResponseModels.Transactions;

namespace Project.WebApi.MappingProfiles
{
    public class VmMappingProfile : Profile
    {
        public VmMappingProfile()
        {
            CreateMap<CreateCustomerRequest, CreateCustomerCommand>();
            CreateMap<UpdateCustomerRequest, UpdateCustomerCommand>();
            CreateMap<GetCustomerByIdQueryResult, CustomerResponse>();
            CreateMap<GetCustomerQueryResult, CustomerResponse>();

            CreateMap<CreateAccountRequest, CreateAccountCommand>();
            CreateMap<UpdateAccountRequest, UpdateAccountCommand>();
            CreateMap<GetAccountByIdQueryResult, AccountResponse>();
            CreateMap<GetAccountQueryResult, AccountResponse>();

            CreateMap<CreateBranchRequest, CreateBranchCommand>();
            CreateMap<UpdateBranchRequest, UpdateBranchCommand>();
            CreateMap<GetBranchByIdQueryResult, BranchResponse>();
            CreateMap<GetBranchQueryResult, BranchResponse>();

            CreateMap<DepositTransactionRequest, DepositTransactionCommand>();
            CreateMap<WithdrawTransactionRequest, WithdrawTransactionCommand>();
            CreateMap<TransferTransactionRequest, TransferTransactionCommand>();

            CreateMap<GetTransactionByIdQueryResult, TransactionResponse>();
            CreateMap<GetTransactionQueryResult, TransactionResponse>();
        }
    }
}
