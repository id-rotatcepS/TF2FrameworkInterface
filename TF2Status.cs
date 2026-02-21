using System.Text.RegularExpressions;

namespace TF2FrameworkInterface
{
    /// <summary>
    /// a row of data from the "status" tf2 console command.
    /// </summary>
    public class TF2Status
    {
        public static Regex Matcher => new Regex(
            // status command format:
            //# userid name                uniqueid            connected ping loss state
            //#    744 "rotatcepS ⚙"     [U:1:123605865]     02:31       95    0 active
            // turns out connected could have an hour part... just in case allowing for empty minute part
            @"^#\s+(?<userid>\d+)\s+\""(?<name>.*)\""\s+(?<uniqueid>\[U:\d+:\d+\])\s+(?:(?:(?<connected_hr>\d+):)?(?<connected_min>\d+):)?(?<connected_sec>\d?\d)\s+(?<ping>\d+)\s+(?<loss>\d+)\s+(?<state>.*)"
            );

        /// <summary>
        /// "userid" in game status.  e.g. 744
        /// </summary>
        public string GameUserID { get; private set; }
        /// <summary>
        /// "name" in game status.
        /// </summary>
        public string UserName { get; private set; }
        /// <summary>
        /// "uniqueid" in game status. e.g. [U:1:132658037]
        /// </summary>
        public string SteamUniqueID { get; private set; }
        /// <summary>
        /// "connected" in game status. e.g. 02:31 is returned here as 151
        /// </summary>
        public int ConnectedSeconds { get; private set; }
        /// <summary>
        /// "ping" in game status.
        /// </summary>
        public int Ping { get; private set; }
        /// <summary>
        /// "loss" in game status. Usually 0
        /// </summary>
        public int Loss { get; private set; }
        /// <summary>
        /// "state" in game status e.g. "active" or "spawning"
        /// (per tf2bd: Invalid, Challenging, Connecting, Spawning, Active)
        /// </summary>
        public string UserState { get; private set; }

        public TF2Status(Match match)
        {
            GameUserID = match.Groups["userid"].Value;
            UserName = match.Groups["name"].Value;
            SteamUniqueID = match.Groups["uniqueid"].Value;

            int hrs = GetOptionalInt(match, "connected_hr");
            int min = GetOptionalInt(match, "connected_min");
            //min += hrs * 60;
            int sec = GetOptionalInt(match, "connected_sec");
            //sec += min * 60;
            ConnectedSeconds = sec + (min * 60) + (hrs * 60 * 60);

            Ping = GetInt(match.Groups["ping"].Value);
            Loss = GetInt(match.Groups["loss"].Value);
            UserState = match.Groups["state"].Value;
        }

        private int GetOptionalInt(Match match, string groupname)
        {
            int val = 0;
            if (match.Groups[groupname].Success)
                val = GetInt(match.Groups[groupname].Value);
            return val;
        }

        private int GetInt(string value)
        {
            try
            {
                return int.Parse(value);
            }
            catch
            {
                return 0;
            }
        }

        public bool IsDifferent(TF2Status lastGoodStatus)
        {
            if (lastGoodStatus == null)
                return true;

            return SteamUniqueID != lastGoodStatus.SteamUniqueID
                || ConnectedSeconds != lastGoodStatus.ConnectedSeconds
                || UserName != lastGoodStatus.UserName
                || UserState != lastGoodStatus.UserState
                || GameUserID != lastGoodStatus.GameUserID
                ;
        }

    }

}
