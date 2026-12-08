using System.Collections.Generic;
namespace SocietyManagementSystem
{
    class Society
    {
        public string name, president;
        public int budget;
        public bool added = false;
        public List<Member> members = new List<Member>();
        public List<Event> events = new List<Event>();
    }
}
