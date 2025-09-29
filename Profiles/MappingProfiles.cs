using AutoMapper;
using EshopApi.Models;
using EshopApi.DTOs;

namespace EshopApi.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Customer mappings
            CreateMap<Customer, CustomerDTO>()
                .ForMember(dest => dest.Orders, opt => opt.MapFrom(src => src.Orders));
            CreateMap<Order, OrderSummaryDTO>();
            CreateMap<CustomerDTO, Customer>();

            // Order mappings
            CreateMap<Order, OrderDTO>()
                .ForMember(dest => dest.Customer, opt => opt.MapFrom(src => src.Customer))
                .ForMember(dest => dest.SalesPerson, opt => opt.MapFrom(src => src.SalesPersons))
                .ForMember(dest => dest.OrderItems, opt => opt.MapFrom(src => src.OrderItems));
            CreateMap<Customer, CustomerSummaryDTO>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName + " " + src.LastName));
            CreateMap<SalesPerson, SalesPersonSummaryDTO>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FirstName + " " + src.LastName));
            CreateMap<OrderItem, OrderItemDTO>();
            CreateMap<Product, ProductSummaryDTO>();
            CreateMap<OrderDTO, Order>();

            // مشابه برای بقیه: SalesPerson, Product, OrderItem
            CreateMap<SalesPerson, SalesPersonDTO>()
                .ForMember(dest => dest.Orders, opt => opt.MapFrom(src => src.Orders));
            CreateMap<SalesPersonDTO, SalesPerson>();

            CreateMap<Product, ProductDTO>();
            CreateMap<ProductDTO, Product>();

            CreateMap<OrderItem, OrderItemDTO>()
                .ForMember(dest => dest.Product, opt => opt.MapFrom(src => src.Product));
            CreateMap<OrderItemDTO, OrderItem>();
        }
    }
}








