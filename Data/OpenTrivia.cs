using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using Labb_3___Quiz_Configurator.Models;

namespace Labb_3___Quiz_Configurator.Data
{
    class OpenTrivia
    {
        private readonly HttpClient _httpClient = new();

        private static string GetTriviaURL(int amount, int? category, string difficulty) 
        {
            string webAdress = $"https://opentdb.com/api.php?amount={amount}&type=multiple";

            if (category > 0) 
            {
                webAdress += $"&category={category}";
            }

            if(!string.IsNullOrEmpty(difficulty) && difficulty != "Any") 
            {
                webAdress += $"&difficulty={difficulty.ToLower()}";
            }

            return webAdress ;
        
        }

        public async Task<List<Question>> GetQuestions(int amount, int? category, string difficulty)
        { 
            Trivia
        }

    }
}
