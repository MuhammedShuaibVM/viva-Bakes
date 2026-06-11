using viva_Bakes.Models;

namespace viva_Bakes.Data
{
    public static class BranchRegistry
    {
        private static readonly Dictionary<string, BranchInfo> _branches = new(StringComparer.OrdinalIgnoreCase);

        public static IReadOnlyCollection<BranchInfo> All => _branches.Values;

        public static void Configure(IConfiguration configuration, string contentRootPath)
        {
            _branches.Clear();
            var section = configuration.GetSection("Branches");
            foreach (var child in section.GetChildren())
            {
                var slug = child.Key;
                var dbFile = child["DatabaseFile"] ?? $"viva-{slug}.db";
                var dbPath = Path.Combine(contentRootPath, dbFile);

                var branch = new BranchInfo
                {
                    Slug = slug,
                    DisplayName = child["DisplayName"] ?? $"Viva {slug}",
                    LocationLabel = child["LocationLabel"] ?? slug,
                    DefaultAddress = child["Address"] ?? string.Empty,
                    DefaultPhone = child["Phone"] ?? string.Empty,
                    ConnectionString = $"Data Source={dbPath}"
                };
                _branches[slug] = branch;
            }
        }

        public static bool TryGet(string? slug, out BranchInfo branch)
        {
            if (!string.IsNullOrEmpty(slug) && _branches.TryGetValue(slug, out var found))
            {
                branch = found;
                return true;
            }

            branch = null!;
            return false;
        }

        public static BranchInfo GetRequired(string slug)
        {
            if (TryGet(slug, out var branch))
            {
                return branch;
            }

            throw new InvalidOperationException($"Unknown branch: {slug}");
        }

        public static bool Exists(string? slug) => TryGet(slug, out _);
    }
}
