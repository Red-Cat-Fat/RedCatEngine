using System.Collections.Generic;
using RedCatEngine.DependencyInjection.Specials.Diagnostics;

namespace RedCatEngine.DependencyInjection.Tests.SpecialSubClasses
{
	public sealed class RecordingContainerDiagnostics : IContainerDiagnostics
	{
		public List<string> Errors { get; } = new();

		public void Trace(string format, params object[] args)
		{
		}

		public void Error(string format, params object[] args)
		{
			Errors.Add(string.Format(format, args));
		}
	}
}
