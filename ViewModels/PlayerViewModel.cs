using Labb_3___Quiz_Configurator.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Threading;

namespace Labb_3___Quiz_Configurator.ViewModels
{
    class PlayerViewModel : ViewModelBase
    {
        private readonly MainWindowViewModel? _mainWindowViewModel;

        private DispatcherTimer gameTimer;

        private List<Question> randomizedQuestions = new();
        private Question currentQuestion;
        private int quizIndex;
        private int correctQuiz;
        private int quizTimer;
        private bool sessionActive;
        private bool questionActive;



        public PlayerViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;

            gameTimer = new DispatcherTimer();
            gameTimer.Interval = TimeSpan.FromSeconds(1);
            gameTimer.Tick += Ticker;
        }

        public int QuizTime 
        {
            get => quizTimer;
            set
            {
                quizTimer = value;
                RaisePropertyChange();
            }
        
        }

        private void Ticker(object? sender, EventArgs e) 
        {
            if (quizTimer > 0) {
                quizTimer--;
                return;
            }
        }
    }
}
