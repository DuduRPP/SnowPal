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
        public partial int IncorrectGuesses { get; set; }

        [ObservableProperty]
        public partial int GuessesLeft { get; set; }

        [ObservableProperty]
        public partial string MessageTitle { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string MessageContent { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string PopUpToDisplay { get; set; } = "false";

        [ObservableProperty]
        public partial string WordDisplay { get; set; } = string.Empty;

        [ObservableProperty]
        public partial List<GameLetter> Letters { get; set; } = new List<GameLetter>();

        private string ImageSourcePath = "ms-appx:///Assets/snow-{0}.png";

        [ObservableProperty]
        public partial string ImageSorce { get; set; } = string.Empty;


        public MainViewModel()
        {
            _game = new Game();
            StartNewGame();
        }

        // Starts a new game and updates the properties
        public void StartNewGame()
        {
            
            _game.StartNewGame();

            PopUpToDisplay = "false";
            
            Letters = new List<GameLetter>();
            for (char c = 'A'; c <= 'Z'; c++)
            {
                Letters.Add(new GameLetter(c));
            }

            UpdateProperties();
        }

        // Command executed when a letter is guessed
        [RelayCommand]
        public void OnLetterGuessed(char LetterValue)
        {
            Debug.WriteLine($"Letter guessed: {LetterValue}");
            _game.PlayGame(LetterValue);
            if (_game.GameEnd)
            {
                EndGame();
            }
            else
            {
                UpdateProperties(LetterValue);
            }
        }


        // Ends the game, disables letters, and shows the end game message
        private void EndGame()
        {
            SetLettersIsEnabled(false);
            UpdateProperties();
            ShowEndGameMessage();
        }


        // Command executed when the popup close button is clicked
        [RelayCommand]
        public void ClosePopupClicked()
        {
            PopUpToDisplay = "false";
            SetLettersIsEnabled(true);
            StartNewGame();
        }

        // Shows the end game message in a popup
        private void ShowEndGameMessage()
        {
            MessageTitle = _game.MessageTitle;
            MessageContent = _game.MessageContent;
            PopUpToDisplay = "true";
        }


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
            Debug.WriteLine($"Updating properties... {ImageSorce}");
            WordDisplay = string.Join(" ", _game.GuessedWord);

            IncorrectGuesses = _game.IncorrectGuesses;
            GuessesLeft = _game.GuessesLeft;

            ImageSorce = string.Format(ImageSourcePath, IncorrectGuesses);
        }

        private void SetLettersIsEnabled(bool status)
        {
            foreach (var letter in Letters)
            {
                letter.IsAvailable = status;
            }
        }
    }
}
