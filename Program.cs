using MotherloadeDB.Data;
using MotherloadeDB.Models;

namespace MotherloadeDB
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var context = new AppDbContext();

            var dbService = new DbService(context);


            var company = new Company
            {
                OrgNumber = "123456",
                Name = "TestAb",

            };

            await dbService.CreateCompany(company);


            var allCompanies = await dbService.GetCompanies();

            foreach(var c in allCompanies)
            {
                Console.WriteLine($"{c.Id} {c.Name} {c.OrgNumber}");
                //await dbService.DeleteCompany(c.Id);
                Console.WriteLine("Deleted the company");
            }
        }
    }
}
