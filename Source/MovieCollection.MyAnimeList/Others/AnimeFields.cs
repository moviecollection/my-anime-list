namespace MovieCollection.MyAnimeList
{
    /// <summary>
    /// A helper class for anime field names.
    /// </summary>
    public static class AnimeFields
    {
        /// <summary>
        /// Gets all of the anime fields that can be included in non-list endpoints.
        /// </summary>
        public static string[] All =>
        [
            .. ForList,
            "pictures",
            "background",
            "related_anime",
            "related_manga",
            "recommendations",
            "statistics",
        ];

        /// <summary>
        /// Gets the anime fields that can be included in the list endpoints.
        /// </summary>
        public static string[] ForList =>
        [
            "alternative_titles",
            "start_date",
            "end_date",
            "synopsis",
            "mean",
            "rank",
            "popularity",
            "num_list_users",
            "num_scoring_users",
            "nsfw",
            "genres",
            "created_at",
            "updated_at",
            "media_type",
            "status",
            "my_list_status",
            "num_episodes",
            "start_season",
            "broadcast",
            "source",
            "average_episode_duration",
            "rating",
            "studios",
        ];
    }
}
