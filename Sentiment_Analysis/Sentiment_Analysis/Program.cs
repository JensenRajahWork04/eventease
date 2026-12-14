namespace Sentiment_Analysis
{
    internal class Program
    {
        static Dictionary<string, int> sentimentWords = new Dictionary<string, int>
        {
            {"happy", 2}, {"great", 2}, {"amazing", 2}, {"grateful", 2}, // Positive Words
            {"depressed", -2 }, {"bad", -2}, {"sad", -3}, {"frustrated", -3}, // Negative Words
            {"okay", 0}, {"decent", 1}, {"alright", 1}, {"fine", 1} // Neutral Words
        };

        static void Main(string[] args)
        {
            // Welcome Message
            Console.WriteLine("Welcome to Customer Relations: ");

            // Prompt the user to enter a message
            Console.WriteLine("Please let us know about your experience: ");

            // 1. FIXED: Added the '=' sign here
            string userInput = Console.ReadLine().ToLower();

            // Analyze the sentiment score
            int sentimentScore = AnalyzeSentiment(userInput);

            // Display the sentiment score
            Console.WriteLine($"Overall Sentiment Score = {sentimentScore}");

            //Using a decision structure respond to the user
            if (sentimentScore > 0)
            {
                Console.WriteLine("I am happy, you are doing well.Thank you for your feedback!");
            }
            else if (sentimentScore < 1)
            {
                Console.WriteLine("I am sorry you feel that way, how can i help?");
            }
            else
            {
                Console.WriteLine("Let's keep going!");
            }

            Console.ReadKey();

        }

        // 2. FIXED: Removed the trailing semicolon
        static int AnalyzeSentiment(string userInput)
        {
            // 3. FIXED: The entire logic is now inside this method's opening and closing brackets

            // Split the input into Individual words. 
            // (I added the punctuation handling here so periods and commas don't break your word matching!)
            string[] words = userInput.Split(new char[] { ' ', '.', ',', '!' }, StringSplitOptions.RemoveEmptyEntries);

            // Score
            int score = 0;

            // Loop through each word
            foreach (var word in words)
            {
                // Check if the word is part of sentiment dictionary
                if (sentimentWords.ContainsKey(word))
                {
                    score += sentimentWords[word];
                }
            }


            return score; // Return Score 

            
        } // This is where the AnalyzeSentiment method actually ends now!
    }
}