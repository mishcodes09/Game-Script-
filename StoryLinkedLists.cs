using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameScript
{
    public class StoryLinkedList
    {
        public StoryNode Head { get; private set; }

        public void Add(int number, string text)
        {
            StoryNode newNode = new StoryNode(number, text);

            if (Head == null)
            {
                Head = newNode;
            }
            else
            {
                StoryNode current = Head;
                while (current.Next != null)
                    current = current.Next;
                current.Next = newNode;
            }
        }

        public List<StoryNode> ToList()
        {
            List<StoryNode> list = new List<StoryNode>();
            StoryNode current = Head;
            while (current != null)
            {
                list.Add(current);
                current = current.Next;
            }
            return list;
        }

        public void FromList(List<StoryNode> nodes)
        {
            Head = null;
            foreach (var node in nodes)
            {
                Add(node.StoryNumber, node.StoryText);
            }
        }
    }
}
