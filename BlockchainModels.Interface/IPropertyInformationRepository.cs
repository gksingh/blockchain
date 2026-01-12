using System;
using System.Collections.Generic;
using BlockchainModels.Models;

namespace BlockchainModels.Interface
{
    public interface IPropertyInformationRepository
    {
        List<PropertyInformation> getPropertyInformation();
        List<Option> getOption();
        List<Country> getCountry();
        List<State> getState();
        List<City> getCity();

        PropertyInformation SavePropertyInformation(string propertyname, int propertyType, string propertySubType, int tenancyType, string streetAddress, string country, string state,
                         string city, string zipCode, int yearBuilt, string lastYearRenovated, string netRentableArea, decimal landArea, int numberofbuildings, int numberofStories,
                         int numberofElevators, int actualTotalParkingSpaces, string propertyManagement, decimal? currentCashEquity, int constructionType, int ownershipInterest,
                         int purchasedDeveloped, DateTime? purchaseDate, decimal? purchasePrice, DateTime? landPurchaseDate, decimal? landPurchasePrice, DateTime? propertyDevelopmentDate,
                         decimal? propertyDevelopmentCost, decimal? constructionRenovationCosts, int railServed, int noofloadingdockhigh, int noofloadingdockgreadlevel, string clearHeight,
                         string marketIdentification, string subMarketIdentification, string source, string mSA, decimal? subMarketVacancy, decimal? subjetVacancy, decimal? underwrittenVacancy,
                         decimal? appraisalVacancy, decimal? subMarketRentalRate, decimal? subjectRentalRate, decimal? underwrittenRentalRate, decimal? appraisalRentalRate, string marketDescription,
                         string brokerCommentary, string FileNo,bool isInBlockChain,int userId);
    }
}
