using Delab.AccesData.Data;
using Delab.Shared.Entities;

namespace Delab.Backend.Data;

public class SeedDb
{
    private readonly DataContext _context;  
    public SeedDb(DataContext context)
    {
        _context = context;
    }

    public async Task SeedAsync()
    {
      await _context.Database.EnsureCreatedAsync();
      await CheckCountries();
    }

    private async Task CheckCountries()
    {
        if(!_context.Countries.Any())
        {
            _context.Countries.Add( new Country
            {
                Name = "Costa Rica",
                CodPhone = "+506",
                States = new List<State>
                {
                    new State
                    {
                        Name = "San José",
                        Cities = new List<City>
                        {
                            new City { Name = "San José" },
                            new City { Name = "Escazú" },
                            new City { Name = "Puriscal" },
                            new City { Name = "Tarrazú" },
                            new City { Name = "Aserrí" }

                        }
                    },
                    new State
                    {
                        Name = "Alajuela",
                        Cities = new List<City>
                        {
                            new City { Name = "Alajuela" },
                            new City { Name = "San Ramón" },
                            new City { Name = "Grecia" },
                            new City { Name = "San Mateo" },
                            new City { Name = "Atenas" }
 
                        }
                    }
                 }
             });

            _context.Countries.Add( new Country
            {
                Name = "Estados Unidos",
                CodPhone = "+1",
                States = new List<State>
                {
                    new State
                    {
                        Name = "Florida",
                        Cities = new List<City>
                        {
                            new City { Name = "Miami" },
                            new City { Name = "Orlando" },
                            new City { Name = "Tampa" },
                            new City { Name = "Jacksonville" },
                            new City { Name = "Hialeah" }
                        }
                    },
                    new State
                    {
                        Name = "Texas",
                        Cities = new List<City>
                        {
                            new City { Name = "Houston" },
                            new City { Name = "San Antonio" },
                            new City { Name = "Dallas" },
                            new City { Name = "Austin" },
                            new City { Name = "Fort Worth" }
                        }
                    }
                 }
             });

            _context.Countries.Add( new Country
            { 
            
                Name = "Nicaragua",
                CodPhone = "+505",
                States = new List<State>
                {
                    new State
                    {
                        Name = "Managua",
                        Cities = new List<City>
                        {
                            new City { Name = "Managua" },
                            new City { Name = "Ciudad Sandino" },
                            new City { Name = "Tipitapa" },
                            new City { Name = "Mateare" },
                            new City { Name = "Ticuantepe" }
                        }
                    },
                    new State
                    {
                        Name = "León",
                        Cities = new List<City>
                        {
                            new City { Name = "León" },
                            new City { Name = "El Sauce" },
                            new City { Name = "La Paz Centro" },
                            new City { Name = "Nagarote" },
                            new City { Name = "Santa Rosa del Peñón" }
                        }
                    }
                 }

            });

            await _context.SaveChangesAsync();
        }
    }
}

