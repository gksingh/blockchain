using BlockchainModels.Models;
using System.Data;
using BlockchainModels.Repository;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using BlockchainModels.Common;

namespace BlockchainModels.BusinessLayer
{
    public class UnderwritingBL
    {
        Utility utility = new Utility();
        public void SaveUploadData(int userId,string FileNo,DataSet ds)
        {

            PropertyInformationRepository propertyInformationRepository = new PropertyInformationRepository();
            List<Option> lstConstructionType = propertyInformationRepository.getOption().Where(p => p.TableType == "ConstructionType").ToList();
            List<Country> lstCountry = propertyInformationRepository.getCountry().ToList();
            List<State> lstState = propertyInformationRepository.getState().ToList();
            List<City> lstCity = propertyInformationRepository.getCity().ToList();
            List<Option> lstPropertyType = propertyInformationRepository.getOption().Where(p => p.TableType == "PropertyType").ToList();
            List<Option> lstOwnershipInterest = propertyInformationRepository.getOption().Where(p => p.TableType == "OwnershipInterestType").ToList();
            List<Option> lstPurchasedDeveloped = propertyInformationRepository.getOption().Where(p => p.TableType == "PurchasedDevelopedType").ToList();
            List<Option> lstRailServed = propertyInformationRepository.getOption().Where(p => p.TableType == "IsRailServed").ToList();
            List<Option> lstTenancyType = propertyInformationRepository.getOption().Where(p => p.TableType == "TenancyType").ToList();

            List<Option> lstPurposeType = propertyInformationRepository.getOption().Where(p => p.TableType == "Purpose").ToList();
            List<Option> lstStatusType = propertyInformationRepository.getOption().Where(p => p.TableType == "StatusType").ToList();
            List<Option> lstLoanType = propertyInformationRepository.getOption().Where(p => p.TableType == "LoanType").ToList();
            List<Option> lstIndexType = propertyInformationRepository.getOption().Where(p => p.TableType == "IndexType").ToList();
            List<Option> lstPrepaymentPenaltyType = propertyInformationRepository.getOption().Where(p => p.TableType == "PrepaymentPenaltyType").ToList();
            List<Option> lstRecourseType = propertyInformationRepository.getOption().Where(p => p.TableType == "RecourseType").ToList();
            List<Option> lstDebtYieldType = propertyInformationRepository.getOption().Where(p => p.TableType == "DebtYieldType").ToList();


            foreach (DataTable tables in ds.Tables)
            {
                if (!tables.TableName.Contains("Table"))
                {
                    MappedReadExcelFile(userId, FileNo,tables, lstConstructionType,  lstCountry,  lstState,  lstCity,  lstPropertyType,  lstOwnershipInterest,  lstPurchasedDeveloped,  lstRailServed,  lstTenancyType,   lstPurposeType, lstStatusType, lstLoanType, lstIndexType, lstPrepaymentPenaltyType, lstRecourseType, lstDebtYieldType);
                }
            }
        }
        public void MappedReadExcelFile(int userId, string FileNo,DataTable tables, List<Option> lstConstructionType, List<Country> lstCountry, List<State> lstState, List<City>  lstCity, List<Option> lstPropertyType, List<Option> lstOwnershipInterest, List<Option> lstPurchasedDeveloped, List<Option> lstRailServed, List<Option> lstTenancyType, List<Option> lstPurposeType, List<Option> lstStatusType, List<Option> lstLoanType, List<Option> lstIndexType, List<Option> lstPrepaymentPenaltyType, List<Option> lstRecourseType, List<Option> lstDebtYieldType)
        {           
        
            if (tables.TableName.Contains("Deal"))
               {

                    SetPropertyInformation(userId, FileNo,tables, lstConstructionType, lstCountry, lstState, lstCity, lstPropertyType, lstOwnershipInterest, lstPurchasedDeveloped, lstRailServed, lstTenancyType);
                    SetUWDealDetail(userId, FileNo,tables, lstState, lstCity, lstPurposeType, lstStatusType, lstLoanType, lstIndexType, lstPrepaymentPenaltyType, lstRecourseType, lstDebtYieldType);


               }
            else if (tables.TableName.Contains("UW"))
            {                
                //SetUnderwriting(tables);

            }
            else if (tables.TableName.Contains("Rent Roll"))
            {
                //SetRentRollInformation(tables);

            }
            else if (tables.TableName.Contains("Exp. reimbursement"))
            {
               // SetExpenseReimbursement(tables);

            }
        }


        private void SetPropertyInformation(int? userId,string FileNo, DataTable dataTable, List<Option> lstConstructionType, List<Country> lstCountry, List<State> lstState, List<City> lstCity, List<Option> lstPropertyType, List<Option> lstOwnershipInterest, List<Option> lstPurchasedDeveloped, List<Option> lstRailServed, List<Option> lstTenancyType)
        { 
            try
            {
                

            PropertyInformation propertyInformation = new PropertyInformation();
            string[] formats = {"M/d/yyyy h:mm:ss tt", "M/d/yyyy h:mm tt",
                               "MM/dd/yyyy hh:mm:ss", "M/d/yyyy h:mm:ss",
                               "M/d/yyyy hh:mm tt", "M/d/yyyy hh tt",
                               "M/d/yyyy h:mm", "M/d/yyyy h:mm",
                               "MM/dd/yyyy hh:mm", "M/dd/yyyy hh:mm", "M/d/yyyy",
                               "MM/dd/yyyy", "M/d/yyyy",
                               "M/d/yyyy hh:mm tt",
                               "M/d/yyyy",
                               "MM/dd/yyyy", "M/dd/yyyy"};

            if (dataTable.Rows[59][2] != null)
            {
                propertyInformation.PropertyName = dataTable.Rows[59][2].ToString();
            }
            if (dataTable.Rows[60][2] != null && lstPropertyType != null)
            {
                var lstProperty = lstPropertyType.Where(c => c.OptionName == dataTable.Rows[60][2].ToString().Trim()).FirstOrDefault();
                if (lstProperty != null)
                {
                    int? id = lstProperty.Id;
                    propertyInformation.PropertyTypeId = id;
                }
            }
            if (dataTable.Rows[61][2] != null)
            {
                propertyInformation.PropertySubType = dataTable.Rows[61][2].ToString();
            }
            if (dataTable.Rows[62][2] != null)
            {
                var lstTenancy = lstTenancyType.Where(c => c.OptionName == dataTable.Rows[62][2].ToString().Trim()).FirstOrDefault();
                if (lstTenancy != null)
                {
                    int? id = lstTenancy.Id;
                    propertyInformation.TenancyType = id;
                }
            }
            if (dataTable.Rows[63][2] != null)
            {
                propertyInformation.StreetAddress = dataTable.Rows[63][2].ToString();
            }
                propertyInformation.CountryId = dataTable.Rows[65][2].ToString().Trim();
                propertyInformation.StateId = dataTable.Rows[66][2].ToString().Trim();
                propertyInformation.CityId = dataTable.Rows[64][2].ToString().Trim();
            //if (dataTable.Rows[65][2] != null)
            //{
            //    var listCountry = lstCountry.Where(c => c.Name == dataTable.Rows[65][2].ToString().Trim()).FirstOrDefault();
            //    if (listCountry != null)
            //    {
            //        int? id = listCountry.Id;
            //        propertyInformation.CountryId = id.ToString();
            //    }

                //}
                //if (dataTable.Rows[66][2] != null)
                //{
                //    var listState = lstState.Where(c => c.Name == dataTable.Rows[66][2].ToString().Trim()).FirstOrDefault();
                //    if (listState != null)
                //    {
                //        int? id = listState.Id;
                //        propertyInformation.StateId = id.ToString();
                //    }

                //}
                //if (dataTable.Rows[64][2] != null)
                //{
                //    var listCity = lstCity.Where(c => c.Name == dataTable.Rows[64][2].ToString().Trim()).FirstOrDefault();
                //    if (listCity != null)
                //    {
                //        int? id = listCity.Id;
                //        propertyInformation.CityId = id.ToString();
                //    }
                //}
                if (dataTable.Rows[67][2] != null)
            {
                propertyInformation.ZipCode = dataTable.Rows[67][2].ToString();
            }
            if (dataTable.Rows[68][2] != null && utility.IsNumeric(dataTable.Rows[68][2].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.YearBuilt = int.Parse(dataTable.Rows[68][2].ToString());
            }
            if (dataTable.Rows[69][2] != null)
            {
                propertyInformation.YearLastRenovated = dataTable.Rows[69][2].ToString();
            }
            if (dataTable.Rows[59][4] != null)
            {
                propertyInformation.NetRentableArea = dataTable.Rows[59][4].ToString();
            }
            if (dataTable.Rows[60][4] != null && utility.IsNumeric(dataTable.Rows[60][4].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.LandArea = decimal.Parse(dataTable.Rows[60][4].ToString());
            }
            if (dataTable.Rows[61][4] != null && utility.IsNumeric(dataTable.Rows[61][4].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.NumberOfBuildings = int.Parse(dataTable.Rows[61][4].ToString());
            }
            if (dataTable.Rows[62][4] != null && utility.IsNumeric(dataTable.Rows[62][4].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.NumberOfStories = int.Parse(dataTable.Rows[62][4].ToString());
            }
            if (dataTable.Rows[63][4] != null && utility.IsNumeric(dataTable.Rows[63][4].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.NumberOfElevators = int.Parse(dataTable.Rows[63][4].ToString());
            }
            if (dataTable.Rows[64][4] != null && utility.IsNumeric(dataTable.Rows[64][4].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.ActualTotalParkingSpaces = int.Parse(dataTable.Rows[64][4].ToString());
            }
            if (dataTable.Rows[65][4] != null)
            {
                propertyInformation.PropertyManagement = dataTable.Rows[65][4].ToString();
            }
            if (dataTable.Rows[66][4] != null && utility.IsNumeric(dataTable.Rows[66][4].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.CurrentCashEquity = decimal.Parse(dataTable.Rows[66][4].ToString().Replace("$", "").Replace("%", ""));
            }
            if (dataTable.Rows[67][4] != null)
            {
                var listConstructionType = lstConstructionType.Where(c => c.OptionName == dataTable.Rows[67][4].ToString().Trim()).FirstOrDefault();
                if (listConstructionType != null)
                {
                    int? id = listConstructionType.Id;
                    propertyInformation.ConstructionTypeId = id;
                }
            }
            if (dataTable.Rows[68][4] != null)
            {
                var listOwnershipInterest = lstOwnershipInterest.Where(c => c.OptionName == dataTable.Rows[68][4].ToString().Trim()).FirstOrDefault();
                if (listOwnershipInterest != null)
                {
                    int? id = listOwnershipInterest.Id;
                    propertyInformation.OwnershipInterestId = id;
                }
            }
            if (dataTable.Rows[69][4] != null)
            {
                var listPurchasedDeveloped = lstPurchasedDeveloped.Where(c => c.OptionName == dataTable.Rows[69][4].ToString().Trim()).FirstOrDefault();
                if (listPurchasedDeveloped != null)
                {
                    int? id = listPurchasedDeveloped.Id;
                    propertyInformation.PurchasedDevelopedId = id;
                }
            }
            DateTime dateValue;
                //if (dataTable.Rows[59][6] != null && (DateTime.TryParseExact(dataTable.Rows[59][6].ToString(), formats, new CultureInfo("en-US"), DateTimeStyles.None, out dateValue)))
            if (dataTable.Rows[59][6] != null && (DateTime.TryParse(dataTable.Rows[59][6].ToString(), out dateValue)))
            {
                propertyInformation.PurchaseDate = DateTime.Parse(dataTable.Rows[59][6].ToString());
            }
            if (dataTable.Rows[60][6] != null && utility.IsNumeric(dataTable.Rows[60][6].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.PurchasePrice = decimal.Parse(dataTable.Rows[60][6].ToString().Replace("$", "").Replace("%", ""));
            }
            DateTime dateValue2;
                //if (dataTable.Rows[61][6] != null && (DateTime.TryParseExact(dataTable.Rows[59][6].ToString(), formats, new CultureInfo("en-US"), DateTimeStyles.None, out dateValue2)))
                if (dataTable.Rows[61][6] != null  && (DateTime.TryParse(dataTable.Rows[61][6].ToString(), out dateValue2)))
                {
                propertyInformation.LandPurchaseDate = DateTime.Parse(dataTable.Rows[61][6].ToString());
            }
            if (dataTable.Rows[62][6] != null && utility.IsNumeric(dataTable.Rows[62][6].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.LandPurchasePrice = decimal.Parse(dataTable.Rows[62][6].ToString().Replace("$", "").Replace("%", ""));
            }
            DateTime dt;
                // if (dataTable.Rows[63][6] != null && (DateTime.TryParseExact(dataTable.Rows[59][6].ToString(), formats, new CultureInfo("en-US"), DateTimeStyles.None, out dt)))
                if (dataTable.Rows[63][6] != null && (DateTime.TryParse(dataTable.Rows[63][6].ToString(), out dt)))
                {
                propertyInformation.PropertyDevelopmentDate = DateTime.Parse(dataTable.Rows[63][6].ToString());
            }
            if (dataTable.Rows[64][6] != null && utility.IsNumeric(dataTable.Rows[64][6].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.PropertyDevelopmentCost = decimal.Parse(dataTable.Rows[64][6].ToString().Replace("$", "").Replace("%", ""));
            }
            if (dataTable.Rows[65][6] != null && utility.IsNumeric(dataTable.Rows[65][6].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.ConstructionRenovationCosts = decimal.Parse(dataTable.Rows[65][6].ToString().Replace("$", "").Replace("%", ""));
            }
            if (dataTable.Rows[66][6] != null)
            {
                var listRailServed = lstRailServed.Where(c => c.OptionName == dataTable.Rows[66][6].ToString().Trim()).FirstOrDefault();
                if (listRailServed != null)
                {
                    int? id = listRailServed.Id;
                    propertyInformation.RailServedId = id;
                }
            }
            if (dataTable.Rows[67][6] != null && utility.IsNumeric(dataTable.Rows[67][6].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.NumberOfLoadingDockHigh = int.Parse(dataTable.Rows[67][6].ToString().Replace("$", "").Replace("%", ""));
            }
            if (dataTable.Rows[68][6] != null && utility.IsNumeric(dataTable.Rows[68][6].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.NumberOfLoadingDockGradeLevel = int.Parse(dataTable.Rows[68][6].ToString().Replace("$", "").Replace("%", ""));
            }
            if (dataTable.Rows[69][6] != null)
            {
                propertyInformation.ClearHeight = dataTable.Rows[69][6].ToString();
            }
            if (dataTable.Rows[72][2] != null)
            {
                propertyInformation.MarketIdentification = dataTable.Rows[72][2].ToString();
            }
            if (dataTable.Rows[73][2] != null)
            {
                propertyInformation.SubmarketIdentification = dataTable.Rows[73][2].ToString();
            }
            if (dataTable.Rows[74][2] != null)
            {
                propertyInformation.Source = dataTable.Rows[74][2].ToString();
            }
            if (dataTable.Rows[75][2] != null)
            {
                propertyInformation.MSA = dataTable.Rows[75][2].ToString();
            }
            if (dataTable.Rows[72][4] != null && utility.IsNumeric(dataTable.Rows[72][4].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.SubMarketVacancy = decimal.Parse(dataTable.Rows[72][4].ToString().Replace("$", "").Replace("%", ""));
            }
            if (dataTable.Rows[73][4] != null && utility.IsNumeric(dataTable.Rows[73][4].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.SubjectVacancy = decimal.Parse(dataTable.Rows[73][4].ToString().Replace("$", "").Replace("%", ""));
            }
            if (dataTable.Rows[74][4] != null && utility.IsNumeric(dataTable.Rows[74][4].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.UnderwrittenVacancy = decimal.Parse(dataTable.Rows[74][4].ToString().Replace("$", "").Replace("%", ""));
            }
            if (dataTable.Rows[75][4] != null && utility.IsNumeric(dataTable.Rows[75][4].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.AppraisalVacancy = decimal.Parse(dataTable.Rows[75][4].ToString().Replace("$", "").Replace("%", ""));
            }
            if (dataTable.Rows[72][6] != null && utility.IsNumeric(dataTable.Rows[72][6].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.SubmarketRentalRate = decimal.Parse(dataTable.Rows[72][6].ToString().Replace("$", "").Replace("%", ""));
            }
            if (dataTable.Rows[73][6] != null && utility.IsNumeric(dataTable.Rows[73][6].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.SubjectRentalRate = decimal.Parse(dataTable.Rows[73][6].ToString().Replace("$", "").Replace("%", ""));
            }
            if (dataTable.Rows[74][6] != null && utility.IsNumeric(dataTable.Rows[74][6].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.UnderwrittenRentalRate = decimal.Parse(dataTable.Rows[74][6].ToString().Replace("$", "").Replace("%", ""));
            }
            if (dataTable.Rows[75][6] != null && utility.IsNumeric(dataTable.Rows[75][6].ToString().Replace("$", "").Replace("%", "")))
            {
                propertyInformation.AppraisalRentalRate = decimal.Parse(dataTable.Rows[75][6].ToString().Replace("$", "").Replace("%", ""));
            }
            if (dataTable.Rows[78][1] != null)
            {
                propertyInformation.MarketDescription = dataTable.Rows[78][1].ToString();
            }
            if (dataTable.Rows[85][1] != null)
            {
                propertyInformation.BrokerCommentary = dataTable.Rows[85][1].ToString();
            }

            propertyInformation.BlockId = null;
            propertyInformation.BlockHash = string.Empty;
            propertyInformation.TransactionHash = string.Empty;
            propertyInformation.CreatedAt = DateTime.Now;
            propertyInformation.CreatedBy = userId;
            propertyInformation.UpdatedAt = DateTime.Now;
            propertyInformation.UpdatedBy = userId;
            propertyInformation.FileNo = FileNo;
            propertyInformation.Status = "In Process";
            PropertyInformationRepository propertyInformationRep = new PropertyInformationRepository();
            propertyInformationRep.SavePropertyInformationIntoDB(propertyInformation,userId);

        }
            catch(Exception ex)
            {
                
            }
        }
        private void SetUWDealDetail(int userId,string FileNo,DataTable dataTable,List<State> lstState, List<City> lstCity, List<Option> lstPurposeType, List<Option> lstStatusType, List<Option> lstLoanType, List<Option> lstIndexType, List<Option> lstPrepaymentPenaltyType, List<Option> lstRecourseType, List<Option> lstDebtYieldType)
        {
           // var userId = (UserInformation)Session["UserInformation"];
            UWDealDetail objuwDealDetail = new UWDealDetail();
            UWInformationRepository uWInformationRepository = new UWInformationRepository();
            string[] formats = {"M/d/yyyy h:mm:ss tt", "M/d/yyyy h:mm tt",
                               "MM/dd/yyyy hh:mm:ss", "M/d/yyyy h:mm:ss",
                               "M/d/yyyy hh:mm tt", "M/d/yyyy hh tt",
                               "M/d/yyyy h:mm", "M/d/yyyy h:mm",
                               "MM/dd/yyyy hh:mm", "M/dd/yyyy hh:mm"};
            try
            {
                objuwDealDetail.BlockId = null;
                objuwDealDetail.BlockHash = string.Empty;
                objuwDealDetail.TransactionHash = string.Empty;
                objuwDealDetail.CreatedAt = DateTime.Now;
                objuwDealDetail.CreatedBy = userId;
                objuwDealDetail.UpdatedAt = DateTime.Now;
                objuwDealDetail.UpdatedBy = userId;
                objuwDealDetail.FileNo = FileNo;
                //Transaction Summary                          


                if (dataTable.Rows[5][2] != null && utility.IsNumeric(dataTable.Rows[5][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.LoanRequest = decimal.Parse(dataTable.Rows[5][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[6][2] != null && utility.IsNumeric(dataTable.Rows[6][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.LoanRequestSf = decimal.Parse(dataTable.Rows[6][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[7][2] != null && lstPurposeType!=null)
                {
                    var listPurposeType = lstPurposeType.Where(p => p.OptionName.ToLower() == dataTable.Rows[7][2].ToString().Trim().ToLower()).FirstOrDefault();
                    if(listPurposeType != null)
                    {
                        int? id = listPurposeType.Id;
                        objuwDealDetail.PurposeId =id ;
                    }
                    
                }
                if (dataTable.Rows[8][2] != null && utility.IsNumeric(dataTable.Rows[8][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.PurchasePrice = decimal.Parse(dataTable.Rows[8][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[9][2] != null && utility.IsNumeric(dataTable.Rows[9][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.ExistingDebt = decimal.Parse(dataTable.Rows[9][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[10][2] != null && utility.IsNumeric(dataTable.Rows[10][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    var listLoanType = lstLoanType.Where(l =>l.OptionName.ToLower()== dataTable.Rows[10][2].ToString().ToLower()).FirstOrDefault();
                    if (listLoanType != null)
                    {
                        int? id = listLoanType.Id;
                        objuwDealDetail.LoanTypeId =id;
                    }
                    
                }
                if (dataTable.Rows[11][2] != null)
                {
                    var listIndexType = lstIndexType.Where(x => x.OptionName.ToLower() == dataTable.Rows[11][2].ToString().ToLower()).FirstOrDefault();
                    if (listIndexType != null)
                    {
                        int? id = listIndexType.Id;
                        objuwDealDetail.IndexTypeId =id;
                    }
                    
                }
                if (dataTable.Rows[12][2] != null && utility.IsNumeric(dataTable.Rows[12][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.Term = int.Parse(dataTable.Rows[12][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[13][2] != null && utility.IsNumeric(dataTable.Rows[13][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.Amortization = int.Parse(dataTable.Rows[13][2].ToString().Replace("$", "").Replace("%", ""));
                }
                DateTime dateValue;
                if (dataTable.Rows[14][2] != null && (DateTime.TryParseExact(dataTable.Rows[14][2].ToString(), formats, new CultureInfo("en-US"), DateTimeStyles.None, out dateValue)))
                {
                    objuwDealDetail.IndexDate = DateTime.Parse(dataTable.Rows[14][2].ToString());
                }
                if (dataTable.Rows[15][2] != null)
                {
                    objuwDealDetail.BaseRate = decimal.Parse(dataTable.Rows[15][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[16][2] != null && utility.IsNumeric(dataTable.Rows[16][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.QuotedSpread = decimal.Parse(dataTable.Rows[16][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[17][2] != null && utility.IsNumeric(dataTable.Rows[17][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.TotalInterestRate = decimal.Parse(dataTable.Rows[17][2].ToString().Replace("$", "").Replace("%", ""));
                }
                //Transaction Summary
                DateTime dateFund;
                if (dataTable.Rows[5][4] != null && (DateTime.TryParseExact(dataTable.Rows[59][4].ToString(), formats, new CultureInfo("en-US"), DateTimeStyles.None, out dateFund)))
                {
                    objuwDealDetail.DateReqToFund = DateTime.Parse(dataTable.Rows[5][4].ToString());
                }
                if (dataTable.Rows[6][4] != null)
                {
                    var listPrepaymentPenaltyType = lstPrepaymentPenaltyType.Where(x => x.OptionName.ToLower() == dataTable.Rows[6][4].ToString().ToLower()).FirstOrDefault();
                    if (listPrepaymentPenaltyType != null)
                    {
                        int? id = listPrepaymentPenaltyType.Id;
                        objuwDealDetail.PrepaymentPenaltyTypeId = id;
                    }
                    
                }
                if (dataTable.Rows[7][4] != null)
                {
                    var listRecourseType = lstRecourseType.Where(x => x.OptionName.ToLower() == dataTable.Rows[7][4].ToString().ToLower()).FirstOrDefault();
                    if (listRecourseType != null)
                    {
                        int? id = listRecourseType.Id;
                        objuwDealDetail.RecourseId = id;
                    }
                    
                }
                if (dataTable.Rows[8][4] != null)
                {
                    var listStatusType = lstStatusType.Where(x => x.OptionName.ToLower() == dataTable.Rows[8][4].ToString().ToLower()).FirstOrDefault();
                    if (listStatusType != null)
                    {
                        int? id = listStatusType.Id;
                        objuwDealDetail.LockBoxRequirementId = id;
                    }
                    
                }
                if (dataTable.Rows[9][4] != null)
                {
                    var listStatusType = lstStatusType.Where(x => x.OptionName.ToLower() == dataTable.Rows[9][4].ToString().ToLower()).FirstOrDefault();
                    if (listStatusType != null)
                    {
                        int? id = listStatusType.Id;
                        objuwDealDetail.SplitLoanId = id;
                    }
                }                
                if (dataTable.Rows[10][4] != null)
                {
                    objuwDealDetail.LienPosition = dataTable.Rows[10][4].ToString();
                }
                if (dataTable.Rows[11][4] != null && utility.IsNumeric(dataTable.Rows[11][4].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.NoOfPropertiesSecuringLoan = decimal.Parse(dataTable.Rows[11][4].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[12][4] != null)
                {
                    var listDebtYieldType = lstDebtYieldType.Where(x => x.OptionName.ToLower() == dataTable.Rows[12][4].ToString().ToLower()).FirstOrDefault();
                    if (listDebtYieldType != null)
                    {
                        int? id = listDebtYieldType.Id;
                        objuwDealDetail.DebtYeildId =id ;
                    }
                    
                }
                if (dataTable.Rows[13][4] != null)
                {
                    objuwDealDetail.CrossColateralised = dataTable.Rows[13][4].ToString();
                }
                if (dataTable.Rows[14][4] != null && utility.IsNumeric(dataTable.Rows[14][4].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.MaximumLTV = decimal.Parse(dataTable.Rows[14][4].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[15][4] != null && utility.IsNumeric(dataTable.Rows[15][4].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.MinDSCRWithActualLoanConstant = decimal.Parse(dataTable.Rows[15][4].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[16][4] != null && utility.IsNumeric(dataTable.Rows[16][4].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.MinDSCRWithStressedConstant = decimal.Parse(dataTable.Rows[16][4].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[17][4] != null && utility.IsNumeric(dataTable.Rows[17][4].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.MaximumStressedLTV = decimal.Parse(dataTable.Rows[17][4].ToString().Replace("$", "").Replace("%", ""));
                }
                //Contacts 

                if (dataTable.Rows[5][6] != null)
                {
                    objuwDealDetail.Originator = dataTable.Rows[5][4].ToString();
                }
                if (dataTable.Rows[6][6] != null)
                {
                    objuwDealDetail.OriginatorOffice = dataTable.Rows[6][6].ToString();
                }
                if (dataTable.Rows[7][6] != null)
                {
                    objuwDealDetail.Broker = dataTable.Rows[7][6].ToString();
                }
                if (dataTable.Rows[8][6] != null)
                {
                    objuwDealDetail.BrokerageCompany = dataTable.Rows[8][6].ToString();
                }
                if (dataTable.Rows[9][6] != null)
                {
                    var listCity = lstCity.Where(c => c.Name.ToLower() == dataTable.Rows[9][6].ToString().ToLower()).FirstOrDefault();
                    if (listCity != null)
                    {
                        int? id = listCity.Id;
                        objuwDealDetail.CityId = id;
                    }
                    
                }
                if (dataTable.Rows[10][6] != null)
                {
                    var listState = lstState.Where(s => s.Name.ToLower() == dataTable.Rows[10][6].ToString().ToLower()).FirstOrDefault();
                    if (listState != null)
                    {
                        int? id = listState.Id;
                        objuwDealDetail.StateId =id ;
                    }
                   
                }
                if (dataTable.Rows[11][6] != null && utility.IsNumeric(dataTable.Rows[11][6].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.PhoneNumber = long.Parse(dataTable.Rows[11][6].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[12][6] != null && utility.IsNumeric(dataTable.Rows[12][6].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.FaxNumber = long.Parse(dataTable.Rows[12][6].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[14][6] != null)
                {
                    objuwDealDetail.DealName = dataTable.Rows[14][6].ToString();
                }
                if (dataTable.Rows[15][6] != null)
                {
                    objuwDealDetail.LeadUnderwriter = dataTable.Rows[15][6].ToString();
                }
                if (dataTable.Rows[16][6] != null && utility.IsNumeric(dataTable.Rows[16][6].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.TrusteeLoanNumber = int.Parse(dataTable.Rows[16][6].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[17][6] != null && utility.IsNumeric(dataTable.Rows[17][6].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.ProspectusLoanId = int.Parse(dataTable.Rows[17][6].ToString().Replace("$", "").Replace("%", ""));
                }

                // Loan Dynamics
                if (dataTable.Rows[20][2] != null && utility.IsNumeric(dataTable.Rows[20][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.LoanMinDSCR = decimal.Parse(dataTable.Rows[20][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[21][2] != null && utility.IsNumeric(dataTable.Rows[21][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.LoanStressedDSCR = decimal.Parse(dataTable.Rows[21][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[22][2] != null && utility.IsNumeric(dataTable.Rows[22][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.LoanMaxLTV = decimal.Parse(dataTable.Rows[22][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[23][2] != null && utility.IsNumeric(dataTable.Rows[23][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.LoanStressedLTV = decimal.Parse(dataTable.Rows[23][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[24][2] != null && utility.IsNumeric(dataTable.Rows[24][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.StressedConstant = decimal.Parse(dataTable.Rows[24][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[25][2] != null && utility.IsNumeric(dataTable.Rows[25][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.StressedLTV = decimal.Parse(dataTable.Rows[25][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[26][2] != null && utility.IsNumeric(dataTable.Rows[26][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.DebtServiceAtStressedConstant = decimal.Parse(dataTable.Rows[26][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[27][2] != null && utility.IsNumeric(dataTable.Rows[27][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.FinalLoanAmount = decimal.Parse(dataTable.Rows[27][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[28][2] != null && utility.IsNumeric(dataTable.Rows[28][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.ActualLoanConstant = decimal.Parse(dataTable.Rows[28][2].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[29][2] != null && utility.IsNumeric(dataTable.Rows[29][2].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.AnnualDebtService = decimal.Parse(dataTable.Rows[29][2].ToString().Replace("$", "").Replace("%", ""));
                }

                //Appraisal

                if (dataTable.Rows[21][4] != null && utility.IsNumeric(dataTable.Rows[21][4].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.NCFAppraisal = decimal.Parse(dataTable.Rows[21][4].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[22][4] != null && utility.IsNumeric(dataTable.Rows[22][4].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.NOIAppraisal = decimal.Parse(dataTable.Rows[22][4].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[23][4] != null && utility.IsNumeric(dataTable.Rows[23][4].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.CapRateAppraisal = decimal.Parse(dataTable.Rows[23][4].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[24][4] != null && utility.IsNumeric(dataTable.Rows[24][4].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.ValueAppraisal = decimal.Parse(dataTable.Rows[23][4].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[25][4] != null && utility.IsNumeric(dataTable.Rows[25][4].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.ValpsfAppraisal = decimal.Parse(dataTable.Rows[25][4].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[26][4] != null && utility.IsNumeric(dataTable.Rows[26][4].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.FinalConcludedValue = decimal.Parse(dataTable.Rows[26][4].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[27][4] != null && utility.IsNumeric(dataTable.Rows[27][4].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.LTV = decimal.Parse(dataTable.Rows[27][4].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[28][4] != null && utility.IsNumeric(dataTable.Rows[28][4].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.DSCRAtActualConstant = decimal.Parse(dataTable.Rows[28][4].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[29][4] != null && utility.IsNumeric(dataTable.Rows[29][4].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.DSCRAtStressedConstant = decimal.Parse(dataTable.Rows[29][4].ToString().Replace("$", "").Replace("%", ""));
                }

                //Underwritten
                if (dataTable.Rows[21][5] != null && utility.IsNumeric(dataTable.Rows[21][5].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.NCFUnderwritten = decimal.Parse(dataTable.Rows[21][5].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[22][5] != null && utility.IsNumeric(dataTable.Rows[22][5].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.NOIUnderwritten = decimal.Parse(dataTable.Rows[22][4].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[23][5] != null && utility.IsNumeric(dataTable.Rows[23][5].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.CapRateUnderwritten = decimal.Parse(dataTable.Rows[23][5].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[24][5] != null && utility.IsNumeric(dataTable.Rows[24][5].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.ValueUnderwritten = decimal.Parse(dataTable.Rows[23][5].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[25][5] != null && utility.IsNumeric(dataTable.Rows[25][5].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.Valpsfunderwritten = decimal.Parse(dataTable.Rows[25][5].ToString().Replace("$", "").Replace("%", ""));
                }

                //Rating Agency
                if (dataTable.Rows[21][6] != null && utility.IsNumeric(dataTable.Rows[21][6].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.NCFRatingAgency = decimal.Parse(dataTable.Rows[21][6].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[22][6] != null && utility.IsNumeric(dataTable.Rows[22][6].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.NOIratingAgency = decimal.Parse(dataTable.Rows[22][6].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[23][6] != null && utility.IsNumeric(dataTable.Rows[23][6].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.CapRateRatingAgency = decimal.Parse(dataTable.Rows[23][6].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[24][6] != null && utility.IsNumeric(dataTable.Rows[24][6].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.ValueRatingAgency = decimal.Parse(dataTable.Rows[23][6].ToString().Replace("$", "").Replace("%", ""));
                }
                if (dataTable.Rows[25][6] != null && utility.IsNumeric(dataTable.Rows[25][6].ToString().Replace("$", "").Replace("%", "")))
                {
                    objuwDealDetail.ValpsfRatingAgency = decimal.Parse(dataTable.Rows[25][6].ToString().Replace("$", "").Replace("%", ""));
                }
                //Transaction Summary
                if (dataTable.Rows[45][1] != null)
                {
                    objuwDealDetail.TransactionSummary = dataTable.Rows[45][1].ToString();
                }
                //Strengths & Weaknesses
                if (dataTable.Rows[52][1] != null)
                {
                    objuwDealDetail.StrenghtAndWeakness = dataTable.Rows[52][1].ToString();
                }


                uWInformationRepository.SaveUWDealDeatials(objuwDealDetail, userId);
            }
            catch (Exception ex)
            {
                //Need to write logs
            }

        }
        private void SetUnderwriting(DataTable dataTable)
        {
            UWUnderwriting uwUnderwriting = new UWUnderwriting();



        }
        private void SetRentRollInformation(DataTable dataTable)
        {
            RentRoll rentRoll = new RentRoll();



        }
        private void SetExpenseReimbursement(DataTable dataTable)
        {
            ExpenseReimbursementCalculation expenseReimbursementCalculation = new ExpenseReimbursementCalculation();



        }

        public List<Option> GetUnderwritingOption()
        {
            PropertyInformationRepository propertyInformationRepository = new PropertyInformationRepository();
             return propertyInformationRepository.getOption().Where(p => p.TableType == "UWDropDwon").ToList();
        }
        public List<UnderwritingIncome> GetUnderwritingIncome(string fileNo)
        {
            UWInformationRepository uwInformationRepository = new UWInformationRepository();
            return uwInformationRepository.GetUnderwritingIncome(fileNo);
        }

        public void SaveAndUpdateUnderwritingIncome(List<UnderwritingIncome> lstUnderwritingIncome)
        {
            UWInformationRepository uwInformationRepository = new UWInformationRepository();
            uwInformationRepository.SaveUnderwritingIncome(lstUnderwritingIncome);
        }
    }
}
