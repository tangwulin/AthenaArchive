namespace AthenaArchive.Scraper.Twitter;

public static class Constant
{
    public static readonly string OP_SearchTimeline = "AIdc203rPpK_k_2KWSdm7g/SearchTimeline";
    public static readonly string OP_UserByRestId = "WJ7rCtezBVT6nk6VM5R8Bw/UserByRestId";
    public static readonly string OP_UserByScreenName = "1VOOyvKkiI3FMmkeDNxM9A/UserByScreenName";
    public static readonly string OP_TweetDetail = "_8aYOgEDz35BrBcBal1-_w/TweetDetail";
    public static readonly string OP_Followers = "Elc_-qTARceHpztqhI9PQA/Followers";
    public static readonly string OP_Following = "C1qZ6bs-L3oc_TKSZyxkXQ/Following";
    public static readonly string OP_Retweeters = "i-CI8t2pJD15euZJErEDrg/Retweeters";
    public static readonly string OP_UserTweets = "HeWHY26ItCfUmm1e6ITjeA/UserTweets";
    public static readonly string OP_UserTweetsAndReplies = "OAx9yEcW3JA9bPo63pcYlA/UserTweetsAndReplies";
    public static readonly string OP_ListLatestTweetsTimeline = "BkauSnPUDQTeeJsxq17opA/ListLatestTweetsTimeline";
    public static readonly string OP_BlueVerifiedFollowers = "ZpmVpf_fBIUgdPErpq2wWg/BlueVerifiedFollowers";
    public static readonly string OP_UserCreatorSubscriptions = "7qcGrVKpcooih_VvJLA1ng/UserCreatorSubscriptions";
    public static readonly string OP_UserMedia = "vFPc2LVIu7so2uA_gHQAdg/UserMedia";
    public static readonly string OP_Bookmarks = "-LGfdImKeQz0xS_jjUwzlA/Bookmarks";
    public static readonly string OP_GenericTimelineById = "CT0YFEFf5GOYa5DJcxM91w/GenericTimelineById";

    public static readonly string GQL_URL = "https://x.com/i/api/graphql";

    public static readonly KeyValuePair<string, bool>[] GqlFeatures =
    [
        new("articles_preview_enabled", false),
        new("c9s_tweet_anatomy_moderator_badge_enabled", true),
        new("communities_web_enable_tweet_community_results_fetch", true),
        new("creator_subscriptions_quote_tweet_preview_enabled", false),
        new("creator_subscriptions_tweet_preview_api_enabled", true),
        new("freedom_of_speech_not_reach_fetch_enabled", true),
        new("graphql_is_translatable_rweb_tweet_is_translatable_enabled", true),
        new("longform_notetweets_consumption_enabled", true),
        new("longform_notetweets_inline_media_enabled", true),
        new("longform_notetweets_rich_text_read_enabled", true),
        new("responsive_web_edit_tweet_api_enabled", true),
        new("responsive_web_enhance_cards_enabled", false),
        new("responsive_web_graphql_exclude_directive_enabled", true),
        new("responsive_web_graphql_skip_user_profile_image_extensions_enabled", false),
        new("responsive_web_graphql_timeline_navigation_enabled", true),
        new("responsive_web_media_download_video_enabled", false),
        new("responsive_web_twitter_article_tweet_consumption_enabled", true),
        new("rweb_tipjar_consumption_enabled", true),
        new("rweb_video_timestamps_enabled", true),
        new("standardized_nudges_misinfo", true),
        new("tweet_awards_web_tipping_enabled", false),
        new("tweet_with_visibility_results_prefer_gql_limited_actions_policy_enabled", true),
        new("tweet_with_visibility_results_prefer_gql_media_interstitial_enabled", false),
        new("tweetypie_unmention_optimization_enabled", true),
        new("verified_phone_label_enabled", false),
        new("view_counts_everywhere_api_enabled", true),
        new("responsive_web_grok_analyze_button_fetch_trends_enabled", false),
        new("premium_content_api_read_enabled", false),
        new("profile_label_improvements_pcf_label_in_post_enabled", false),
        new("responsive_web_grok_share_attachment_enabled", false),
        new("responsive_web_grok_analyze_post_followups_enabled", false),
        new("responsive_web_grok_image_annotation_enabled", false),
        new("responsive_web_grok_analysis_button_from_backend", false),
        new("responsive_web_jetfuel_frame", false),
        new("rweb_video_screen_enabled", true),
        new("responsive_web_grok_show_grok_translated_post", true)
    ];

    


}