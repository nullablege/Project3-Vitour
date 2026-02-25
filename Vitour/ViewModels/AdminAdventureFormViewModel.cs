using System.ComponentModel.DataAnnotations;

namespace Vitour.ViewModels
{
    public class AdminAdventureFormViewModel
    {
        public string AdventureElementId { get; set; }
        public string AdventureElementLocation { get; set; }
        public int AdventureElementTourCount { get; set; }
        public int AdventureElementPrice { get; set; }
        public string ImageUrl { get; set; }
        public string AdventureElementUrl { get; set; }
        public string AdventureElementType { get; set; }
        [Required(ErrorMessage = "Tour selection is required.")]
        public string TourId { get; set; }
        public bool AdventureElementStatus { get; set; }
        public List<AdminSelectOptionViewModel> TourOptions { get; set; }
    }
}
