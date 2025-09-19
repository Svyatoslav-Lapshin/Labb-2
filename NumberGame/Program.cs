using System.Diagnostics.Metrics;


//Net25
//Svyatoslav Lapshin 
namespace NumbersGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool isPlaying = true;

            Console.Write("Välkomemn, det finns olika svårighetsnivå: \n1: enkel \n2: mellan \n3: svår \nTryck mellan 1-3 för att välja nivå:");
            //This while answer for the restart the game 
            while (isPlaying)
            {
                int max_digits = 0; //This variabel needs for the lenght of number which will be send to the Random method 
                int amountOfTries = 0;//This variabel needs for the counter which answer for the logic of the game
                int userLevelChoice = UserInput(1, 3); //Just regular input from the user and method which check input 

                //Switch case answer for the game where depends on the user answer choice the game level
                switch (userLevelChoice)
                {
                    //Easy
                    case 1:
                        Console.WriteLine("Enkel nivå har du 5 försök och tal ligger mellan 1-10!");
                        max_digits = 11;
                        amountOfTries = 5;
                        PlayinGame(amountOfTries, max_digits);
                        break;
                    //Medium
                    case 2:
                        Console.WriteLine("Mellan nivå har du 7 försök och tal ligger mellan 1-25!");
                        max_digits = 26;
                        amountOfTries = 7;
                        PlayinGame(amountOfTries, max_digits);
                        break;
                    //Hard
                    case 3:
                        Console.WriteLine("Svår nivå har du 9 försök och tal ligger mellan 1-50!");
                        max_digits = 51;
                        amountOfTries = 9;
                        PlayinGame(amountOfTries, max_digits);
                        break;

                }
                //After the game we ask if user what to play more
                Console.Write("\nVill du spela igen? \nVälj 1:(ja) eller 2:(nej): ");
                int userChoice = UserInput(1, 2);


                if (userChoice == 2)
                {
                    isPlaying = false;
                }
                else
                {
                    Console.Clear();
                    Console.Write("Det finns olika svårighetsnivå: \n1: enekel \n2: mellan \n3: svår. \nTryck mellan 1-3 för att välja nivå:");
                }
            }
        }
        //This method answer for the game logic where players guess a number and we send it to the other method where we can check win condition 
        public static void PlayinGame(int amountOfTryes, int max_digits)
        {
            int counter = 0;
            int randomNumber = GenerateRandomNum(max_digits);
           
            while (counter < amountOfTryes)
            {
                int userInput = UserInput(1, max_digits - 1); //we need -1 here because other we can't write every numbers that we need

                bool checkWinCondition = CheckGuess(userInput, randomNumber); //Check win condition and other options
                if (checkWinCondition) { break; }
                counter++;
            }
            if (counter == amountOfTryes)
            {
                Console.WriteLine("Tyvärr, du lyckades inte gissa talet på fem försök!");
            }


        }
        public static bool CheckGuess(int guess, int randomNumber)
        {
            Random rnd = new Random();
            //Difference text for the answer when player guess a number
            string[] answersForHigh = { "Tyvärr, du gissade för högt!", "Haha! Det var för högt!", "Bra gissat, men det var för hög", "Tyvärr, du gissade för högt!" };
            int randomAnswerHigh = rnd.Next(answersForHigh.Length);
            //Difference text for the answer when player guess a number
            string[] answersForLow = { "Haha! Det var för lågt!", "Det är lägre än ditt gissade tal", "Bra gissat, men det var för låg", "Tyvärr, du gissade för lågt!" };
            int randomAnswerLow = rnd.Next(answersForLow.Length);

            if (guess == randomNumber)
            {

                Console.WriteLine("Wohoo!, Du klarade det!");
                return true;
            }
            else
            {
                int diff = Math.Abs(randomNumber - guess); //calculates the difference.
                if (diff <= 3)
                {
                    Console.WriteLine("Det bränns!");
                    return false;
                }
                else if (guess > randomNumber)
                {
                    Console.WriteLine($"{answersForHigh[randomAnswerHigh]}");
                    return false;
                }
                else
                {
                    Console.WriteLine($"{answersForLow[randomAnswerLow]}");
                    return false;
                }

            }
        }

        //Check user input and if it's not correct will loop until it true
        public static int UserInput(int minValue, int maxValue)
        {

            while (true)
            {

                bool isNUmber = int.TryParse(Console.ReadLine(), out int userInput); //Read input from user and check if it's correct

                //Check every option and if all opthion is path will return value
                if (isNUmber && userInput >= minValue && userInput <= maxValue)
                {
                    return userInput;
                }
                else
                {
                    Console.Write($"\nDu måste mata in en giltig siffra mellan {minValue} och {maxValue}: ");  //Return error message to usser
                }
            }
        }
        //Method which will generate a random number for the game 
        public static int GenerateRandomNum(int maxValue)
        {
            Random rnd = new Random();
            int randomNum = rnd.Next(1, maxValue);
            return randomNum;
        }
    }
}
