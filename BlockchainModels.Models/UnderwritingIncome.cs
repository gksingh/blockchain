namespace BlockchainModels.Models
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("UnderwritingIncome")]
    public partial class UnderwritingIncome
    {
        public int Id { get; set; }

        public string FileNo { get; set; }

        public bool IsBlockchainSaved { get; set; }

        public int? BlockId { get; set; }

        public string BlockHash { get; set; }

        [StringLength(500)]
        public string YearName { get; set; }        
       

        public int? IsSquareFt { get; set; }

        public string TransactionHash { get; set; }

        [StringLength(500)]
        public string GrossPotentialRent { get; set; }

        [StringLength(500)]
        public string PercentageRent { get; set; }

        [StringLength(500)]
        public string CamRecoveries { get; set; }

        [StringLength(500)]
        public string RealStateTaxes { get; set; }

        [StringLength(50)]
        public string Insurance { get; set; }

        [StringLength(500)]
        public string LumpSumRecoveries { get; set; }

        [StringLength(500)]
        public string UtilityIncome { get; set; }

        [StringLength(500)]
        public string Other { get; set; }

        [StringLength(500)]
        public string TotalRecoveries { get; set; }

        [StringLength(500)]
        public string TotalGrossPotentialIncome { get; set; }

        [StringLength(500)]
        public string LessEconomicVacancy { get; set; }

        [StringLength(500)]
        public string LessOther { get; set; }
        [StringLength(500)]
        public string TotalEconomicVacancy { get; set; }

        [StringLength(500)]
        public string EffectiveGrossIncome { get; set; }

        [StringLength(500)]
        public string ManagementFess { get; set; }

        [StringLength(500)]
        public string ExpRealStateTaxes { get; set; }

        [StringLength(500)]
        public string ExpInsurance { get; set; }

        [StringLength(500)]
        public string ExpUtilities { get; set; }

        [StringLength(500)]
        public string ExpPayroll { get; set; }

        [StringLength(500)]
        public string RepairAndMaintenance { get; set; }

        [StringLength(500)]
        public string ContractServices { get; set; }

        [StringLength(500)]
        public string GeneralAndAdministrative { get; set; }

        [StringLength(500)]
        public string ProfessionalFees { get; set; }

        [StringLength(500)]
        public string Advertising { get; set; }

        [StringLength(500)]
        public string GroundRent { get; set; }

        [StringLength(500)]
        public string ExpOther { get; set; }

        [StringLength(500)]
        public string TotalOperatingExpenses { get; set; }

        [StringLength(500)]
        public string NoiBeforeRepReserves { get; set; }

        [StringLength(500)]
        public string ReplacementReserve { get; set; }

        [StringLength(500)]
        public string NoiAfterRepReserves { get; set; }

        [StringLength(500)]
        public string TenantImprovements { get; set; }

        [StringLength(500)]
        public string LeasingCommisions { get; set; }

        [StringLength(500)]
        public string TotalLeasingCosts { get; set; }

        [StringLength(500)]
        public string CashflowBeforeDebtServices { get; set; }

        [StringLength(500)]
        public string DebtService { get; set; }

        [StringLength(500)]
        public string NetCashflow { get; set; }

        [StringLength(500)]
        public string DSCRatioNOI { get; set; }

        [StringLength(500)]
        public string DSCRationNetCashflow { get; set; }

        [StringLength(500)]
        public string Comments { get; set; }

        public DateTime? CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? Updatedby { get; set; }
     

    }
}
