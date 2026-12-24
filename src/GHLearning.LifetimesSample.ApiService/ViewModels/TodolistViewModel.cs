using GHLearning.LifetimesSample.Core;

namespace GHLearning.LifetimesSample.ApiService.ViewModels;

public record TodolistViewModel(
	 Guid Id,
	 string Title,
	 string Content,
	 TodolistStatus Status,
	 DateTimeOffset CreatedAt,
	 DateTimeOffset UpdatedAt);
