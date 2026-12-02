using System.Collections.Generic;

namespace SocialMedsMock.Models
{
    // --- Auth ---
    public class AuthResponse
    {
        public string AccessToken { get; set; }
        public string TokenType { get; set; }
    }

    // --- Recipient Search ---
    public class RecipientSearchResponse
    {
        public List<Application> Applications { get; set; }
        public PharmacyInfo PharmacyInfo { get; set; }
    }
    public class Application
    {
        public string ApplicationId { get; set; }
        public string Remaining { get; set; }
        public List<Recipe> Recipes { get; set; }
    }
    public class Recipe
    {
        public string RecipeId { get; set; }
        public string MedsFull { get; set; }
        public string RecDate { get; set; }
        public string RecExpperiod { get; set; }
    }
    public class PharmacyInfo
    {
        public string PharmacyId { get; set; }
        public string PharmacistId { get; set; }
        public string CashDeskId { get; set; }
    }

    // --- Holds ---
    public class HoldsResponse
    {
        public List<Hold> Holds { get; set; }
        public string RemainingLimit { get; set; }
    }
    public class Hold
    {
        public string Id { get; set; }
        public string ApplicationId { get; set; }
        public string Amount { get; set; }
        public string Status { get; set; }
        public string ExpiresAt { get; set; }
    }
    public class CreateHoldResponse
    {
        public string Id { get; set; }
        public string ApplicationId { get; set; }
        public string Amount { get; set; }
        public string Status { get; set; }
        public string ExpiresAt { get; set; }
        public string RemainingLimit { get; set; }
    }
    public class ReverseHoldResponse
    {
        public string ApplicationId { get; set; }
        public string Status { get; set; }
        public string RemainingLimit { get; set; }
    }
    public class CaptureHoldResponse
    {
        public string RecipeId { get; set; }
        public string ApplicationId { get; set; }
        public string RemainingLimit { get; set; }
        public string RecipeStatus { get; set; }
    }

    // --- Journal ---
    public class JournalResponse
    {
        public string TotalSum { get; set; }
        public int TotalCount { get; set; }
        public List<JournalItem> Items { get; set; }
    }
    public class JournalItem
    {
        public string ChequeId { get; set; }
        public string RecipeId { get; set; }
        public string Hashpan { get; set; }
        public string SoldMedsFull { get; set; }
        public string TotalAmount { get; set; }
        public string PharmacistId { get; set; }
        public string PartialSaleComment { get; set; }
        public string CreatedAt { get; set; }
    }

    // --- Errors ---
    public class ErrorResponse
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string Summary { get; set; }
    }
}
