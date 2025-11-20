namespace EventEaseApp
{
    public class Event(int id, string name, DateTime date, string location)
    {
        public int Id { get; set; } = id;
        public string Name { get; set; } = name;
        public DateTime Date { get; set; } = date;
        public string Location { get; set; } = location;
    }
}