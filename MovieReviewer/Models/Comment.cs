namespace MovieReviewer.Models
{
    public class Comment
    {
        public int ID { get; set; }
        public int UserID { get; set; }
        public string Text { get; set; }
        public decimal Rating { get; set; }
        public string MovieTitle { get; set; }
    }
}
