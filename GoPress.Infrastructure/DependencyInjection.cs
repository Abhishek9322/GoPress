using GoPress.Infrastructure.Data;
using GoPress.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using GoPress.Application.Comman.Behaviors;
using GoPress.Application.Features.AdminApproval.Approved.Command;
using MediatR;
using GoPress.Application.Interfaces.Repositories;
using GoPress.Application.Interfaces.Services;
using GoPress.Infrastructure.Services;
using GoPress.Application.Interfaces.Caching;
using GoPress.Infrastructure.Caching;
using GoPress.Application.Features.AdminApproval.Approved.Validator;

namespace GoPress.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this
            IServiceCollection service,
            IConfiguration configuration)
        {
            //datbse 
            service.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("StartConnection"));
            });


            service.AddValidatorsFromAssemblyContaining<ApproveUserCommandValidator>();
            service.AddTransient(typeof(IPipelineBehavior<,>),typeof(ValidationBehavior<,>));

            // Repository and interface and the service inject here 
            service.AddScoped<IUserRepository, UserRepository>();
            service.AddScoped<IPasswordHasher, PasswordHasher>();
            service.AddScoped<IJwtService,JwtService>();
            service.AddScoped<IOrderRepository, OrderRepository>();
            service.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            service.AddScoped<IShopOwnerClothPriceRepository, ShopOwnerClothPriceRepository>();
            service.AddScoped<IAdminRepository, AdminRepository>();
            service.AddScoped<IAdminUserManegementRepository, AdminUserManegementRepository>();
            service.AddScoped<IProfileRepository, ProfileRepository>();
            service.AddScoped<IDashBoardRepository, DashBoardRepository>();
            service.AddScoped<ISearchRepository, SearchRepository>();
            service.AddScoped<ISupportTicketRepository, SupportTicketRepository>();

            service.AddScoped<IOtpGanraterRepository, OtpGanraterRepository>();
            service.AddHttpClient<ISmsService, SmsService>();
            service.AddScoped<IOtpService, OtpService>();
            service.AddScoped<IOrderDeliveryOtpRepository, OrderDeliveryOtpRepository>();   


            service.AddSingleton<ICacheService, CacheService>();
            service.AddMemoryCache();

            service.AddScoped<IRedisCacheService, RedisCacheService>();

            return service;
        }

    }
}
