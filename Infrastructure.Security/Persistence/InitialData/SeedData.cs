using Domain.MainModule.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Domain.MainModule.Entities.Identity;
using Action = Domain.MainModule.Entities.Business.Action;
using Domain.MainModule.Enums;
using Domain.MainModule.Entities.Business;
using System.Data;
using Infrastructure.Security.Migrations;

namespace Infrastructure.Security.Persistence.InitialData
{
    public class SeedData
    {
        class Rols
        {
            public const string SuperAdmin = "Administrador principal";
            public const string Administrador = "Administrator";
            public const string Tecnico = "Técnico";
            public const string Secretaria = "Secretaria";
        }
        public static void Initialize(ApplicationDbContext context)
        {
            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }


            InitActions(context);
            CreateRols(context);
            CreateModules(context);
            CreateRolsPermisions(context);

            CreateBranches(context);
            CreateUsers(context);

            InitCurrencies(context);
            InitConfiguration(context);

            CreatePaymentModes(context);

            /* Init providers */
            if (!context.Providers.Any())
            {
                context.Providers.AddRange(new List<Domain.MainModule.Entities.Business.Provider>
                {
                    new Domain.MainModule.Entities.Business.Provider()
                    {
                       Name = "Juan",
                       Description = "-",
                       Email = "juan@gmail.com",
                       Empresa = "JF",
                       PhoneNumber = "43523323",
                       Info = "-",
                       Web = "www.jf.com"
                    },
                    new Domain.MainModule.Entities.Business.Provider()
                    {
                       Name = "Pepe",
                       Description = "-",
                       Email = "pepe@gmail.com",
                       Empresa = "PF",
                       PhoneNumber = "54244432",
                       Info = "-",
                       Web = "www.pf.com"
                    }
                });
                context.SaveChanges();
            }

            /* Init warehouses */
            if (!context.Warehouses.Any())
            {
                context.Warehouses.AddRange(new List<Warehouse>
                {
                    new Warehouse() {
                        Active = true,
                        Description = "Para almacenar todos los productos del negocio",
                        Name = "Almacén principal"
                    },
                    new Warehouse() {
                        Active = true,
                        Description = "Para proveer directamente a la tienda",
                        Name = "Almacén de la tienda"
                    }
                });
                context.SaveChanges();
            }

            /* Init InventoryMovementTypes */
            if (!context.InventoryMovementTypes.Any())
            {
                context.InventoryMovementTypes.AddRange(new List<InventoryMovement>
                {
                    new InventoryMovement()
                    {
                        Type = InventoryMovementType.Inbound,
                        Name = "Entrada"
                    },
                    new InventoryMovement()
                    {
                        Type = InventoryMovementType.Outbound,
                        Name = "Salida"
                    },
                    new InventoryMovement()
                    {
                        Type = InventoryMovementType.Transfer,
                        Name = "Transferencia entre almacenes"
                    },
                    new InventoryMovement()
                    {
                        Type = InventoryMovementType.Adjustment,
                        Name = "Reajuste"
                    }
                });
                context.SaveChanges();
            }

            /* Init categories */
            if (!context.ProductCategores.Any())
            {
                context.ProductCategores.AddRange(new List<ProductCategory>
                {
                    new ProductCategory()
                    {
                        Name = "Teléfonos",
                        Description = ""
                    },
                   new ProductCategory()
                    {
                        Name = "Audífonos",
                        Description = ""
                    },
                });
                context.SaveChanges();
            }


        }



        private static void InitConfiguration(ApplicationDbContext context)
        {
            if (!context.Configurations.Any(x => (x.Type == ConfigurationType.Order) && (x.Key == "Prefix") ))
            {
                context.Configurations.Add(new Configuration()
                {
                    Key = "Prefix",
                    Value = "ORD",
                    Type = ConfigurationType.Order,
                    IsEncrypted = false
                });
            }

            if (!context.Configurations.Any(x => (x.Type == ConfigurationType.Order) && (x.Key == "NextOrder")))
            {
                context.Configurations.Add(new Configuration()
                {
                    Key = "NextOrder",
                    Value = "0",
                    Type = ConfigurationType.Order,
                    IsEncrypted = false
                });
            }

            if (!context.Configurations.Any(x => (x.Type == ConfigurationType.Terms) && (x.Key == "Terms")))
            {
                context.Configurations.Add(new Configuration()
                {
                    Key = "Terms",
                    Value = "",
                    Type = ConfigurationType.Terms,
                    IsEncrypted = false
                });
            }

            if (!context.Configurations.Any(x => (x.Type == ConfigurationType.ExchangeCurrency) && (x.Key == "ExchangeCurrency")))
            {
                context.Configurations.Add(new Configuration()
                {
                    Key = "ExchangeCurrency",
                    Value = "CUP",
                    Type = ConfigurationType.ExchangeCurrency,
                    IsEncrypted = false
                });
            }

            if (!context.Configurations.Any(x => (x.Type == ConfigurationType.DefCurrency) && (x.Key == "DefCurrency")))
            {
                context.Configurations.Add(new Configuration()
                {
                    Key = "DefCurrency",
                    Value = "USD",
                    Type = ConfigurationType.DefCurrency,
                    IsEncrypted = false
                });
            }

            if (!context.Configurations.Any(x => (x.Type == ConfigurationType.Sale) && (x.Key == "Prefix")))
            {
                context.Configurations.Add(new Configuration()
                {
                    Key = "Prefix",
                    Value = "ODV",
                    Type = ConfigurationType.Sale,
                    IsEncrypted = false
                });
            }

            if (!context.Configurations.Any(x => (x.Type == ConfigurationType.Sale) && (x.Key == "NextSale")))
            {
                context.Configurations.Add(new Configuration()
                {
                    Key = "NextSale",
                    Value = "0",
                    Type = ConfigurationType.Sale,
                    IsEncrypted = false
                });
            }

            if (!context.Configurations.Any(x => (x.Type == ConfigurationType.Finances) && (x.Key == "DefSaleWarehouse")))
            {
                context.Configurations.Add(new Configuration()
                {
                    Key = "DefSaleWarehouse",
                    Value = "0",
                    Type = ConfigurationType.Finances,
                    IsEncrypted = false
                });
            }

            if (!context.Configurations.Any(x => (x.Type == ConfigurationType.Purchase) && (x.Key == "Prefix")))
            {
                context.Configurations.Add(new Configuration()
                {
                    Key = "Prefix",
                    Value = "ODC",
                    Type = ConfigurationType.Purchase,
                    IsEncrypted = false
                });
            }

            if (!context.Configurations.Any(x => (x.Type == ConfigurationType.Purchase) && (x.Key == "NextPurchase")))
            {
                context.Configurations.Add(new Configuration()
                {
                    Key = "NextPurchase",
                    Value = "0",
                    Type = ConfigurationType.Purchase,
                    IsEncrypted = false
                });
            }

            context.SaveChanges();
        }


        private static void InitCurrencies(ApplicationDbContext context)
        {
            if (!context.Currencies.Any(x => x.Code == "CUP"))
            {
                context.Currencies.Add(new Currency()
                {
                    Name = "Pesos cubanos",
                    Code = "CUP",
                    ExchangeRate = 1,
                    Symbol = "$",
                    Active = true
                });
            }
            if (!context.Currencies.Any(x => x.Code == "MLC"))
            {
                context.Currencies.Add(new Currency()
                {
                    Name = "Moneda libremente convertible",
                    Code = "MLC",
                    ExchangeRate = 270,
                    Symbol = "$",
                    Active = true
                });
            }
            if (!context.Currencies.Any(x => x.Code == "USD"))
            {
                context.Currencies.Add(new Currency()
                {
                    Name = "Dólar estadounidense",
                    Code = "USD",
                    ExchangeRate = 350,
                    Symbol = "$",
                    Active = true
                });
            }
            if (!context.Currencies.Any(x => x.Code == "EUR"))
            {
                context.Currencies.Add(new Currency()
                {
                    Name = "Euro",
                    Code = "EUR",
                    ExchangeRate = 354,
                    Symbol = "€",
                    Active = true
                });
            }

            context.SaveChanges();
        }

        private static void CreateRols(ApplicationDbContext context)
        {
            var rolSuperAdmin = new ApplicationRole()
            {
                Name = Rols.SuperAdmin,
                NormalizedName = Rols.SuperAdmin,
            };

            CreateRol(context, rolSuperAdmin);

            var rolAdmin = new ApplicationRole()
            {
                Name = Rols.Administrador,
                NormalizedName = Rols.Administrador,
            };

            CreateRol(context, rolAdmin);

            var rolTecnico = new ApplicationRole()
            {
                Name = Rols.Tecnico,
                NormalizedName = Rols.Tecnico,
            };

            CreateRol(context, rolTecnico);

            var rolSecretaria = new ApplicationRole()
            {
                Name = Rols.Secretaria,
                NormalizedName = Rols.Secretaria,
            };

            CreateRol(context, rolSecretaria);

            context.SaveChanges();
        }

        private static void CreateRol(ApplicationDbContext context, ApplicationRole role)
        {
            if (!context.Roles.Any(x => x.Name == role.Name))
            {
                context.Roles.Add(role);
                context.SaveChanges();
            }
        }


        private static void CreateUsers(ApplicationDbContext context)
        {
            CreateUser(context, "jorge.mm@gmial.com", Rols.SuperAdmin, "123456789", Rols.SuperAdmin);
        }

        private static void CreateUser(ApplicationDbContext context, string email, string nombre, string password, string rolName)
        {
            var passHascher = new PasswordHasher<ApplicationUser>();
            var rol = context.Roles.FirstOrDefault(x => x.Name == rolName);


            if (!context.Users.Any(x => x.Email == email))
            {
                var user = new ApplicationUser()
                {
                    UserName = email,
                    FirtsName = nombre,
                    LastName = "",
                    NormalizedUserName = email,
                    Email = email,
                    NormalizedEmail = email,
                    PasswordHash = passHascher.HashPassword(null, password),
                    EmailConfirmed = true,
                    SecurityStamp = Guid.NewGuid().ToString()
                };

                context.Users.Add(user);
                context.SaveChanges();

                context.UserRoles.Add(new IdentityUserRole<int>
                {
                    RoleId = rol.Id,
                    UserId = user.Id
                });

                //
                var perms = context.RolPermissions.Where(x => x.RolId == rol.Id).Select(x => new UserPermission()
                {
                    User = user,
                    PermissionId = x.PermissionId
                }).ToList();

                context.UserPermissions.AddRange(perms);

                context.SaveChanges();
            }
        }

        private static void InitActions(ApplicationDbContext context)
        {
            if (!context.Actions.Any())
            {
                context.Actions.AddRange(new List<Action>
                {
                    new Action{Name = "View"},
                    new Action{Name = "Create"},
                    new Action{Name = "Update"},
                    new Action{Name = "Remove"},
                });
                context.SaveChanges();
            }
        }

        private static Module CreateModule(ApplicationDbContext context, int parent, string name, string code, string route)
        {
            var module = context.Modules.Where(x => x.Equals(name)).FirstOrDefault();
            if (module == null)
            {
                module = new Module { Name = name, Code = code, Route = route };
                if (parent > 0)
                    module.ParentModuleId = parent;
                return module;
            }

            return null;
        } 

        private static void CreateModules(ApplicationDbContext context)
        {
            //ventas, inventario

            var view = context.Actions.Where(x => x.Name == "View").ToList();
            var create = context.Actions.Where(x => x.Name == "Create").ToList();
            var update = context.Actions.Where(x => x.Name == "Update").ToList();
            var remove = context.Actions.Where(x => x.Name == "Remove").ToList();
            var all = context.Actions.ToList();

            if (!context.Modules.Any())
            {
                Module home = new Module { Name = "Inicio", Code = "1", Route = "/" };
                Module orders = new Module { Name = "Taller de reparaciones", Code = "2", Route = "/orders" };
                Module tienda = new Module { Name = "Tienda", Code = "3", Route = "" };
                
                Module admin = new Module { Name = "Administración", Code = "4", Route = "" };
                Module seguridad = new Module { Name = "Seguridad", Code = "5", Route = "" };
                Module terms = new Module { Name = "Políticas y plantillas", Code = "6", Route = "/terms" };

                Module almacenes = new Module { Name = "Inventario", Code = "7", Route = "" };
                Module finanzas = new Module { Name = "Finanzas", Code = "8", Route = "" };
                Module stats = new Module { Name = "Estadísticas", Code = "9", Route = "" };

                Module branchs = new Module { Name = "Sucursales", Code = "10", Route = "/branchs" };

                context.Modules.AddRange(new List<Module>
                {
                    home,branchs, orders, tienda, admin, finanzas, stats, almacenes, seguridad, terms
                });

                context.SaveChanges();


                // Permissions assigment
                AssignModulePermisions(context, home, view);
                AssignModulePermisions(context, orders, all);
                AssignModulePermisions(context, tienda, view);
                AssignModulePermisions(context, admin, view);
                AssignModulePermisions(context, finanzas, view);
                AssignModulePermisions(context, stats, view);
                AssignModulePermisions(context, almacenes, view);
                AssignModulePermisions(context, seguridad, all);
                AssignModulePermisions(context, terms, all);
                AssignModulePermisions(context, branchs, all);

                // ==================== MÓDULOS DE TIENDA ====================
                var dashboardVentas = new Module
                {
                    Name = "Dashboard de Ventas",
                    Code = "31",
                    Route = "/stock/stats",
                    ParentModuleId = tienda.Id
                };
                var puntoDeVenta = new Module
                {
                    Name = "Punto de Venta (POS)",
                    Code = "32",
                    Route = "/stock/sale",
                    ParentModuleId = tienda.Id
                };

                // =============== MÓDULOS DE ALMACENES ===============
                var productsCats = new Module
                {
                    Name = "Categorías",
                    Code = "75",
                    Route = "/categories",
                    ParentModuleId = almacenes.Id
                };

                var catalogoProductos = new Module
                {
                    Name = "Catálogo de Productos",
                    Code = "71",
                    Route = "/productos",
                    ParentModuleId = almacenes.Id
                };

                var warehouses = new Module
                {
                    Name = "Almacenes",
                    Code = "72",
                    Route = "/warehouses",
                    ParentModuleId = almacenes.Id
                };

                var inventories = new Module
                {
                    Name = "Gestión de inventarios",
                    Code = "73",
                    Route = "/warehouses/inventories",
                    ParentModuleId = almacenes.Id
                };

                //var movs = new Module
                //{
                //    Name = "Moviminetos",
                //    Code = "74",
                //    Route = "/warehouses/movements",
                //    ParentModuleId = almacenes.Id
                //};

                // =============== MÓDULOS DE ADMINISTRACIÓN ===============
                var gestionProveedores = new Module
                {
                    Name = "Gestión de Proveedores",
                    Code = "41",
                    Route = "/providers",
                    ParentModuleId = admin.Id
                };


                var gestionClientes = new Module
                {
                    Name = "Gestión de Clientes",
                    Code = "43",
                    Route = "/customers",
                    ParentModuleId = admin.Id
                };
                var tallerReparaciones = new Module
                {
                    Name = "Servicios de reparación",
                    Code = "44",
                    Route = "/services",
                    ParentModuleId = admin.Id
                };


                // ================ MÓDULOS DE SEGURIDAD ================
                var gestionRoles = new Module
                {
                    Name = "Gestión de Roles",
                    Code = "51",
                    Route = "/rols",
                    ParentModuleId = seguridad.Id
                };
                var usuariosYPermisos = new Module
                {
                    Name = "Usuarios y Permisos",
                    Code = "52",
                    Route = "/users",
                    ParentModuleId = seguridad.Id
                };

                // ================ MÓDULOS DE FINANZAS ================
                var divisasYTiposCambio = new Module
                {
                    Name = "Tipos de divisas",
                    Code = "81",
                    Route = "/currencies",
                    ParentModuleId = finanzas.Id
                };

                var cuentas = new Module
                {
                    Name = "Cuentas",
                    Code = "82",
                    Route = "/accounts",
                    ParentModuleId = finanzas.Id
                };

                var gastos = new Module
                {
                    Name = "Gestión de gastos",
                    Code = "83",
                    Route = "/expenses",
                    ParentModuleId = finanzas.Id
                };

                var salarios = new Module
                {
                    Name = "Pago de salarios",
                    Code = "84",
                    Route = "/salaries",
                    ParentModuleId = finanzas.Id
                };

                // ================ MÓDULOS DE ESTADISTICAS ================
                var ipvs = new Module
                {
                    Name = "IPV",
                    Code = "91",
                    Route = "/stats/ipvs",
                    ParentModuleId = stats.Id
                };

                var allstats = new Module
                {
                    Name = "Ingresos",
                    Code = "92",
                    Route = "/stats/allstats",
                    ParentModuleId = stats.Id
                };

                //var egresos = new Module
                //{
                //    Name = "Egresos",
                //    Code = "93",
                //    Route = "/stats/expenses",
                //    ParentModuleId = stats.Id
                //};

                // Agregar todos los módulos al contexto
                context.Modules.AddRange(new List<Module>
                {
                    dashboardVentas,
                    puntoDeVenta,
                    gestionProveedores,
                    productsCats,
                    catalogoProductos,
                    warehouses,
                    inventories,
                   // movs,
                    gestionClientes,
                    tallerReparaciones,
                    divisasYTiposCambio,
                    gestionRoles,
                    usuariosYPermisos,
                    cuentas,
                    ipvs,
                    allstats,
                    gastos,
                    salarios,
                    //egresos,
                });
                context.SaveChanges();

                // Permissions assigment
                AssignModulePermisions(context, dashboardVentas, view);
                AssignModulePermisions(context, dashboardVentas, create);
                AssignModulePermisions(context, puntoDeVenta, all);
                AssignModulePermisions(context, gestionProveedores, all);
                AssignModulePermisions(context, productsCats, all);
                AssignModulePermisions(context, catalogoProductos, all);
                AssignModulePermisions(context, gestionClientes, all);
                AssignModulePermisions(context, tallerReparaciones, all);
                AssignModulePermisions(context, divisasYTiposCambio, all);
                AssignModulePermisions(context, gestionRoles, all);
                AssignModulePermisions(context, usuariosYPermisos, all);
                AssignModulePermisions(context, warehouses, all);
               // AssignModulePermisions(context, movs, all);
                AssignModulePermisions(context, inventories, all);
                AssignModulePermisions(context, cuentas, all);
                AssignModulePermisions(context, ipvs, all);
                AssignModulePermisions(context, allstats, all);
                AssignModulePermisions(context, gastos, all);
                AssignModulePermisions(context, salarios, all);
                //AssignModulePermisions(context, egresos, all);
            }

            //// Resolving other modules
            //Module module = CreateModule(context, 0, "Gestión de clientes", "10", "/customers");
            //if (module != null)
            //{
            //    context.Modules.Add(module);
            //    AssignModulePermisions(context, module, all);
            //}
        }

        private static void AssignModulePermisions(ApplicationDbContext context, Module module, List<Action> actions)
        {
            int code = 1;

            foreach (var action in actions)
            {
                context.Permissions.Add(new Permission()
                {
                    Code = code.ToString(),
                    Action = action,
                    Module = module,
                });

                code++;
            }

            context.SaveChanges();
        }


        private static void CreateModulePermisions(ApplicationDbContext context)
        {
            if (!context.Permissions.Any())
            {
                var mods = context.Modules.ToList();
                var actions = context.Actions.ToList();

                foreach (var mod in mods)
                {
                    int code = 1;

                    foreach (var action in actions)
                    {
                        context.Permissions.Add(new Permission()
                        {
                            Code = code.ToString(),
                            Action = action,
                            Module = mod,
                        });

                        code++;
                    }


                }

                context.SaveChanges();
            }
        }

        private static void CreateRolsPermisions(ApplicationDbContext context)
        {
            var rols = context.Roles.ToList();
            foreach (var rol in rols)
            {
                if (rol.Name == Rols.Administrador || rol.Name == Rols.SuperAdmin) // Acceso a todos los modulos
                {
                    var adminPemrs = context.RolPermissions.Where(x => x.Role == rol);

                    if (!adminPemrs.Any())
                    {
                        var perms = context.Permissions.ToList();

                        foreach (var perm in perms)
                        {
                            context.RolPermissions.Add(new RolPermission()
                            {
                                Permission = perm,
                                Role = rol
                            });
                        }
                    }
                }

                else if (rol.Name == Rols.Tecnico)
                {
                    var perms = context.RolPermissions.Where(x => x.Role == rol);

                    if (!perms.Any())
                    {
                        var tecPerms = context.Permissions.Where(p =>
                        p.Module.Code == "1" ||
                        p.Module.Code == "2" ||
                        p.Module.Code == "3" ||
                        p.Module.Code == "4" ||
                        p.Module.Code == "43" ||
                        p.Module.Code == "9" ||
                        p.Module.Code == "91" ||
                        p.Module.Code == "92" ||
                        p.Module.Code == "93" ||
                        p.Module.Code == "31" ||
                        p.Module.Code == "32" ||
                        p.Module.Code == "8" ||
                        p.Module.Code == "83"
                        ).ToList();

                        foreach (var perm in tecPerms)
                        {
                            context.RolPermissions.Add(new RolPermission()
                            {
                                Permission = perm,
                                Role = rol
                            });
                        }
                    }
                }
                //else if (rol.Name == Rols.Secretaria)
                else 
                {
                    var secPerms = context.RolPermissions.Where(x => x.Role == rol);

                    if (!secPerms.Any())
                    {
                        var texPerms = context.Permissions.Where(p =>
                        p.Module.Code == "1" ||
                        p.Module.Code == "3" ||
                        p.Module.Code == "31" ||
                        p.Module.Code == "32"
                        ).ToList();

                        foreach (var perm in texPerms)
                        {
                            context.RolPermissions.Add(new RolPermission()
                            {
                                Permission = perm,
                                Role = rol
                            });
                        }
                    }
                }
            }

            context.SaveChanges();
        }

        private static void CreatePaymentModes(ApplicationDbContext context)
        {
            if (!context.PaymentModes.Any())
            {
                context.PaymentModes.Add(new PaymentMode()
                {
                    Type = PaymentModeType.Cash,
                    Name = "Efectivo"
                });

                context.PaymentModes.Add(new PaymentMode()
                {
                    Type = PaymentModeType.Transaction,
                    Name = "Transferencia"
                });

                context.PaymentModes.Add(new PaymentMode()
                {
                    Type = PaymentModeType.CreditCard,
                    Name = "Tarjeta de crédito"
                });


                context.SaveChanges();
            }
        }

        private static void CreateBranches(ApplicationDbContext context)
        {
            var branch = context.Branches.Where(x => x.Name.ToLower() == "PaTuCasaMarket").FirstOrDefault();
            if (branch == null)
            {
                context.Branches.Add(new Branch()
                {
                    Active = true,
                    Address = "3507 West Lawrence rd Phoenix Az 85019",
                    City = "-",
                    State = "-",
                    Country = "-",
                    ClosingTime = new TimeSpan(18,0,0),
                    Code = "001",
                    CreationDate = DateTime.Now,
                    Email = "patucasamarket@gmail.com",
                    ManagerId = 0,
                    Name = "PaTuCasaMarket",
                    OpeningTime = new TimeSpan(8, 0, 0),
                    Phone = "+1",
                    Icon = ""
                });
            }

            context.SaveChanges();
        }
    }
}
