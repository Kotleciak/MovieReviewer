namespace MovieReviewer.Models
{
    public class User
    {
        public int ID { get; set; }
        public string NickName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ProfilePicture { get; set; } // Teraz w sql będę trzymał tylko nazwę pliku ze zdjęciem profilowym 
    }
}
