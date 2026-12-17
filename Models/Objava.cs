namespace DrustvenaMreza.Models
{
    public class Objava
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Content { get; set; }
        public DateTime Date { get; set; }

        public Korisnik? Korisnik { get; set; }
    }
}
