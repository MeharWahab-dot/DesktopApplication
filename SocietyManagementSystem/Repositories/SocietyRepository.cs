using System;
using System.Collections.Generic;
using System.IO;
namespace SocietyManagementSystem
{
    class SocietyRepository
    {
        private string Folder { get { return AppDomain.CurrentDomain.BaseDirectory; } }
        public void LoadData(Society society)
        {
            string p = Path.Combine(Folder, "society.txt");
            if (File.Exists(p))
            {
                string[] s = File.ReadAllLines(p);
                int budget;
                if (s.Length >= 3 && int.TryParse(s[2], out budget))
                { society.name = s[0]; society.president = s[1]; society.budget = budget; society.added = true; }
            }
            p = Path.Combine(Folder, "members.txt");
            if (File.Exists(p)) foreach (string line in File.ReadAllLines(p))
            { string[] d = line.Split('|'); int id; if (d.Length == 3 && int.TryParse(d[0], out id)) society.members.Add(new Member(id, d[1], d[2])); }
            p = Path.Combine(Folder, "events.txt");
            if (File.Exists(p)) foreach (string line in File.ReadAllLines(p))
            { string[] d = line.Split('|'); int date, expense; if (d.Length == 3 && int.TryParse(d[1], out date) && int.TryParse(d[2], out expense)) society.events.Add(new Event(d[0], date, expense)); }
        }
        public void SaveSociety(Society s) { if (s.added) File.WriteAllLines(Path.Combine(Folder, "society.txt"), new string[] { s.name, s.president, s.budget.ToString() }); }
        public void SaveMembers(Society s)
        { List<string> lines = new List<string>(); foreach (Member m in s.members) lines.Add(m.id + "|" + m.name + "|" + m.roll); File.WriteAllLines(Path.Combine(Folder, "members.txt"), lines); }
        public void SaveEvents(Society s)
        { List<string> lines = new List<string>(); foreach (Event e in s.events) lines.Add(e.title + "|" + e.date + "|" + e.expense); File.WriteAllLines(Path.Combine(Folder, "events.txt"), lines); }
    }
}
