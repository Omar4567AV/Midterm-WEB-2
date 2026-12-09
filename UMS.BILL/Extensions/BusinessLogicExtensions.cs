using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using UMS.BILL.Services;

namespace UMS.BILL.Extensions
{
    public static class BusinessLogicExtensions
    {
        public static IServiceCollection AddBusinessLogicServices(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg => { }, typeof(BusinessLogicExtensions).Assembly);
            services.AddScoped<IRegestrionService, RegestrionService>();
            return services;
        }
    }
}
