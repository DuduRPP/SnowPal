using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SnowPal.Models;

namespace SnowPal
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly Game _game;

        [ObservableProperty]
        public partial string WordDisplay { get; set; }

        [ObservableProperty]
        public partial List<GameLetter> Letters { get; set; }

        public MainViewModel()
        {
            _game = new Game();
            Letters = new List<GameLetter>();
            for (char c = 'A'; c <= 'Z'; c++)
            {
                Letters.Add(new GameLetter(c));
            }
            StartNewGame();
        }

        // Starts a new game and updates the properties
        public void StartNewGame()
        {

            UpdateProperties();
        }

        // Command executed when a letter is guessed
        [RelayCommand]
        public void OnLetterGuessed(char LetterValue)
        {
            Debug.WriteLine($"Letter guessed: {LetterValue}");
            UpdateProperties(LetterValue);
        }


        // Ends the game, disables letters, and shows the end game message


        // Command executed when the popup close button is clicked


        // Shows the end game message in a popup


        // Updates the properties bound to the UI
        private void UpdateProperties(char LetterValue = '\0')
        {
            if (LetterValue != '\0')
            {
                GameLetter? foundLetter = Letters.Find(letter => letter.Character == LetterValue);
                if (foundLetter != null)
                {
                    foundLetter.IsAvailable = false;
                }
            }
            Debug.WriteLine("Updating properties...");
            WordDisplay = string.Join(" ", _game.GuessedWord);

        }
    }
}
