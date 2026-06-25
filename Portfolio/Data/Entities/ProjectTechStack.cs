namespace Portfolio.Data.Entities
{
    public class ProjectTechStack
    {
        //Çoka çok ilişki kurduğumuz için ayrı bir entitiy oluşturduk. 
        public int Id { get; set; }
        public int ProjectId { get; set; }
        //Navigation Property
        public Project Project { get; set; }
        public int TechStackId { get; set; }
        public TechStack TechStack { get; set; }
    }
}
