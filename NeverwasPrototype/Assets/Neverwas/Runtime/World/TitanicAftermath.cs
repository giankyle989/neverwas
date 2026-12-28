namespace Neverwas
{
    // The morning belongs to the witnesses. Only the later account can name the dead.
    internal static class TitanicAftermath
    {
        public static string Talk(string speaker, bool ada, bool ivy, bool george, bool reunited = false, bool late = false) =>
            speaker switch
            {
                "Alf Finch" when ada => "I did wait, Mr Ward. Mum says you led her to the lamp. Feel how warm her fingers are now.",
                "Alf Finch" => "Your hands are cold, Mr Ward. Give them here. Have you seen Mum?",
                "Ada Finch" when george && !ivy => reunited ? "I saw Alf leave. You got me to the next boat. Hold still, George. One button." : "You brought Mr Hale back to tell me about Alf. Hold still, George. One button.",
                "Ada Finch" when reunited => "I saw Alf go down the side. I’d still be in that same queue if you hadn’t shown me the lamp, Mr Ward.",
                "Ada Finch" => "Mrs Hale’s husband showed me how Alf held her hands. Thank you for bringing him back, Mr Ward.",
                "Neighbour" when ada => "I took Alf in our boat. He kept his hands out of his sleeves so his mother would know him.",
                "Neighbour" => "I had Alf by the hand. They stopped the line just behind us. His mother wasn’t in our boat.",
                "Ivy Bell" when ada => "Seven, eight. There’s the bench, Mr Ward. Your arm got me to that boat. Now watch him warm hers.",
                "Ivy Bell" => "Seven, eight. Thank you for that left arm, Mr Ward. Now, Alf, turn your hands over. His other one.",
                "George Reed" when ada && !ivy => "You found me a place at the oars, Ellis. Mrs Finch, mind that blister. There, it went through.",
                "George Reed" when !ada && ivy => "Eight. I waited, Mrs Bell. Ellis, you got me off that rail and onto an oar. Look at the blisters.",
                "George Reed" when ada && ivy => "The officer put me on an oar, Ellis. Same old blisters. Alf, can I have the next turn?",
                "George Reed" => "You got me off that rail, Ellis. Now look what the oar’s done. Can you get this button?",
                "Passenger" when late => "Mrs Bell made it to the lamp. The boat had already gone.",
                "Passenger" => "I saw Mrs Bell at the seat, counting. They closed the line at the lamp before she could get aboard.",
                "Steward" => "Reed was directing folk at the rail. I heard the officer call for a rower. They put off without him.",
                _ => null
            };

        public static string Account(bool ada, bool ivy, bool george)
        {
            if (ada && ivy && george)
                return "Alf Finch, Ada Finch, Ivy Bell, George Reed and I, Ellis Ward, were together aboard Carpathia. All five of us survived the sinking of Titanic.";

            string alive = "Alf Finch" + (ada ? ", Ada Finch" : "") + (ivy ? ", Ivy Bell" : "") +
                (george ? ", George Reed" : "");
            string dead = (ada, ivy, george) switch
            {
                (false, false, false) => "Ada Finch, Ivy Bell and George Reed",
                (true, false, false) => "Ivy Bell and George Reed",
                (false, true, false) => "Ada Finch and George Reed",
                (false, false, true) => "Ada Finch and Ivy Bell",
                (false, true, true) => "Ada Finch",
                (true, false, true) => "Ivy Bell",
                _ => "George Reed"
            };
            return $"{alive} and I, Ellis Ward, survived the sinking of Titanic.\n\n{dead} died in the sinking.";
        }

        public static string Letter(bool ada, bool ivy, bool george)
        {
            if (!ada && !ivy && !george) return "";
            return "“I got here with Mrs Hale. She held on all night,” Alf dictates. " +
                (ada ? "Ada steadies the paper. " : "Ellis steadies the paper. ") +
                (ivy ? "Ivy says, “Tell them the trick with the hands.” " : "Alf shows how Mrs Bell turned her hands over. ") +
                (george ? "George signs slowly with his sore hand. " : "") +
                "A tray rattles on the next watch.";
        }
    }
}
