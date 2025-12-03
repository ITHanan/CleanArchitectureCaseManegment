namespace DomainLayer.Models
{
    public class CaseHandler
    {
        public required int Id { get; set; }    
        public required List<Case> HandledCases { get; set; }
    }
}