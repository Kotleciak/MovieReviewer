namespace MovieReviewer.Models
{
    public class User
    {
        public int ID { get; set; }
        public string NickName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public int ProfilePicture { get; set; } // Do zmiany bo będę musiał jakoś pobierać zdjęcia 
    }
}
