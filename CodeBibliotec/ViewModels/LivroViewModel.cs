using System.ComponentModel.DataAnnotations;

namespace CodeBibliotec.ViewModels
{
    public class LivroViewModel
    {
        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(150, ErrorMessage = "O título não pode exercer 150 caracteres")]
        public string Titulo { get; set; }


        [Required(ErrorMessage = "O autor é obrigatório")]
        [StringLength(100, ErrorMessage = "O autor não pode exercer 100 caracteres")]
        public string Autor { get; set; }


        [Required(ErrorMessage = "O ano de publicação é obrigatório")]
        [Range(0, 2026, ErrorMessage = "O ano deve ser válido")]
        public int AnoPublicacao { get; set; }


        [StringLength(20, ErrorMessage = "O status não pode exercer 20 caracteres")]
        public string Status { get; set; }
        public List<int>? CategoriaIds { get; set; } = new List<int>();
    }
}
