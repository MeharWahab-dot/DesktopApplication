using System.Collections.Generic;
namespace SocietyManagementSystem
{
    class SocietyService
    {
        private Society society;
        private SocietyRepository repository;
        public SocietyService() { society = new Society(); repository = new SocietyRepository(); repository.LoadData(society); }
        public void AddSociety(string name, string president, int budget)
        { society.name = name; society.president = president; society.budget = budget; society.added = true; repository.SaveSociety(society); }
        public Society ViewSociety() { return society; }
        public bool UpdateSociety(string name, string president, int budget)
        { if (!society.added) return false; AddSociety(name, president, budget); return true; }
        public bool AddMember(int id, string name, string roll)
        { foreach (Member m in society.members) if (m.id == id) return false; society.members.Add(new Member(id, name, roll)); repository.SaveMembers(society); return true; }
        public List<Member> ViewMembers() { return society.members; }
        public bool UpdateMember(int id, string name, string roll)
        { foreach (Member m in society.members) if (m.id == id) { m.name = name; m.roll = roll; repository.SaveMembers(society); return true; } return false; }
        public bool DeleteMember(int id)
        { Member found = society.members.Find(m => m.id == id); if (found == null) return false; society.members.Remove(found); repository.SaveMembers(society); return true; }
        public bool AddEvent(string title, int date, int expense)
        { foreach (Event e in society.events) if (e.title.Equals(title, System.StringComparison.OrdinalIgnoreCase)) return false; society.events.Add(new Event(title, date, expense)); repository.SaveEvents(society); return true; }
        public List<Event> ViewEvents() { return society.events; }
        public bool UpdateEvent(string oldTitle, string title, int date, int expense)
        { foreach (Event e in society.events) if (e.title == oldTitle) { e.title = title; e.date = date; e.expense = expense; repository.SaveEvents(society); return true; } return false; }
        public bool DeleteEvent(string title)
        { Event found = society.events.Find(e => e.title == title); if (found == null) return false; society.events.Remove(found); repository.SaveEvents(society); return true; }
    }
}
