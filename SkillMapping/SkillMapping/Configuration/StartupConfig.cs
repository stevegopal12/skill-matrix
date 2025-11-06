using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using System.Reflection;
using System.Text;

namespace SkillMapping.Configuration
{
    public static class StartupConfig
    {
        public static void AddStandardServices(this WebApplicationBuilder builder, string policyName)
        {
            builder.Services.AddEndpointsApiExplorer();
            builder.AddAuthenticationCookieService(policyName);
            builder.AddAuthenticationJwtBearerService(policyName);
            builder.AddSwaggerServices();
        }

        public static void AddAuthenticationCookieService(this WebApplicationBuilder builder, string policyName)
        {
            builder.Services.AddAuthentication(options =>
                {
                    options.DefaultScheme = IdentityConstants.ApplicationScheme;
                    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
                    options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
                })
                .AddIdentityCookies();
        }

        public static void AddAuthenticationJwtBearerService(this WebApplicationBuilder builder, string policyName)
        {
            builder.Services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;

                })
                .AddJwtBearer(options =>
                {
                    options.SaveToken = true;
                    options.RequireHttpsMetadata = false;
                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true, // <-- check exp
                        ClockSkew = TimeSpan.Zero, 
                        //ValidateIssuerSigningKey = true,
                        ValidAudience = builder.Configuration["JWT:ValidAudience"],
                        ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secret"]))
                    };
                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                            {
     
                                context.HttpContext.Items["TokenExpired"] = true;
                                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                                context.Response.ContentType = "application/json";
                                return context.Response.WriteAsync(JsonConvert.SerializeObject(new
                                {
                                    Message = "Token expired",
                                    StatusCode = StatusCodes.Status401Unauthorized
                                }));
                            }
                            return Task.CompletedTask;
                        }
                    };
                });

        }

        public static void AddSwaggerServices(this WebApplicationBuilder builder)
        {
            var securityScheme = new OpenApiSecurityScheme()
            {
                Name = "Authorization",
                Description = "JWT Authorization header using the Bearer scheme.",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT"
            };

            var securityRequirement = new OpenApiSecurityRequirement
            {
                {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Id = "bearerAuth",
                        Type = ReferenceType.SecurityScheme
                    }
                },
                new string[] { }
                }
            };

            builder.Services.AddSwaggerGen(opts =>
            {
                opts.AddSecurityDefinition("bearerAuth", securityScheme);
                opts.AddSecurityRequirement(securityRequirement);
                opts.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
                {
                    Description = "Api Key Authentication",
                    Type = SecuritySchemeType.ApiKey,
                    Name = "Token",
                    In = ParameterLocation.Header,
                    Scheme = "ApiKeyScheme"
                });

                var scheme = new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Id = "ApiKey",
                        Type = ReferenceType.SecurityScheme
                    },
                    In = ParameterLocation.Header
                };

                var requirement = new OpenApiSecurityRequirement
                {
                    { scheme, new List<string>() }
                };

                opts.AddSecurityRequirement(requirement);

                var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                //opts.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));

                opts.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "API",
                    Description = "Demo API"
                });
            });
        }
    }
}