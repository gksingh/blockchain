using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Configuration;
using SqlProviderServices = System.Data.Entity.SqlServer.SqlProviderServices;
namespace BlockchainModels.Models.DAL
{
    public class DataContext : DbContext
    {
        public DataContext() : base("name=BtmUWContext")
        {
            Configuration.LazyLoadingEnabled = false;
            this.Database.CommandTimeout = 300;
        }
        public DbSet<PropertyInformation> PropertyInformations { get; set; }
        public DbSet<Option> Options { get; set; }
        public DbSet<Country> Countrys { get; set; }
        public DbSet<State> States { get; set; }
        public DbSet<City> Citys { get; set; }
        public DbSet<UWDealDetail> UWDealDetails { get; set; }
        public DbSet<ValuationMatrix> ValuationMatrices { get; set; }
        public DbSet<UserInfo> UserInfos { get; set; }
        public DbSet<RentRoll> RentRolls { get; set; }
        public DbSet<BorrowerInfo> BorrowerInfos { get; set; }
        public DbSet<BorrowerInfoAndBrokerEmail> BorrowerInfoAndBrokerEmails { get; set; }
        
        public DbSet<ExpenseReimbursementCalculation> ExpenseReimbursementCalculations { get; set; }
        public DbSet<SupportedDocument> SupportedDocuments { get; set; }
        public DbSet<UWUnderwriting> UWUnderwritings { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<PercentageRentCalculation> PercentageRentCalculations { get; set; }
        public DbSet<UnderwritingIncome> UnderwritingIncomes { get; set; }

        public DbSet<BorrowerStatus> BorrowerStatus { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }
    }
}
