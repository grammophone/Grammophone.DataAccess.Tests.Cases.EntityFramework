# Grammophone.DataAccess.Tests.Cases.EntityFramework

Concrete MSTest project for running the shared data access test cases against Entity Framework 6.

This project derives provider-specific test classes from `Grammophone.DataAccess.Tests.Cases` and supplies an `EFMusicDomainContainerAdapter` backed by `EFMusicDomainContainer`. It uses SQL Server LocalDB and a scratch `database` folder for integration testing.

It validates the EF6 implementation from [Grammophone.DataAccess.EntityFramework](https://github.com/grammophone/Grammophone.DataAccess.EntityFramework/tree/adaptQueryOperations), including standard LINQ preservation, portable async terminal methods, portable query extensions, and SQL Server exception translation.
