using System.ComponentModel.DataAnnotations;

namespace Portfolio.Data.Entities
{
    public class Project
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Proje adı boş geçilemez!")]
        [MinLength(3, ErrorMessage = "Proje adı en az 3 karakter olmalıdır.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Proje açıklaması boş geçilemez!")]
        [MaxLength(100, ErrorMessage = "Proje açıklaması en fazla 100 karakter olmalıdır.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Github Url alanı boş geçilemez!")]
        public string GithubUrl { get; set; }

        [Required(ErrorMessage ="Görsel Url alanı boş geçilemez!")]
        public string ImageUrl { get; set; }

        public string LongDescription { get; set; }

        public string? LiveUrl { get; set; }

        public List<ProjectTechStack>? ProjectTechStacks { get; set; }
        public List<ProjectImage>? ProjectImages { get; set; }
    }
}
