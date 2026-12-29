using Labb_3___Quiz_Configurator.Commands;
using Labb_3___Quiz_Configurator.Models;
using Labb_3___Quiz_Configurator.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Labb_3___Quiz_Configurator.ViewModels
{
    class ConfigurationViewModel : ViewModelBase
    {
        private readonly MainWindowViewModel? _mainWindowViewModel;
        public QuestionPackViewModel? ActivePack { get => _mainWindowViewModel?.ActivePack; }

        public event EventHandler? MakeNewPack;
        public event EventHandler? PackOptions;
        public event EventHandler? ImportPack;

        public RelayCommand? NewPackDialogCommand { get; }
        public RelayCommand? OptionPackDialogCommand { get; }
        public RelayCommand? DeletePackDialogCommand { get; }
        public RelayCommand? ImportDialogCommand { get; }


        public void RaiseActivePackChange() => RaisePropertyChange(nameof(ActivePack));

        public ConfigurationViewModel(MainWindowViewModel? mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;


        }

        private void RaiseMakeNewPack() {
            MakeNewPack?.Invoke(this, EventArgs.Empty);
        }

        private void RaisePackOptions()
        {
            PackOptions?.Invoke(this, EventArgs.Empty);
        }

        private void RaiseImportPack()
        {
            ImportPack?.Invoke(this, EventArgs.Empty);
        }

        public void CreatePack() 
        {
            var Pack = new QuestionPack("<PackName>", Diffculty.Medium, 60);
            var PackViewModel = new QuestionPackViewModel(Pack);
            _mainWindowViewModel?.Packs.Add(PackViewModel);
            _mainWindowViewModel?.ActivePack = PackViewModel;
        }


        private void ChangePackName(object? obj)
        {
            ActivePack.Name = "New Name";
            //throw new NotImplementedException();
            var triviaData = new OpenTriviaData();

        }

        private void DisplayContent(object? obj)
        {
            //throw new NotImplementedException();
        }
    }
}
