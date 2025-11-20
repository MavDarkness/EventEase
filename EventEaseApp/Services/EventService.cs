namespace EventEaseApp
{
    public class EventService
    {
        private List<Event> _events = new List<Event>();

        public EventService()
        {
            _events = new List<Event>
            {
                new Event(1,"Corporate Training Workshop", DateTime.Now.AddDays(10), "Conference Room"),
                new Event(2,"Annual Company Gala", DateTime.Now.AddDays(30), "Hilton Hotel"),
                new Event(3,"Team Building Retreat", DateTime.Now.AddDays(60), "DitcheyGeiger")
            };
        }

        public List<Event> GetAllEvents()
        {
            return _events;
        }
        public Event? GetEventById(int id)
        {
            return _events.FirstOrDefault(e => e.Id == id);
        }
    }
}