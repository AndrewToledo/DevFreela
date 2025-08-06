namespace DevFreela.API.Models
{
    public class CreateProjectInputModel
    { 
        public int Title { get; set; }

        public string Description { get; set; }

        public int IdClient { get; set; }

        public int IdFreelancer { get; set; }

        public decimal TotalCost { get; set; }

    }
}