namespace MovieCollection.MyAnimeList.Models
{
    using System;
    using Newtonsoft.Json;

    public class Paging
    {
        [JsonProperty("previous")]
        public Uri? Previous { get; set; }

        [JsonProperty("next")]
        public Uri? Next { get; set; }
    }
}
