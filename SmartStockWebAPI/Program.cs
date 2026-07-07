using Microsoft.AspNetCore.OData;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using CloudinaryDotNet;
using Services.Inventory.Interfaces;
using Services.Inventory.Implements;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using SmartStockWebAPI.Services.Interfaces;
using SmartStockWebAPI.Services.Implements;
using Microsoft.AspNetCore.DataProtection;
using SmartStockWebAPI.Middlewares;
using SmartStockWebAPI.Mappers;
using BusinessObjects.Product;
using BusinessObjects.Inventory;
using BusinessObjects.Issue;
using SmartStockWebAPI.DTOs.Stock.Response;
using SmartStockWebAPI.DTOs.Identity;

namespace SmartStockWebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.Configure<Security.JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
            builder.Services.AddScoped<Security.IJwtService, Security.JwtService>();

            var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<Security.JwtSettings>();
            var key = System.Text.Encoding.ASCII.GetBytes(jwtSettings.SecretKey);

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false; // Set to true in prod
                options.SaveToken = true;
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

            builder.Services.AddControllers(options =>
            {
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            }).AddJsonOptions(options => 
            {
                options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
            })
            .ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(e => e.Value.Errors.Count > 0)
                        .Select(e => new 
                        {
                            field = e.Key,
                            message = e.Value.Errors.First().ErrorMessage
                        }).ToList();

                    var response = SmartStockWebAPI.Common.Responses.ApiResponse<object>.Fail(400, SmartStockWebAPI.Common.Constants.SystemMessages.VALIDATION_FAILED, errors);
                    return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(response);
                };
            }).AddOData(opt => opt
                .Select()
                .Filter()
                .OrderBy()
                .Expand()
                .Count()
                .SetMaxTop(100)
                .AddRouteComponents("odata", GetEdmModel()));

            // ================== DI REGISTRATION ==================
            builder.Services.AddScoped<global::Services.Identity.Interfaces.IAuthService, global::Services.Identity.Implements.AuthService>();
            builder.Services.AddScoped<global::Repositories.Adjustment.Interfaces.IStockAdjustmentRepository, global::Repositories.Adjustment.Implements.StockAdjustmentRepository>();
            builder.Services.AddScoped<global::Services.Adjustment.Interfaces.IStockAdjustmentService, global::Services.Adjustment.Implements.StockAdjustmentService>();
            builder.Services.AddScoped<global::Repositories.Audit.Interfaces.IAuditLogRepository, global::Repositories.Audit.Implements.AuditLogRepository>();
            builder.Services.AddScoped<global::Services.Audit.Interfaces.IAuditLogService, global::Services.Audit.Implements.AuditLogService>();
            builder.Services.AddScoped<global::Repositories.Identity.Interfaces.IPermissionRepository, global::Repositories.Identity.Implements.PermissionRepository>();
            builder.Services.AddScoped<global::Services.Identity.Interfaces.IPermissionService, global::Services.Identity.Implements.PermissionService>();
            builder.Services.AddScoped<global::Repositories.Identity.Interfaces.IRoleRepository, global::Repositories.Identity.Implements.RoleRepository>();
            builder.Services.AddScoped<global::Services.Identity.Interfaces.IRoleService, global::Services.Identity.Implements.RoleService>();
            builder.Services.AddScoped<global::Repositories.Identity.Interfaces.IRolePermissionRepository, global::Repositories.Identity.Implements.RolePermissionRepository>();
            builder.Services.AddScoped<global::Services.Identity.Interfaces.IRolePermissionService, global::Services.Identity.Implements.RolePermissionService>();
            builder.Services.AddScoped<global::Repositories.Identity.Interfaces.IUserRepository, global::Repositories.Identity.Implements.UserRepository>();
            builder.Services.AddScoped<global::Services.Identity.Interfaces.IUserService, global::Services.Identity.Implements.UserService>();
            builder.Services.AddScoped<global::Repositories.Inventory.Interfaces.IInventoryCountDetailRepository, global::Repositories.Inventory.Implements.InventoryCountDetailRepository>();
            builder.Services.AddScoped<global::Services.Inventory.Interfaces.IInventoryCountDetailService, global::Services.Inventory.Implements.InventoryCountDetailService>();
            builder.Services.AddScoped<global::Repositories.Inventory.Interfaces.IInventoryCountSessionRepository, global::Repositories.Inventory.Implements.InventoryCountSessionRepository>();
            builder.Services.AddScoped<global::Services.Inventory.Interfaces.IInventoryCountSessionService, global::Services.Inventory.Implements.InventoryCountSessionService>();
            builder.Services.AddScoped<global::Repositories.Issue.Interfaces.IGoodsIssueRepository, global::Repositories.Issue.Implements.GoodsIssueRepository>();
            builder.Services.AddScoped<global::Services.Issue.Interfaces.IGoodsIssueService, global::Services.Issue.Implements.GoodsIssueService>();
            builder.Services.AddScoped<global::Repositories.Issue.Interfaces.IGoodsIssueDetailRepository, global::Repositories.Issue.Implements.GoodsIssueDetailRepository>();
            builder.Services.AddScoped<global::Services.Issue.Interfaces.IGoodsIssueDetailService, global::Services.Issue.Implements.GoodsIssueDetailService>();
            builder.Services.AddScoped<global::Repositories.Issue.Interfaces.IIssueDetailSerialRepository, global::Repositories.Issue.Implements.IssueDetailSerialRepository>();
            builder.Services.AddScoped<global::Services.Issue.Interfaces.IIssueDetailSerialService, global::Services.Issue.Implements.IssueDetailSerialService>();
            builder.Services.AddScoped<global::Repositories.Procurement.Interfaces.IGoodsReceiptRepository, global::Repositories.Procurement.Implements.GoodsReceiptRepository>();
            builder.Services.AddScoped<global::Services.Procurement.Interfaces.IGoodsReceiptService, global::Services.Procurement.Implements.GoodsReceiptService>();
            builder.Services.AddScoped<global::Repositories.Procurement.Interfaces.IGoodsReceiptDetailRepository, global::Repositories.Procurement.Implements.GoodsReceiptDetailRepository>();
            builder.Services.AddScoped<global::Services.Procurement.Interfaces.IGoodsReceiptDetailService, global::Services.Procurement.Implements.GoodsReceiptDetailService>();
            builder.Services.AddScoped<global::Repositories.Procurement.Interfaces.IReceiptDetailSerialRepository, global::Repositories.Procurement.Implements.ReceiptDetailSerialRepository>();
            builder.Services.AddScoped<global::Services.Procurement.Interfaces.IReceiptDetailSerialService, global::Services.Procurement.Implements.ReceiptDetailSerialService>();
            builder.Services.AddScoped<global::Repositories.Product.Interfaces.IBrandRepository, global::Repositories.Product.Implements.BrandRepository>();
            builder.Services.AddScoped<global::Services.Product.Interfaces.IBrandService, global::Services.Product.Implements.BrandService>();
            builder.Services.AddScoped<global::Repositories.Product.Interfaces.ICategoryRepository, global::Repositories.Product.Implements.CategoryRepository>();
            builder.Services.AddScoped<global::Services.Product.Interfaces.ICategoryService, global::Services.Product.Implements.CategoryService>();
            builder.Services.AddScoped<global::Repositories.Product.Interfaces.IProductRepository, global::Repositories.Product.Implements.ProductRepository>();
            builder.Services.AddScoped<global::Services.Product.Interfaces.IProductService, global::Services.Product.Implements.ProductService>();
            builder.Services.AddScoped<global::Repositories.Product.Interfaces.IProductVariantRepository, global::Repositories.Product.Implements.ProductVariantRepository>();
            builder.Services.AddScoped<global::Services.Product.Interfaces.IProductVariantService, global::Services.Product.Implements.ProductVariantService>();
            builder.Services.AddScoped<global::Repositories.Product.Interfaces.IProductUnitRepository, global::Repositories.Product.Implements.ProductUnitRepository>();
            builder.Services.AddScoped<global::Services.Product.Interfaces.IProductUnitService, global::Services.Product.Implements.ProductUnitService>();
            builder.Services.AddScoped<global::Repositories.Product.Interfaces.ISupplierRepository, global::Repositories.Product.Implements.SupplierRepository>();
            builder.Services.AddScoped<global::Services.Product.Interfaces.ISupplierService, global::Services.Product.Implements.SupplierService>();
            builder.Services.AddScoped<global::Repositories.Product.Interfaces.IUnitRepository, global::Repositories.Product.Implements.UnitRepository>();
            builder.Services.AddScoped<global::Services.Product.Interfaces.IUnitService, global::Services.Product.Implements.UnitService>();
            builder.Services.AddScoped<global::Repositories.Stock.Interfaces.IBatchRepository, global::Repositories.Stock.Implements.BatchRepository>();
            builder.Services.AddScoped<global::Services.Stock.Interfaces.IBatchService, global::Services.Stock.Implements.BatchService>();
            builder.Services.AddScoped<global::Repositories.Stock.Interfaces.ISerialRepository, global::Repositories.Stock.Implements.SerialRepository>();
            builder.Services.AddScoped<global::Services.Stock.Interfaces.ISerialService, global::Services.Stock.Implements.SerialService>();
            builder.Services.AddScoped<global::Repositories.Stock.Interfaces.IStockBalanceRepository, global::Repositories.Stock.Implements.StockBalanceRepository>();
            builder.Services.AddScoped<global::Services.Stock.Interfaces.IStockBalanceService, global::Services.Stock.Implements.StockBalanceService>();
            builder.Services.AddScoped<global::Repositories.Stock.Interfaces.IStockMovementRepository, global::Repositories.Stock.Implements.StockMovementRepository>();
            builder.Services.AddScoped<global::Services.Stock.Interfaces.IStockMovementService, global::Services.Stock.Implements.StockMovementService>();
            builder.Services.AddScoped<global::Repositories.Warehouse.Interfaces.IStorageLocationRepository, global::Repositories.Warehouse.Implements.StorageLocationRepository>();
            builder.Services.AddScoped<global::Services.Warehouse.Interfaces.IStorageLocationService, global::Services.Warehouse.Implements.StorageLocationService>();
            builder.Services.AddScoped<global::Repositories.Warehouse.Interfaces.IWarehouseRepository, global::Repositories.Warehouse.Implements.WarehouseRepository>();
            builder.Services.AddScoped<global::Services.Warehouse.Interfaces.IWarehouseService, global::Services.Warehouse.Implements.WarehouseService>();
            
            // Cloudinary Configuration
            var cloudinary = new Cloudinary(new Account(
                "de2jy5i6j",
                "438895529621723",
                "baI-GVnHkVLrahz80yN5UMyelPQ"
            ));
            builder.Services.AddSingleton(cloudinary);
            builder.Services.AddScoped<ICloudinaryService, CloudinaryService>();
            
            builder.Services.AddAutoMapper(typeof(ProductMapper));
            builder.Services.AddValidatorsFromAssemblyContaining<SmartStockWebAPI.Validators.UnitCreateValidator>();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
            });

            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

    
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseCors();

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            // Seed and Migrate Database
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    using var context = new DataAccessLayer.SmartStockContext();
                    try
                    {
                        context.Database.Migrate();
                    }
                    catch (Exception migrationEx)
                    {
                        var logger = services.GetRequiredService<ILogger<Program>>();
                        logger.LogWarning(migrationEx, "Migration skipped/failed (possibly tables already exist). Proceeding to seed data.");
                    }
                    DataAccessLayer.DbInitializer.Initialize(context);
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred while seeding the database.");
                }
            }

            app.Run();
        }

        private static IEdmModel GetEdmModel()
        {
            var odataBuilder = new ODataConventionModelBuilder();
            odataBuilder.EnableLowerCamelCase();
            odataBuilder.EntitySet<Product>("Products");
            odataBuilder.EntitySet<ProductVariant>("ProductVariants");
            odataBuilder.EntitySet<InventoryCountSession>("InventoryCountSessions");
            odataBuilder.EntitySet<GoodsIssue>("GoodsIssues");
            odataBuilder.EntitySet<UserListResponseDTO>("Users");
            odataBuilder.EntitySet<StockMovementResponseDTO>("StockMovements");
            odataBuilder.EntitySet<BatchResponseDTO>("Batchs");
            odataBuilder.EntitySet<SerialResponseDTO>("Serials");
            return odataBuilder.GetEdmModel();
        }
    }
}
