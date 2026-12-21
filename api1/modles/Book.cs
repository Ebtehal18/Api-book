namespace api1.modles
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }=null!;
        public string Author { get; set; }= null!;
        public int YearOfPublish { get; set; }
    }
    public class CreateBookDto
    {
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public int YearOfPublish { get; set; }
    }
}
