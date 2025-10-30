using WebApplication1.Dto;
namespace WebApplication1.Model
{
    public class LeadDto
    {

        public long leadgenId { get; set; }
        public string formId { get; set; }
        public Boolean isOrganic { get; set; }
        public string dateCreated { get; set; }



        public StudentsDto data { get; set; }
    }
}
