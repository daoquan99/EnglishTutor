using EnglishLiveTutor.Application.Common.Interfaces;
using EnglishLiveTutor.Application.Common.Models;
using EnglishLiveTutor.Application.Features.Conversations;
using EnglishLiveTutor.Application.Features.Identity;
using EnglishLiveTutor.Application.Features.Learning;
using EnglishLiveTutor.Application.Features.Pronunciation;
using EnglishLiveTutor.Application.Features.Vocabulary;
using EnglishLiveTutor.Domain.Conversations;
using EnglishLiveTutor.Domain.Pronunciation;
using EnglishLiveTutor.Domain.Vocabulary;
using Microsoft.Extensions.DependencyInjection;

namespace EnglishLiveTutor.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Identity Commands
        services.AddTransient<RegisterCommandHandler>();
        services.AddTransient<ICommandHandler<RegisterCommand, IdentityResult<AuthResult>>>(sp => sp.GetRequiredService<RegisterCommandHandler>());

        services.AddTransient<LoginCommandHandler>();
        services.AddTransient<ICommandHandler<LoginCommand, IdentityResult<AuthResult>>>(sp => sp.GetRequiredService<LoginCommandHandler>());

        services.AddTransient<RefreshTokenCommandHandler>();
        services.AddTransient<ICommandHandler<RefreshTokenCommand, IdentityResult<AuthResult>>>(sp => sp.GetRequiredService<RefreshTokenCommandHandler>());

        services.AddTransient<LogoutCommandHandler>();
        services.AddTransient<ICommandHandler<LogoutCommand, IdentityResult>>(sp => sp.GetRequiredService<LogoutCommandHandler>());

        services.AddTransient<AdminCreateUserCommandHandler>();
        services.AddTransient<ICommandHandler<AdminCreateUserCommand, IdentityResult<IdentityPrincipal>>>(sp => sp.GetRequiredService<AdminCreateUserCommandHandler>());

        services.AddTransient<SetUserEnabledCommandHandler>();
        services.AddTransient<ICommandHandler<SetUserEnabledCommand, IdentityResult>>(sp => sp.GetRequiredService<SetUserEnabledCommandHandler>());

        services.AddTransient<SetUserRoleCommandHandler>();
        services.AddTransient<ICommandHandler<SetUserRoleCommand, IdentityResult>>(sp => sp.GetRequiredService<SetUserRoleCommandHandler>());

        services.AddTransient<CreateRoleCommandHandler>();
        services.AddTransient<ICommandHandler<CreateRoleCommand, IdentityResult<string>>>(sp => sp.GetRequiredService<CreateRoleCommandHandler>());

        services.AddTransient<DeleteRoleCommandHandler>();
        services.AddTransient<ICommandHandler<DeleteRoleCommand, IdentityResult>>(sp => sp.GetRequiredService<DeleteRoleCommandHandler>());

        services.AddTransient<CreatePermissionCommandHandler>();
        services.AddTransient<ICommandHandler<CreatePermissionCommand, IdentityResult<string>>>(sp => sp.GetRequiredService<CreatePermissionCommandHandler>());

        services.AddTransient<DeletePermissionCommandHandler>();
        services.AddTransient<ICommandHandler<DeletePermissionCommand, IdentityResult>>(sp => sp.GetRequiredService<DeletePermissionCommandHandler>());

        services.AddTransient<SetRolePermissionCommandHandler>();
        services.AddTransient<ICommandHandler<SetRolePermissionCommand, IdentityResult>>(sp => sp.GetRequiredService<SetRolePermissionCommandHandler>());

        // Identity Queries
        services.AddTransient<GetCurrentUserQueryHandler>();
        services.AddTransient<IQueryHandler<GetCurrentUserQuery, IdentityResult<IdentityPrincipal>>>(sp => sp.GetRequiredService<GetCurrentUserQueryHandler>());

        services.AddTransient<GetIdentityPrincipalQueryHandler>();
        services.AddTransient<IQueryHandler<GetIdentityPrincipalQuery, IdentityPrincipal?>>(sp => sp.GetRequiredService<GetIdentityPrincipalQueryHandler>());

        services.AddTransient<ListUsersQueryHandler>();
        services.AddTransient<IQueryHandler<ListUsersQuery, IReadOnlyList<IdentityUserSummary>>>(sp => sp.GetRequiredService<ListUsersQueryHandler>());

        services.AddTransient<ListRolesQueryHandler>();
        services.AddTransient<IQueryHandler<ListRolesQuery, IReadOnlyList<RoleSummary>>>(sp => sp.GetRequiredService<ListRolesQueryHandler>());

        services.AddTransient<ListPermissionsQueryHandler>();
        services.AddTransient<IQueryHandler<ListPermissionsQuery, IReadOnlyList<string>>>(sp => sp.GetRequiredService<ListPermissionsQueryHandler>());

        // Conversations
        services.AddTransient<CreateConversationCommandHandler>();
        services.AddTransient<ICommandHandler<CreateConversationCommand, ConversationEntity>>(sp => sp.GetRequiredService<CreateConversationCommandHandler>());

        services.AddTransient<UpdateConversationSettingsCommandHandler>();
        services.AddTransient<ICommandHandler<UpdateConversationSettingsCommand, ConversationEntity>>(sp => sp.GetRequiredService<UpdateConversationSettingsCommandHandler>());

        services.AddTransient<DeleteConversationCommandHandler>();
        services.AddTransient<ICommandHandler<DeleteConversationCommand, bool>>(sp => sp.GetRequiredService<DeleteConversationCommandHandler>());

        services.AddTransient<ListConversationsQueryHandler>();
        services.AddTransient<IQueryHandler<ListConversationsQuery, List<object>>>(sp => sp.GetRequiredService<ListConversationsQueryHandler>());

        services.AddTransient<GetConversationHistoryQueryHandler>();
        services.AddTransient<IQueryHandler<GetConversationHistoryQuery, object?>>(sp => sp.GetRequiredService<GetConversationHistoryQueryHandler>());

        // Vocabulary
        services.AddTransient<GenerateVocabularyCommandHandler>();
        services.AddTransient<ICommandHandler<GenerateVocabularyCommand, List<VocabularyFlashcardDto>>>(sp => sp.GetRequiredService<GenerateVocabularyCommandHandler>());

        services.AddTransient<GetVocabularyFlashcardQueryHandler>();
        services.AddTransient<IQueryHandler<GetVocabularyFlashcardQuery, VocabularyFlashcardDto?>>(sp => sp.GetRequiredService<GetVocabularyFlashcardQueryHandler>());

        services.AddTransient<GetVocabularyGenerationModelsQueryHandler>();
        services.AddTransient<IQueryHandler<GetVocabularyGenerationModelsQuery, List<AiModelConfigEntity>>>(sp => sp.GetRequiredService<GetVocabularyGenerationModelsQueryHandler>());

        // Learning
        services.AddTransient<InitializeDailyVocabularyPlanCommandHandler>();
        services.AddTransient<ICommandHandler<InitializeDailyVocabularyPlanCommand, DailyVocabularyPlanResponseDto>>(sp => sp.GetRequiredService<InitializeDailyVocabularyPlanCommandHandler>());

        services.AddTransient<SubmitVocabularyReviewCommandHandler>();
        services.AddTransient<ICommandHandler<SubmitVocabularyReviewCommand, VocabularyFlashcardDto>>(sp => sp.GetRequiredService<SubmitVocabularyReviewCommandHandler>());

        services.AddTransient<GetDailyVocabularyPlanQueryHandler>();
        services.AddTransient<IQueryHandler<GetDailyVocabularyPlanQuery, DailyVocabularyPlanResponseDto>>(sp => sp.GetRequiredService<GetDailyVocabularyPlanQueryHandler>());

        services.AddTransient<GetLearningProgressQueryHandler>();
        services.AddTransient<IQueryHandler<GetLearningProgressQuery, object>>(sp => sp.GetRequiredService<GetLearningProgressQueryHandler>());

        services.AddTransient<GetLearningHistoryQueryHandler>();
        services.AddTransient<IQueryHandler<GetLearningHistoryQuery, object>>(sp => sp.GetRequiredService<GetLearningHistoryQueryHandler>());

        // Pronunciation
        services.AddTransient<AssessPronunciationCommandHandler>();
        services.AddTransient<ICommandHandler<AssessPronunciationCommand, PronunciationAssessmentResultDto>>(sp => sp.GetRequiredService<AssessPronunciationCommandHandler>());

        services.AddTransient<UpdateScoringRubricCommandHandler>();
        services.AddTransient<ICommandHandler<UpdateScoringRubricCommand, ScoringRubricEntity>>(sp => sp.GetRequiredService<UpdateScoringRubricCommandHandler>());

        services.AddTransient<GetPronunciationModelsQueryHandler>();
        services.AddTransient<IQueryHandler<GetPronunciationModelsQuery, List<AiModelConfigEntity>>>(sp => sp.GetRequiredService<GetPronunciationModelsQueryHandler>());

        services.AddTransient<GetActiveScoringRubricQueryHandler>();
        services.AddTransient<IQueryHandler<GetActiveScoringRubricQuery, ScoringRubricEntity?>>(sp => sp.GetRequiredService<GetActiveScoringRubricQueryHandler>());

        services.AddTransient<GetPronunciationHistoryQueryHandler>();
        services.AddTransient<IQueryHandler<GetPronunciationHistoryQuery, List<PronunciationAssessmentResultDto>>>(sp => sp.GetRequiredService<GetPronunciationHistoryQueryHandler>());

        return services;
    }
}
