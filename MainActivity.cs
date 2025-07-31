using Android.App;
using Android.OS;
using Android.Widget;
using Android.Views;
using Android.Views.Animations;
using Android.Runtime;
using System.Collections.Generic;

namespace GameScript
{
    [Activity(Label = "@string/app_name", MainLauncher = true)]
    public class MainActivity : Activity
    {
        TextView fullScriptText, lineByLineText;
        Button btnPrevious, btnNext, btnSwitchView;

        List<string> scriptLines = new List<string> {
            "3. With every line of code mastered, Alex gains experience points, levelling up and unlocking new abilities like Debugging Dash and Algorithmic Aura.",
            "12. The tale of Alex, the IT student-turned-digital-legend, is forever etched in the annals of Cybersphere, inspiring aspiring programmers to pursue their dreams.",
            "4. The Firewall Fortress looms ahead, its defences formidable, but Alex's mastery of cybersecurity allows them to breach the walls with a series of perfectly timed hacks.",
            "2. Armed with a trusty keyboard and a digital sword, Alex enters the Coding Caverns, where bugs and glitches guard the treasures of programming wisdom.",
            "1. In the virtual realm of Cybersphere, our hero, Alex, a determined IT student, embarks on an epic quest for knowledge.",
            "7. Along the journey, Alex forges alliances with NPC coders, forming a guild known as \"Syntax Sentinels,\" united by their dedication to digital mastery.",
            "10. Victory is hard-won, but Alex's leadership and IT prowess lead to the defeat of the Malware Marauders, restoring peace to Cybersphere.",
            "11. Celebrated as a digital hero, Alex stands at the forefront of innovation, using the knowledge gained to create groundbreaking applications that shape the future of technology.",
            "9. In a climactic battle, Alex and the Syntax Sentinels engage in a virtual war, using complex algorithms and strategic thinking to outwit the Malware Marauders' schemes.",
            "5. Inside the fortress, a virtual reality riddle awaits – a puzzle that can only be solved by applying principles of encryption and decryption learned during countless late-night study sessions.",
            "6. Emerging victorious, Alex discovers the hidden Repository of the Ancients, a collection of long-lost IT texts rumoured to contain the ultimate programming language.",
            "8. The guild faces its nemesis in the form of the Malware Marauders, a rival group aiming to spread chaos and disrupt the digital realm."
        };

        int currentIndex = 0;
        bool isFullView = true;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_main);

            // Toast to confirm activity loaded
            Toast.MakeText(this, "App loaded", ToastLength.Short).Show();

            // Hook views
            fullScriptText = FindViewById<TextView>(Resource.Id.fullScriptText);
            lineByLineText = FindViewById<TextView>(Resource.Id.lineByLineText);
            btnPrevious = FindViewById<Button>(Resource.Id.btnPrevious);
            btnNext = FindViewById<Button>(Resource.Id.btnNext);
            btnSwitchView = FindViewById<Button>(Resource.Id.btnSwitchView);

            // Initialize text views
            fullScriptText.Text = string.Join("\n\n", scriptLines);
            lineByLineText.Text = scriptLines[currentIndex];

            // Ensure fullScriptText visible, lineByLineText hidden at start
            fullScriptText.Visibility = ViewStates.Visible;
            lineByLineText.Visibility = ViewStates.Gone;

            // Button events
            btnNext.Click += (s, e) => ShowNextLine();
            btnPrevious.Click += (s, e) => ShowPreviousLine();
            btnSwitchView.Click += (s, e) => ToggleView();
        }

        private void ShowNextLine()
        {
            if (currentIndex < scriptLines.Count - 1)
            {
                currentIndex++;
                AnimateTextChange(lineByLineText, scriptLines[currentIndex]);
            }
        }

        private void ShowPreviousLine()
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                AnimateTextChange(lineByLineText, scriptLines[currentIndex]);
            }
        }

        private void ToggleView()
        {
            isFullView = !isFullView;

            if (isFullView)
            {
                AnimateFadeOut(lineByLineText);
                AnimateFadeIn(fullScriptText);
            }
            else
            {
                AnimateFadeOut(fullScriptText);
                AnimateFadeIn(lineByLineText);
            }
        }

        private void AnimateFadeIn(View view)
        {
            view.Visibility = ViewStates.Visible;
            var fadeIn = new AlphaAnimation(0, 1) { Duration = 300 };
            view.StartAnimation(fadeIn);
        }

        private void AnimateFadeOut(View view)
        {
            var fadeOut = new AlphaAnimation(1, 0) { Duration = 300 };
            fadeOut.SetAnimationListener(new FadeOutListener(view));
            view.StartAnimation(fadeOut);
        }

        private void AnimateTextChange(TextView textView, string newText)
        {
            var fadeOut = new AlphaAnimation(1, 0) { Duration = 150 };
            fadeOut.SetAnimationListener(new TextChangeListener(textView, newText));
            textView.StartAnimation(fadeOut);
        }

        // Animation Listener classes
        private class FadeOutListener : Java.Lang.Object, Animation.IAnimationListener
        {
            private readonly View _view;

            public FadeOutListener(View view)
            {
                _view = view;
            }

            public void OnAnimationEnd(Animation animation)
            {
                _view.Visibility = ViewStates.Gone;
            }

            public void OnAnimationRepeat(Animation animation) { }
            public void OnAnimationStart(Animation animation) { }
        }

        private class TextChangeListener : Java.Lang.Object, Animation.IAnimationListener
        {
            private readonly TextView _textView;
            private readonly string _newText;

            public TextChangeListener(TextView textView, string newText)
            {
                _textView = textView;
                _newText = newText;
            }

            public void OnAnimationEnd(Animation animation)
            {
                _textView.Text = _newText;
                var fadeIn = new AlphaAnimation(0, 1) { Duration = 150 };
                _textView.StartAnimation(fadeIn);
            }

            public void OnAnimationRepeat(Animation animation) { }
            public void OnAnimationStart(Animation animation) { }
        }
    }
}
