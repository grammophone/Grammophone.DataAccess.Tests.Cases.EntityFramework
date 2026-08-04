using System;
using System.Configuration;
using System.IO;
using Grammophone.DataAccess.EntityFramework;
using Grammophone.DataAccess.Tests.Domain;
using Grammophone.DataAccess.Tests.Domain.EntityFramework;

namespace Grammophone.DataAccess.Tests.Cases.EntityFramework
{
	/// <summary>
	/// Factory methods for Entity Framework 6 tests.
	/// </summary>
	internal static class EFTestFactory
	{
		#region Public methods

		/// <summary>
		/// Create a music domain container.
		/// </summary>
		public static IMusicDomainContainer CreateDomainContainer()
		{
			EnsureDataDirectory();

			var innerContainer = new EFMusicDomainContainer("default")
			{
				ExceptionTransformer = new SqlServerExceptionTransformer()
			};

			return new EFMusicDomainContainerAdapter(innerContainer);
		}

		/// <summary>
		/// Ensure that <c>DataDirectory</c> points to the configured database scratchpad.
		/// </summary>
		public static void EnsureDataDirectory()
		{
			var appSetting = ConfigurationManager.AppSettings["dataDir"];
			var baseDir = AppDomain.CurrentDomain.BaseDirectory;
			var path = Path.Combine(baseDir, appSetting);
			var fullPath = Path.GetFullPath(path);

			Directory.CreateDirectory(fullPath);
			AppDomain.CurrentDomain.SetData("DataDirectory", fullPath);
		}

		#endregion
	}
}
