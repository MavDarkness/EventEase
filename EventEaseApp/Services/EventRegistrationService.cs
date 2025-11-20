namespace EventEaseApp
{
    public class EventRegistrationService
    {
        private List<Registration> _attendees = new();

        public event Action? OnAttendeesChanged;

        public List<Registration> GetAttendees()
        {
            return _attendees;
        }

        public void AddAttendee(Registration attendee)
        {
            _attendees.Add(attendee);
        }
    }
}