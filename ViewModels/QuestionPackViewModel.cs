using Labb_3___Quiz_Configurator.Commands;
using Labb_3___Quiz_Configurator.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Labb_3___Quiz_Configurator.ViewModels
{
    internal class QuestionPackViewModel : ViewModelBase
    {
        private readonly QuestionPack _model;
        private Question? activeQuestion;
        private bool editAllowed = true;
        public QuestionPack Model => _model;

        public QuestionPackViewModel(QuestionPack model)
        {
            _model = model;
            Questions = new ObservableCollection<Question>(_model.Questions);

            AddQuestionCommand = new RelayCommand(_ => AddQuestion(), AddPermission);
            RemoveQuestionCommand = new RelayCommand(RemoveQuestion, DeletePermission);

        }

        public RelayCommand AddQuestionCommand { get;}
        public RelayCommand RemoveQuestionCommand { get; }

        public string Name
        {
            get { return _model.Name;}
            set 
            {
                if (_model.Name == value)
                    return;

                _model.Name = value;
                RaisePropertyChange();
            
            }
        
        }

        public Diffculty Difficulty
        {
            get { return _model.Diffculty; }
            set {
                if (_model.Diffculty == value)
                    return;
                _model.Diffculty = value;
                RaisePropertyChange();        
            }
        
        }

        public Diffculty[] difficultyLevels => (Diffculty[])Enum.GetValues(typeof(Diffculty));

        //public event PropertyChangedEventHandler? PropertyChanged;

        public int TimeLimitInSeconds
        { 
            get => _model.TimeLimitInSeconds;
            set 
            {
                if (_model.TimeLimitInSeconds == value)
                    return;
                _model.TimeLimitInSeconds = value;
                RaisePropertyChange(); 

            }
        }


        public ObservableCollection<Question> Questions { get; }

        public Question? ActiveQuestion
        {
            get => activeQuestion;
            set {
                if (SetProperty(ref activeQuestion, value)) { 
                    RemoveQuestionCommand.RaiseCanExecuteChanged();
                }
            }
        
        }

        public bool EditAllowed
        {
            get => editAllowed;
            set {
                if (SetProperty(ref editAllowed, value))
                { 
                    AddQuestionCommand?.RaiseCanExecuteChanged();
                    RemoveQuestionCommand?.RaiseCanExecuteChanged();
                }
            }

        }

        

        public void AddQuestion() {

            var myQuestion = new Question("my Question", "Correct", "1: Wrong", "2: Wrong", "3: Wrong");
            AddToQuestionPack(myQuestion);
        }

        public void RemoveQuestion(object? obj) {
            if (activeQuestion != null) { 
                _model.Questions.Remove(activeQuestion);
                Questions.Remove(activeQuestion);
            
            }
        }

        public void AddToQuestionPack(Question myQuiz) {
            Questions.Add(myQuiz);
            _model.Questions.Add(myQuiz);
        }

        private bool AddPermission(object? obj) {
            return editAllowed;
        }

        private bool DeletePermission(object? obj) {
            
            return activeQuestion != null && editAllowed;
            
        }


    }



 }

