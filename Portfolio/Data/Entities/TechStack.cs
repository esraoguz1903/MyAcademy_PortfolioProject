namespace Portfolio.Data.Entities
{
    public enum TechCategory
    {
        Frontend = 1,
        Backend = 2,
        Database = 3
    }
    public class TechStack
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public TechCategory Category { get; set; }

        public List<ProjectTechStack> ProjectTechStacks { get; set; }
    }
}
