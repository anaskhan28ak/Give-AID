using Give_AID.Models;

namespace Give_AID.ViewModels
{
    public class HomeViewModel
    {
        public int NgoCount { get; set; }
        public int DonorCount { get; set; }
        public int CauseCount { get; set; }
        public decimal TotalRaised { get; set; }
        public List<Campaign> Campaigns { get; set; } = new();
    }
}