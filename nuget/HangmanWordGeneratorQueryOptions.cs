using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.HangmanWordGenerator
{
    /// <summary>
    /// Query options for the Hangman Word Generator API
    /// </summary>
    public class HangmanWordGeneratorQueryOptions
    {
        /// <summary>
        /// Word category
        /// </summary>
        [JsonProperty("category")]
        public string Category { get; set; }

        /// <summary>
        /// Difficulty by letter count: easy is 6 letters or fewer, medium 5-9, hard 8 or more
        /// </summary>
        [JsonProperty("difficulty")]
        public string Difficulty { get; set; }

        /// <summary>
        /// Number of words
        /// </summary>
        [JsonProperty("count")]
        public int? Count { get; set; }

        /// <summary>
        /// Set to true to generate a downloadable puzzle image
        /// </summary>
        [JsonProperty("image")]
        public bool? Image { get; set; }
    }
}
