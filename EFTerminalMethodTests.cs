using Grammophone.DataAccess.Tests.Cases;
using Grammophone.DataAccess.Tests.Domain;
using Grammophone.DataAccess.Tests.Domain.EntityFramework;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Grammophone.DataAccess.Tests.Cases.EntityFramework
{
	/// <summary>
	/// Entity Framework 6 terminal method tests.
	/// </summary>
	[TestClass]
	public class EFTerminalMethodTests : TerminalMethodTestCases
	{
		#region Protected methods

		/// <inheritdoc/>
		protected override IMusicDomainContainer CreateDomainContainer()
		{
			return new EFTestDomainContainerAdapter(new EFTestDomainContainer("default"));
		}

		#endregion
	}
}
