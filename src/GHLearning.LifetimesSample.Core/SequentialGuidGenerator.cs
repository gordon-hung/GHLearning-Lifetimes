namespace GHLearning.LifetimesSample.Core;

internal class SequentialGuidGenerator(
	Guid lifetimeId) : ISequentialGuidGenerator
{
	public Guid GetLifetimeId() => lifetimeId;

	public Task<Guid> NewIdAsync(CancellationToken cancellationToken = default) => Task.FromResult(SequentialGuid.GuidV7.NewGuid());
}
