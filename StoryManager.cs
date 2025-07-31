using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameScript
{
    public class StoryManager
    {
        public StoryLinkedList Populate()
        {
            var list = new StoryLinkedList();
            list.Add(3, "With every line of code mastered...");
            list.Add(12, "The tale of Alex...");
            list.Add(4, "The Firewall Fortress looms ahead...");
            list.Add(2, "Armed with a trusty keyboard...");
            list.Add(1, "In the virtual realm of Cybersphere...");
            list.Add(7, "Along the journey, Alex forges alliances...");
            list.Add(10, "Victory is hard-won...");
            list.Add(11, "Celebrated as a digital hero...");
            list.Add(9, "In a climactic battle...");
            list.Add(5, "Inside the fortress, a virtual reality riddle...");
            list.Add(6, "Emerging victorious, Alex discovers...");
            list.Add(8, "The guild faces its nemesis...");
            return list;
        }

        public void Sort(StoryLinkedList list)
        {
            var items = list.ToList();
            items.Sort((a, b) => a.StoryNumber.CompareTo(b.StoryNumber));
            list.FromList(items);
        }
    }
}
