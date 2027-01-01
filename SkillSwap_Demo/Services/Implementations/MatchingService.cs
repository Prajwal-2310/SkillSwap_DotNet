
using SkillSwap_Demo.Enums;
using SkillSwap_Demo.Repositories.Interfaces;
using SkillSwap_Demo.Services.Interfaces;
using SkillSwap_Demo.ViewModels;

namespace SkillSwap_Demo.Services.Implementations
{
    public class MatchingService : IMatchingService
    {
        private readonly IUserSkillRepository _userSkillRepository;
        private readonly IMatchingRepository _matchingRepository;
        private readonly IUserRepository _userRepository;

        public MatchingService(
            IUserSkillRepository userSkillRepository,
            IMatchingRepository matchingRepository,
            IUserRepository userRepository)
        {
            _userSkillRepository = userSkillRepository;
            _matchingRepository = matchingRepository;
            _userRepository = userRepository;
        }

        public async Task<List<MatchResultViewModel>> GetMatchesAsync(
            string currentUserId)
        {
            // Step 1: Get current user's profile
            var currentUser =
                await _userRepository.GetByIdAsync(currentUserId);

            if (currentUser == null || !currentUser.IsActive)
            {
                return new List<MatchResultViewModel>();
            }

            // Step 2: Get current user's skills
            var userSkills =
                await _userSkillRepository.GetByUserIdAsync(currentUserId);

            if (userSkills == null || !userSkills.Any())
            {
                return new List<MatchResultViewModel>();
            }

            // Step 3: Get potential matching users
            var potentialUsers =
                await _matchingRepository.GetPotentialMatchesAsync(
                    currentUserId);

            if (potentialUsers == null || !potentialUsers.Any())
            {
                return new List<MatchResultViewModel>();
            }

            // Step 4: Store matching results
            var matches = new List<MatchResultViewModel>();

            // Step 5: Compare each candidate
            foreach (var candidate in potentialUsers)
            {
                var matchResult = new MatchResultViewModel
                {
                    UserId = candidate.Id,
                    FullName = candidate.FullName,
                    Location = candidate.Location
                };

                // Step 6: Compare candidate skills with current user's skills
                foreach (var candidateSkill in candidate.UserSkills)
                {
                    foreach (var currentSkill in userSkills)
                    {
                        // Candidate can teach a skill I want to learn
                        if (currentSkill.SkillType == SkillType.LEARN &&
                            candidateSkill.SkillType == SkillType.TEACH &&
                            currentSkill.SkillId == candidateSkill.SkillId)
                        {
                            matchResult.CanTeachMe.Add(
                                candidateSkill.Skill.Name);
                        }

                        // Candidate wants to learn a skill I can teach
                        if (currentSkill.SkillType == SkillType.TEACH &&
                            candidateSkill.SkillType == SkillType.LEARN &&
                            currentSkill.SkillId == candidateSkill.SkillId)
                        {
                            matchResult.CanLearnFromMe.Add(
                                candidateSkill.Skill.Name);
                        }
                    }
                }

                // Step 7: Determine match type
                bool hasTeachMatch = matchResult.CanTeachMe.Any();
                bool hasLearnMatch = matchResult.CanLearnFromMe.Any();

                if (hasTeachMatch && hasLearnMatch)
                {
                    matchResult.MatchType = SkillMatchType.MUTUAL;
                }
                else if (hasTeachMatch || hasLearnMatch)
                {
                    matchResult.MatchType = SkillMatchType.ONE_WAY;
                }
                else
                {
                    // Skip candidates without a matching skill
                    continue;
                }

                // Step 8: Check LearningMode compatibility
                matchResult.LearningModeCompatible =
                    IsLearningModeCompatible(
                        currentUser.LearningMode,
                        candidate.LearningMode);

                // Step 9: Check Availability compatibility
                matchResult.AvailabilityCompatible =
                    IsAvailabilityCompatible(
                        currentUser.Availability,
                        candidate.Availability);

                // Step 10: Calculate matching score
                int score = 0;

                if (matchResult.MatchType == SkillMatchType.MUTUAL)
                {
                    score += 75;
                }
                else
                {
                    score += 25;
                }

                if (matchResult.LearningModeCompatible)
                {
                    score += 15;
                }

                if (matchResult.AvailabilityCompatible)
                {
                    score += 10;
                }

                matchResult.MatchScore = score;

                // Step 11: Add result
                matches.Add(matchResult);
            }

            // Step 12: Sort by highest matching score
            return matches
                .OrderByDescending(m => m.MatchScore)
                .ThenByDescending(m =>
                    m.MatchType == SkillMatchType.MUTUAL)
                .ToList();
        }

        // Checks whether two learning modes are compatible
        private bool IsLearningModeCompatible(
            LearningMode currentMode,
            LearningMode candidateMode)
        {
            return currentMode == LearningMode.BOTH ||
                   candidateMode == LearningMode.BOTH ||
                   currentMode == candidateMode;
        }

        // Checks availability using normalized text comparison
        private bool IsAvailabilityCompatible(
            string? currentAvailability,
            string? candidateAvailability)
        {
            if (string.IsNullOrWhiteSpace(currentAvailability) ||
                string.IsNullOrWhiteSpace(candidateAvailability))
            {
                return false;
            }

            return string.Equals(
                currentAvailability.Trim(),
                candidateAvailability.Trim(),
                StringComparison.OrdinalIgnoreCase);
        }
    }
}
