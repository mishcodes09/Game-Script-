namespace GameScript
{
    [Activity(Label = "@string/app_name", MainLauncher = true)]
    public class MainActivity : Activity
    {
        private StoryLinkedList storyList;
        private List<StoryNode> sortedStories;
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Set our view from the "main" layout resource
            SetContentView(Resource.Layout.activity_main);

            var manager = new StoryManager();
            storyList = manager.Populate();
            manager.Sort(storyList);

            sortedStories = storyList.ToList();

            var textView = FindViewById<TextView>(Resource.Id.fullScriptText);
            textView.Text = string.Join("\n\n", sortedStories.Select(s => s.StoryText));
        }
    }
}