using Grammophone.DataAccess.Tests.Cases;
using Grammophone.DataAccess.Tests.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Grammophone.DataAccess.Tests.Cases.EntityFramework
{
	/// <summary>
	/// Entity Framework 6 set-operation tests.
	/// </summary>
	[TestClass]
	public class EFSetOperationsTests : SetOperationsTestCases
	{
		#region Protected methods

		/// <inheritdoc/>
		protected override IMusicDomainContainer CreateDomainContainer()
		{
			return EFTestFactory.CreateDomainContainer();
		}

		#endregion
	}
}
