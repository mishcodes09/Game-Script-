using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameScript
{
    public class StoryNode
    {
        public int StoryNumber { get; set; }
        public string StoryText { get; set; }
        public StoryNode Next { get; set; }

        public StoryNode(int number, string text)
        {
            StoryNumber = number;
            StoryText = text;
            Next = null;
        }
    }
}