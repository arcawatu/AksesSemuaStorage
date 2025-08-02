using System;
using System.Collections.Generic;

namespace MySNMod.Core;

public class LogLimiter
{
	private const string _DEFAULT_TAG = "LogLimiter";

	private readonly TimeSpan _CleanUpInterval;

	private readonly Dictionary<string, DateTime> _MessagesOnSource = new Dictionary<string, DateTime>();

	private readonly Dictionary<string, DateTime> _Messages = new Dictionary<string, DateTime>();

	private readonly ModLogger _Logger;

	private DateTime _LastCleanUp = DateTime.UtcNow;

	public LogLimiter(ModLogger logger, int cleanUpIntervalSeconds = 10)
	{
		_Logger = logger;
		_CleanUpInterval = TimeSpan.FromSeconds(cleanUpIntervalSeconds);
		_Logger.EnableTag("LogLimiter");
	}

	public void Log(string message, string tag = "LogLimiter", float intervalSeconds = 1f)
	{
	}

	public void LogSource(string message, string source, string tag = "LogLimiter", float intervalSeconds = 1f)
	{
	}

	private void CleanUpOldMessages(DateTime now)
	{
	}
}
