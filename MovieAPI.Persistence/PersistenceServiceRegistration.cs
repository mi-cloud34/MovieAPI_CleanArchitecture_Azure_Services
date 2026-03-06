using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MovieAPI.Application.Services.Repositories;
using MovieAPI.Persistence.Context;
using MovieAPI.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAPI.Persistence
{
    public static class PersistenceServiceRegistration
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services,
                                                                IConfiguration configuration)
        {
            services.AddDbContext<BaseDbContext>(options =>
     options.UseNpgsql(
         configuration.GetConnectionString("PostgreSql")
     ));

            // Alias registration so any component asking for DbContext gets BaseDbContext
            services.AddScoped<DbContext>(provider => provider.GetRequiredService<BaseDbContext>());

            services.AddScoped<ICastRepository, CastRepository>();
            services.AddScoped<IMovieRepository, MovieRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IRelatedMovieRepository, RelatedMovieRepository>();
            services.AddScoped<IUserRepository , UserRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<IEmailAuthenticatorRepository, EmailAuthenticatorRepository>();
            services.AddScoped<IOtpAuthenticatorRepository, OtpAuthenticatorRepository>();
            services.AddScoped<IUserImageRepository, UserImageRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IReviewRepository, ReviewRepository>();
            services.AddScoped<ISerieRepository, SeriesRepository>();
            services.AddScoped<ITagRepository, TagRepository>();
           
            return services;
        }
    }

}