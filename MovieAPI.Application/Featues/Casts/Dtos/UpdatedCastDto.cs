namespace MovieAPI.Application.Featues.Casts.Dtos
{
    public class UpdatedCastDto
    {
        public int CastId { get; set; }
        public string Title { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string ImageUrl { get; set; }
        public string? Overview { get; set; }
        public string? Biography { get; set; }
        public int PhoneNumber { get; set; }
    }
}