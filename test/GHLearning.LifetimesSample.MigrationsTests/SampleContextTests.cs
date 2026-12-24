using GHLearning.LifetimesSample.Migrations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GHLearning.LifetimesSample.MigrationsTests;

/// <summary>
/// Works on the model and the generated SQL only; the server version is fixed so no connection is ever opened.
/// </summary>
public sealed class SampleContextTests
{
	private static SampleContext CreateContext()
		=> new(new DbContextOptionsBuilder<SampleContext>()
			.UseMySql("Server=mysql.invalid;Database=sample;", ServerVersion.Parse("8.0.36-mysql"))
			.Options);

	[Fact]
	public void Migrations_Create_Todolist_Table()
	{
		using var context = CreateContext();
		var table = context.Model.FindEntityType(typeof(Todolist))!.GetTableName();

		Assert.Contains($"CREATE TABLE `{table}`", context.GetService<IMigrator>().GenerateScript());
	}

	[Fact]
	public void Migrations_Can_Be_Rolled_Back()
	{
		using var context = CreateContext();
		var table = context.Model.FindEntityType(typeof(Todolist))!.GetTableName();

		var script = context.GetService<IMigrator>().GenerateScript(context.Database.GetMigrations().Last(), Migration.InitialDatabase);

		Assert.Contains($"DROP TABLE `{table}`", script);
	}

	[Fact]
	public void Model_Has_No_Changes_Missing_From_Migrations()
	{
		using var context = CreateContext();

		Assert.False(context.Database.HasPendingModelChanges());
	}
}
