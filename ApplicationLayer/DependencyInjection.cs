using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer
{
    public static class DependencyInjection
    {
        // Hear i rejester all the dipendence pakejes and servises from ApplicationLayer

        public static IServiceCollection AddApplication(this IServiceCollection servises) 
        {

            var assembly = typeof(DependencyInjection).Assembly;

            servises.AddMediatR(configuration => configuration.RegisterServicesFromAssemblies(assembly));

            servises.AddAutoMapper(assembly);

            return servises;

        }

    }
}
