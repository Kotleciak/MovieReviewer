namespace MovieReviewer.DTOs
{
    public class CommentDTO
    {
        public int ID { get; set; }
        public string Text { get; set; }
        public decimal Rating { get; set; }
        public string NickName { get; set; }
        public string ProfilePicture { get; set; }
    }
}
