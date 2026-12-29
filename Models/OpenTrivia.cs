using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Labb_3___Quiz_Configurator.Models
{

    internal class OpenTriviaQuestion
    {
        [JsonPropertyName("question")]
        public string question { get; set; } = string.Empty;
        [JsonPropertyName("correct_answer")]
        public string correctAnswer { get; set; } = string.Empty;
        [JsonPropertyName("incorrect_answer")]
        public string[] incorrectAnswers { get; set; } = [];

    }

    internal class OpenTriviaCategory
    {
        [JsonPropertyName("id")]
        public int id { get; set; }
        [JsonPropertyName("incorrect_answer")]
        public string name { get; set; } = string.Empty;
    }

    internal enum OpenTriviaDifficulty
    {
        Any, Easy, medium, Hard
    }

    internal class OpenTriviaGetResponse
    {
        [JsonPropertyName("response_code")]
        public int responseCode { get; set; }
        [JsonPropertyName("results")]
        public List<OpenTriviaQuestion> results { get; set; } = [];
    }


    internal class OpenTriviaGetCategoryResponse
    {
        [JsonPropertyName("trivia_categories")]
        public List<OpenTriviaCategory> triviaCategory { get; set; } = []; 
    }
}
