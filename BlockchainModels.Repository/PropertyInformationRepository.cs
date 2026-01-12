using BlockchainModels.Models;
using BlockchainModels.Models.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using BlockchainModels.Interface;

namespace BlockchainModels.Repository
{
    public class PropertyInformationRepository : IPropertyInformationRepository
    {


        public PropertyInformation GetPropertyInformationById(int id)
        {
            using (var dbContext = new DataContext())
            {
                return dbContext.PropertyInformations.Where(x => x.Id == id).FirstOrDefault();
            }
        }

        public List<PropertyInformation> GetPropertyInformationByFileNo(string fileNo)
        {
            using (var dbContext = new DataContext())
            {
                return dbContext.PropertyInformations.Where(x => x.FileNo == fileNo).ToList();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<PropertyInformation> getPropertyInformation()
        {
            var lstPropertyInformation = new List<PropertyInformation>();
            using (var dbContext = new DataContext())
            {
                lstPropertyInformation = dbContext.PropertyInformations.ToList();
            }
            return lstPropertyInformation;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<Option> getOption()
        {
            var lstOption = new List<Option>();
            using (var dbContext = new DataContext())
            {
                lstOption = dbContext.Options.ToList();
            }
            return lstOption;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<Country> getCountry()
        {
            var lstCountry = new List<Country>();
            try
            {
                using (var dbContext = new DataContext())
                {
                    lstCountry = dbContext.Countrys.ToList();
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
            return lstCountry;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<State> getState()
        {
            var lstState = new List<State>();
            using (var dbContext = new DataContext())
            {
                lstState = dbContext.States.ToList();
            }
            return lstState;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<City> getCity()
        {
            var lstCity = new List<City>();
            using (var dbContext = new DataContext())
            {
                lstCity = dbContext.Citys.ToList();
            }
            return lstCity;
        }
        //Navin code

        //    public PropertyInformation SavePropertyInformation(string propertyname, int propertyType, string propertySubType, int tenancyType, string streetAddress, int country, int state,
        //                     int city, string zipCode, string yearBuilt, string lastYearRenovated, string netRentableArea, string landArea, int numberofbuildings, int numberofStories,
        //                     int numberofElevators, int actualTotalParkingSpaces, string propertyManagement, decimal? currentCashEquity, int constructionType, int ownershipInterest,
        //                     int purchasedDeveloped, DateTime? purchaseDate, decimal? purchasePrice, DateTime? landPurchaseDate, decimal? landPurchasePrice, DateTime? propertyDevelopmentDate,
        //                     decimal? propertyDevelopmentCost, decimal? constructionRenovationCosts, int railServed, int noofloadingdockhigh, int noofloadingdockgreadlevel, string clearHeight,
        //                     string marketIdentification, string subMarketIdentification, string source, string mSA, decimal? subMarketVacancy, decimal? subjetVacancy, decimal? underwrittenVacancy,
        //                     decimal? appraisalVacancy, decimal? subMarketRentalRate, decimal? subjectRentalRate, decimal? underwrittenRentalRate, decimal? appraisalRentalRate, string marketDescription,
        //                     string brokerCommentary)
        //    {
        //        var dbContext = new DataContext();
        //        PropertyInformation propertyInformation = new PropertyInformation();
        //        PropertyInformation objPropertyInformation = dbContext.PropertyInformations.Where(a => a.PropertyName.ToLower().Trim() == propertyname.ToLower().Trim() && a.StreetAddress.ToLower().Trim() == streetAddress.ToLower().Trim()
        //       && a.CountryId == country && a.StateId == state && a.CityId == city && a.ZipCode == zipCode).FirstOrDefault();
        //        try
        //        {
        //            if (objPropertyInformation != null)
        //            {
        //                objPropertyInformation.Id = objPropertyInformation.Id;
        //                objPropertyInformation.PropertyName = propertyname;
        //                objPropertyInformation.PropertyTypeId = propertyType;
        //                objPropertyInformation.PropertySubType = propertySubType;
        //                objPropertyInformation.TenancyType = tenancyType;
        //                objPropertyInformation.StreetAddress = streetAddress;
        //                objPropertyInformation.CountryId = country;
        //                objPropertyInformation.StateId = state;
        //                objPropertyInformation.CityId = city;
        //                objPropertyInformation.ZipCode = zipCode;
        //                objPropertyInformation.YearBuilt = yearBuilt;
        //                objPropertyInformation.YearLastRenovated = lastYearRenovated;
        //                objPropertyInformation.NetRentableArea = netRentableArea;
        //                objPropertyInformation.LandArea = landArea;
        //                objPropertyInformation.NumberOfBuildings = numberofbuildings;
        //                objPropertyInformation.NumberOfStories = numberofStories;
        //                objPropertyInformation.NumberOfElevators = numberofElevators;
        //                objPropertyInformation.ActualTotalParkingSpaces = actualTotalParkingSpaces;
        //                objPropertyInformation.PropertyManagement = propertyManagement;
        //                objPropertyInformation.CurrentCashEquity = currentCashEquity;
        //                objPropertyInformation.ConstructionTypeId = constructionType;
        //                objPropertyInformation.OwnershipInterestId = ownershipInterest;
        //                objPropertyInformation.PurchasedDevelopedId = purchasedDeveloped;
        //                objPropertyInformation.PurchaseDate = purchaseDate;
        //                objPropertyInformation.PurchasePrice = purchasePrice;
        //                objPropertyInformation.LandPurchaseDate = landPurchaseDate;
        //                objPropertyInformation.LandPurchasePrice = landPurchasePrice;
        //                objPropertyInformation.PropertyDevelopmentDate = propertyDevelopmentDate;
        //                objPropertyInformation.PropertyDevelopmentCost = propertyDevelopmentCost;
        //                objPropertyInformation.ConstructionRenovationCosts = constructionRenovationCosts;
        //                objPropertyInformation.RailServedId = railServed;
        //                objPropertyInformation.NumberOfLoadingDockHigh = noofloadingdockhigh;
        //                objPropertyInformation.NumberOfLoadingDockGradeLevel = noofloadingdockgreadlevel;
        //                objPropertyInformation.ClearHeight = clearHeight;
        //                objPropertyInformation.MarketIdentification = marketIdentification;
        //                objPropertyInformation.SubmarketIdentification = subMarketIdentification;
        //                objPropertyInformation.Source = source;
        //                objPropertyInformation.MSA = mSA;
        //                objPropertyInformation.SubMarketVacancy = subMarketVacancy;
        //                objPropertyInformation.SubjectVacancy = subjetVacancy;
        //                objPropertyInformation.UnderwrittenVacancy = underwrittenVacancy;
        //                objPropertyInformation.AppraisalVacancy = appraisalVacancy;
        //                objPropertyInformation.SubmarketRentalRate = subMarketRentalRate;
        //                objPropertyInformation.SubjectRentalRate = subjectRentalRate;
        //                objPropertyInformation.UnderwrittenRentalRate = underwrittenRentalRate;
        //                objPropertyInformation.AppraisalRentalRate = appraisalRentalRate;
        //                objPropertyInformation.MarketDescription = marketDescription;
        //                objPropertyInformation.BrokerCommentary = brokerCommentary;
        //                objPropertyInformation.CreatedAt = DateTime.Now;
        //                objPropertyInformation.CreatedBy = 1;
        //                objPropertyInformation.UpdatedAt = DateTime.Now;
        //                objPropertyInformation.UpdatedBy = 1;
        //                dbContext.Entry(objPropertyInformation).State = System.Data.Entity.EntityState.Modified;
        //                dbContext.SaveChanges();
        //                return objPropertyInformation;
        //            }
        //            else
        //            {
        //                propertyInformation.PropertyName = propertyname;
        //                propertyInformation.PropertyTypeId = propertyType;
        //                propertyInformation.PropertySubType = propertySubType;
        //                propertyInformation.TenancyType = tenancyType;
        //                propertyInformation.StreetAddress = streetAddress;
        //                propertyInformation.CountryId = country;
        //                propertyInformation.StateId = state;
        //                propertyInformation.CityId = city;
        //                propertyInformation.ZipCode = zipCode;
        //                propertyInformation.YearBuilt = yearBuilt;
        //                propertyInformation.YearLastRenovated = lastYearRenovated;
        //                propertyInformation.NetRentableArea = netRentableArea;
        //                propertyInformation.LandArea = landArea;
        //                propertyInformation.NumberOfBuildings = numberofbuildings;
        //                propertyInformation.NumberOfStories = numberofStories;
        //                propertyInformation.NumberOfElevators = numberofElevators;
        //                propertyInformation.ActualTotalParkingSpaces = actualTotalParkingSpaces;
        //                propertyInformation.PropertyManagement = propertyManagement;
        //                propertyInformation.CurrentCashEquity = currentCashEquity;
        //                propertyInformation.ConstructionTypeId = constructionType;
        //                propertyInformation.OwnershipInterestId = ownershipInterest;
        //                propertyInformation.PurchasedDevelopedId = purchasedDeveloped;
        //                propertyInformation.PurchaseDate = purchaseDate;
        //                propertyInformation.PurchasePrice = purchasePrice;
        //                propertyInformation.LandPurchaseDate = landPurchaseDate;
        //                propertyInformation.LandPurchasePrice = landPurchasePrice;
        //                propertyInformation.PropertyDevelopmentDate = propertyDevelopmentDate;
        //                propertyInformation.PropertyDevelopmentCost = propertyDevelopmentCost;
        //                propertyInformation.ConstructionRenovationCosts = constructionRenovationCosts;
        //                propertyInformation.RailServedId = railServed;
        //                propertyInformation.NumberOfLoadingDockHigh = noofloadingdockhigh;
        //                propertyInformation.NumberOfLoadingDockGradeLevel = noofloadingdockgreadlevel;
        //                propertyInformation.ClearHeight = clearHeight;
        //                propertyInformation.MarketIdentification = marketIdentification;
        //                propertyInformation.SubmarketIdentification = subMarketIdentification;
        //                propertyInformation.Source = source;
        //                propertyInformation.MSA = mSA;
        //                propertyInformation.SubMarketVacancy = subMarketVacancy;
        //                propertyInformation.SubjectVacancy = subjetVacancy;
        //                propertyInformation.UnderwrittenVacancy = underwrittenVacancy;
        //                propertyInformation.AppraisalVacancy = appraisalVacancy;
        //                propertyInformation.SubmarketRentalRate = subMarketRentalRate;
        //                propertyInformation.SubjectRentalRate = subjectRentalRate;
        //                propertyInformation.UnderwrittenRentalRate = underwrittenRentalRate;
        //                propertyInformation.AppraisalRentalRate = appraisalRentalRate;
        //                propertyInformation.MarketDescription = marketDescription;
        //                propertyInformation.BrokerCommentary = brokerCommentary;
        //                propertyInformation.CreatedAt = DateTime.Now;
        //                propertyInformation.CreatedBy = 1;
        //                propertyInformation.UpdatedAt = DateTime.Now;
        //                propertyInformation.UpdatedBy = 1;
        //                dbContext.PropertyInformations.Add(propertyInformation);
        //                dbContext.SaveChanges();
        //                return propertyInformation;
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }
        //    }
        //}

            //DKS
        public PropertyInformation SavePropertyInformation(string propertyname, int propertyType, string propertySubType, int tenancyType, string streetAddress, string country, string state,

                              string city, string zipCode, int yearBuilt, string lastYearRenovated, string netRentableArea, decimal landArea, int numberofbuildings, int numberofStories,
                              int numberofElevators, int actualTotalParkingSpaces, string propertyManagement, decimal? currentCashEquity, int constructionType, int ownershipInterest,
                              int purchasedDeveloped, DateTime? purchaseDate, decimal? purchasePrice, DateTime? landPurchaseDate, decimal? landPurchasePrice, DateTime? propertyDevelopmentDate,
                              decimal? propertyDevelopmentCost, decimal? constructionRenovationCosts, int railServed, int noofloadingdockhigh, int noofloadingdockgreadlevel, string clearHeight,
                              string marketIdentification, string subMarketIdentification, string source, string mSA, decimal? subMarketVacancy, decimal? subjetVacancy, decimal? underwrittenVacancy,
                              decimal? appraisalVacancy, decimal? subMarketRentalRate, decimal? subjectRentalRate, decimal? underwrittenRentalRate, decimal? appraisalRentalRate, string marketDescription,
                              string brokerCommentary, string FileNo,bool isInBlockChain, int userId)
        {        
        PropertyInformation propertyInformation = new PropertyInformation();
         try
        {           
                propertyInformation.PropertyName = propertyname;
                propertyInformation.PropertyTypeId = propertyType;
                propertyInformation.PropertySubType = propertySubType;
                propertyInformation.TenancyType = tenancyType;
                propertyInformation.StreetAddress = streetAddress;
                propertyInformation.CountryId = country.ToString();
                propertyInformation.StateId = state.ToString();
                propertyInformation.CityId = city.ToString();
                propertyInformation.ZipCode = zipCode;
                propertyInformation.YearBuilt = yearBuilt;
                propertyInformation.YearLastRenovated = lastYearRenovated;
                propertyInformation.NetRentableArea = netRentableArea;
                propertyInformation.LandArea = landArea;
                propertyInformation.NumberOfBuildings = numberofbuildings;
                propertyInformation.NumberOfStories = numberofStories;
                propertyInformation.NumberOfElevators = numberofElevators;
                propertyInformation.ActualTotalParkingSpaces = actualTotalParkingSpaces;
                propertyInformation.PropertyManagement = propertyManagement;
                propertyInformation.CurrentCashEquity = currentCashEquity;
                propertyInformation.ConstructionTypeId = constructionType;
                propertyInformation.OwnershipInterestId = ownershipInterest;
                propertyInformation.PurchasedDevelopedId = purchasedDeveloped;
                propertyInformation.PurchaseDate = purchaseDate;
                propertyInformation.PurchasePrice = purchasePrice;
                propertyInformation.LandPurchaseDate = landPurchaseDate;
                propertyInformation.LandPurchasePrice = landPurchasePrice;
                propertyInformation.PropertyDevelopmentDate = propertyDevelopmentDate;
                propertyInformation.PropertyDevelopmentCost = propertyDevelopmentCost;
                propertyInformation.ConstructionRenovationCosts = constructionRenovationCosts;
                propertyInformation.RailServedId = railServed;
                propertyInformation.NumberOfLoadingDockHigh = noofloadingdockhigh;
                propertyInformation.NumberOfLoadingDockGradeLevel = noofloadingdockgreadlevel;
                propertyInformation.ClearHeight = clearHeight;
                propertyInformation.MarketIdentification = marketIdentification;
                propertyInformation.SubmarketIdentification = subMarketIdentification;
                propertyInformation.Source = source;
                propertyInformation.MSA = mSA;
                propertyInformation.SubMarketVacancy = subMarketVacancy;
                propertyInformation.SubjectVacancy = subjetVacancy;
                propertyInformation.UnderwrittenVacancy = underwrittenVacancy;
                propertyInformation.AppraisalVacancy = appraisalVacancy;
                propertyInformation.SubmarketRentalRate = subMarketRentalRate;
                propertyInformation.SubjectRentalRate = subjectRentalRate;
                propertyInformation.UnderwrittenRentalRate = underwrittenRentalRate;
                propertyInformation.AppraisalRentalRate = appraisalRentalRate;
                propertyInformation.MarketDescription = marketDescription;
                propertyInformation.BrokerCommentary = brokerCommentary;
                propertyInformation.FileNo = FileNo;
                propertyInformation.CreatedAt = DateTime.Now;
                propertyInformation.CreatedBy = userId;
                propertyInformation.UpdatedAt = DateTime.Now;
                propertyInformation.UpdatedBy = userId;
                propertyInformation.IsBlockChainSaved = isInBlockChain;
                propertyInformation.Status = "In Process";
                return SavePropertyInformationIntoDB(propertyInformation, userId);
            
        }
        catch (Exception ex)
        {
            throw ex;
        }
    
}

        public PropertyInformation SavePropertyInformationIntoDB(PropertyInformation propertyInfo,int? userId)
        {
        var dbContext = new DataContext();
            //PropertyInformation objPropertyInformation = dbContext.PropertyInformations.Where(a => a.PropertyName.ToLower().Trim() == propertyInfo.PropertyName.ToLower().Trim() && a.StreetAddress.ToLower().Trim() == propertyInfo.StreetAddress.ToLower().Trim()
            //&& a.CountryId == propertyInfo.CountryId && a.StateId == propertyInfo.StateId && a.CityId == propertyInfo.CityId && a.ZipCode == propertyInfo.ZipCode).FirstOrDefault();
            var objPropertyInformation = getPropertyInformation().Where(a => a.FileNo == propertyInfo.FileNo && a.CreatedBy == userId).FirstOrDefault();
            //var objPropertyInformation = dbContext.PropertyInformations.Where(a => a.FileNo == propertyInfo.FileNo).FirstOrDefault();
            try
        {
            if (objPropertyInformation != null)
            {

                propertyInfo.Id = objPropertyInformation.Id;
                dbContext.Entry(propertyInfo).State = System.Data.Entity.EntityState.Modified;
                dbContext.SaveChanges();
                return propertyInfo;


            }
            else
            {
                
                dbContext.PropertyInformations.Add(propertyInfo);
                dbContext.SaveChanges();
                return propertyInfo;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}
}
