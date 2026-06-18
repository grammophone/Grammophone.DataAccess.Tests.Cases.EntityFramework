using System.Data.Entity;
using Grammophone.DataAccess.Tests.Cases;
using Grammophone.DataAccess.Tests.Domain.EntityFramework;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Grammophone.DataAccess.Tests.Cases.EntityFramework
{
	/// <summary>
	/// Assembly initialization for Entity Framework 6 tests.
	/// </summary>
	[TestClass]
	public class EFTestAssemblyInitialization
	{
		#region Public methods

		/// <summary>
		/// Initialize the test database.
		/// </summary>
		/// <param name="context">The test context.</param>
		[AssemblyInitialize]
		public static void Initialize(TestContext context)
		{
			EFTestFactory.EnsureDataDirectory();

			Database.SetInitializer(new DropCreateDatabaseAlways<EFMusicDomainContainer>());

			using (var domainContainer = EFTestFactory.CreateDomainContainer())
			{
				MusicTestDataSeeder.Seed(domainContainer);
			}
		}

		#endregion
	}
}
