namespace TF2FrameworkInterface
{
    /// <summary>
    /// disk folder/file specifics which may vary per TF2Mode
    /// </summary>
    public interface TF2Paths
    {
        /// <summary>
        /// The full path to the top-level game.  In default TF2, the default install location's Path is usually "C:\Program Files (x86)\Steam\steamapps\common\Team Fortress 2"
        /// </summary>
        string Path { get; }
        /// <summary>
        /// The full path to the folder below Path that contains config and other folders. Ends in "tf" in default TF2.
        /// </summary>
        string TFFolderPath { get; }
        /// <summary>
        /// The full path to the cfg folder below TFFolderPath.
        /// </summary>
        string CfgPath { get; }
        /// <summary>
        /// The full path to the full exe name including suffix
        /// </summary>
        string ExePath { get; }
    }

    /// <summary>
    /// Compatible TF2 variants
    /// </summary>
    public enum TF2Mode : int
    {
        TF2 = 1,
        TF2Classified = 2,
    }

    /// <summary>
    /// Paths for <see cref="TF2Mode.TF2"/>
    /// </summary>
    public class DefaultPaths : TF2Paths
    {
        public const string DefaultTF2Path = @"C:\Program Files (x86)\Steam\steamapps\common\Team Fortress 2";

        virtual public string Path => DefaultTF2Path;

        // exe changed from "hl2.exe" on April 18, 2024
        private string ExeName => @"tf_win64.exe";// 32 bit: @"tf.exe"
        public string ExePath => System.IO.Path.Combine(Path, ExeName);

        private string TFFolder => "tf";
        public string TFFolderPath => System.IO.Path.Combine(Path, TFFolder);
        public string CfgPath => System.IO.Path.Combine(TFFolderPath, "cfg");
    }

    /// <summary>
    /// Paths for <see cref="TF2Mode.TF2Classified"/>
    /// </summary>
    public class TF2ClassifiedPaths : TF2Paths
    {
        public const string DefaultTF2ClassifiedPath = @"C:\Program Files (x86)\Steam\steamapps\common\Team Fortress 2 Classified";

        virtual public string Path => DefaultTF2ClassifiedPath;

        private string ExeName => @"tf2classified_win64.exe";
        public string ExePath => System.IO.Path.Combine(Path, ExeName);

        private string TFFolder => "tf2classified";
        public string TFFolderPath => System.IO.Path.Combine(Path, TFFolder);
        public string CfgPath => System.IO.Path.Combine(TFFolderPath, "cfg");
    }
}
