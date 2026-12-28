using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;

namespace TF2FrameworkInterface
{

    /// <summary>
    /// This class embodies a Re-usable rcon sequence that will include output via a log file.
    /// Turns out to be a little difficult - have to wait on tf2 to flush the new file out odd intervals, 
    /// and have to convince it to flush access to the file after clearing the filename.
    /// 
    /// con_filter_text "[U:";con_filter_enable 1;con_logfile "myoutput.txt"; status; con_logfile "";con_filter_enable 0; con_filter_text ""
    /// unfortunately filters don't apply to the log, so just
    /// clear file then
    /// con_logfile "myoutput.txt"; status; con_logfile "";
    /// we can do our own filtering.  Maybe even accept filter in definition but do it manually instead of from con_filter
    /// </summary>
    public class CommandLogOutput
    {
        public CommandLogOutput(TF2Instance tf2, string tf2Path)
        {
            TF2 = tf2;
            TF2Path = tf2Path;
        }

        public string Command { get; set; }

        /// <summary>
        /// Filter is important because other text from game events WILL APPEAR in the middle of your output
        /// </summary>
        public Regex Filter { get; set; }

        public string LogFileName { get; set; } = "TF2SpectatorCommandLogOutput.txt";//.ToLower(); // apparently it ignores case when you set log file name?

        protected string LogFileContent { get; set; }

        protected string LogFilePath
            => Path.Combine(TF2Path, TF2Instance.TFFolder, LogFileName);

        //public delegate void StatusEvent(StatusCommandLogOutput source);
        //public event StatusEvent StatusUpdated;

        private IEnumerable<string> LastLogResultsFiltered = null;
        protected IEnumerable<string> LogResultsFiltered
        {
            get
            {
                IEnumerable<string> filtered = FilteredLines(LogFileContent);
                if (filtered != null && filtered.Any())
                {
                    LastLogResultsFiltered = filtered;
                    //TODO results in an update stack overflow.  But now I'm not getting notifications when I have status.
                    //StatusUpdated?.DynamicInvoke(this);
                }

                return LastLogResultsFiltered;
            }
        }

        private TF2Instance TF2 { get; }
        private string TF2Path { get; }

        public IEnumerable<string> GetNewLogResults()
        {
            RunLoggedCommand();
            return LogResultsFiltered;
        }

        private IEnumerable<string> FilteredLines(string text)
        {
            if (text == null)
                return null;

            string[] lines = ExtractLogLines(text);

            if (Filter == null)
                return lines;

            IEnumerable<string> filtered = lines.Where(
                line =>
                Filter.IsMatch(line)
                );

            return filtered;
        }

        private static string[] ExtractLogLines(string text)
        {
            return text.Split(new string[] { "\r\n" }, System.StringSplitOptions.RemoveEmptyEntries);
        }

        protected void RunLoggedCommand()
        {
            if (string.IsNullOrWhiteSpace(Command))
                return;
            if (LogFileName == null)
                return;

            //LoggedCommand loggedCommand = new LoggedCommand(Command, LogFileName);

            try
            {
                File.Delete(LogFilePath);

                bool completed =
                // have to set log file in a separate line for it to actually start logging.
                TF2.SendCommand(new StringCommand($";con_logfile \"\";echo end;con_logfile \"{LogFileName}\""
                    ), (result) => { })
                    .Wait(TF2Instance.COMMAND_TIMEOUT);

                if (completed) completed =
                        TF2.SendCommand(new StringCommand(
                            Command
                            ),
                            (result) => { }) // not interested - the log is what's interesting.
                        .Wait(TF2Instance.COMMAND_TIMEOUT);

                if (completed) completed =
                    TF2.SendCommand(new StringCommand(
                    ";echo end;wait 30;" +// let the command write before closing the log file.
                    $"con_logfile \"\"" +
                    $";wait 30;echo end;"// force log to drop reference to the file.
                    ), (result) => { })
                    .Wait(TF2Instance.COMMAND_TIMEOUT);

                // give the file time to appear
                if (completed)
                {
                    for (int i = 0; i < 8 && !File.Exists(LogFilePath); ++i)
                    {
                        Thread.Sleep(250);
                    }
                    LogFileContent = File.ReadAllText(LogFilePath);
                }
            }
            catch
            {
                // file may be locked still, so we can't delete... try again later after another attempt to change filename
                // also maybe file could not exist for reading because...I dunno, slow flush I guess.
                return;
            }
            finally
            {
                _ = TF2.SendCommand(new StringCommand($"con_logfile \"\""), (result) => { });
            }
        }
    }

    /// <summary>
    /// Re-usable Log-based command where command is "status" with a filter that only includes lines of user status.
    /// </summary>
    public class StatusCommandLogOutput : CommandLogOutput
    {
        public StatusCommandLogOutput(TF2Instance tf2, string tf2Path)
            : base(tf2, tf2Path)
        {
            Command = "status";
            Filter = TF2Status.Matcher;
        }

        public IEnumerable<TF2Status> GetNewStatus()
        {
            RunLoggedCommand();
            return LogStatus;
        }

        public IEnumerable<TF2Status> LogStatus
            => (LogResultsFiltered ?? new List<string>())
            .Select(line => new TF2Status(Filter.Match(line)));
    }

}
