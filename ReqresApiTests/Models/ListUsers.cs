namespace ReqresApiTests.Models
{
    public class ListUsers
    {
        public int Page { get; set; }
        public int PerPage { get; set; }
        public int Total { get; set; }
        public int TotalPages { get; set; }

        public List<User> Data { get; set; } = new List<User>();
        public Support Support { get; set; } = new Support();
    }
}