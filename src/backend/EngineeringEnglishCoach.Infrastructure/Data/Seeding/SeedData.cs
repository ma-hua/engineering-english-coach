using System.Globalization;
using EngineeringEnglishCoach.Domain.Entities;
using EngineeringEnglishCoach.Domain.Enums;
using EngineeringEnglishCoach.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EngineeringEnglishCoach.Infrastructure.Data.Seeding;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext context, ILogger logger, string contentRootPath)
    {
        await context.Database.EnsureCreatedAsync();

        if (context.Database.IsRelational())
        {
            // If a stale database file exists with an incomplete schema, recreate it.
            if (!await TableExistsAsync(context, "Words"))
            {
                logger.LogWarning("Detected incomplete database schema. Recreating database.");
                await context.Database.EnsureDeletedAsync();
                await context.Database.EnsureCreatedAsync();
            }

            // Migrations for columns added after initial schema
            await MigrateAddColumnAsync(context, "Conversations", "PausedAt", "TEXT", logger);
            await MigrateAddColumnAsync(context, "Conversations", "CounterpartRole", "INTEGER NOT NULL DEFAULT 1", logger);
            await MigrateAddColumnAsync(context, "Conversations", "MeetingActivity", "INTEGER NOT NULL DEFAULT 1", logger);
            await MigrateAddColumnAsync(context, "Conversations", "DifficultyProfile", "INTEGER NOT NULL DEFAULT 1", logger);
        }

        if (await context.Words.AnyAsync())
        {
            logger.LogInformation("Database already seeded. Skipping word seed.");
        }
        else
        {
            logger.LogInformation("Seeding vocabulary from CSV and curated words...");
            var csvCount = await SeedWordsFromCsvAsync(context, contentRootPath, logger);
            var curatedCount = await SeedCuratedWordsAsync(context, logger);
            await SeedPhrasesAsync(context);
            logger.LogInformation("Seeding complete. CSV words: {CsvCount}, Curated words with Chinese: {CuratedCount}", csvCount, curatedCount);
        }
    }

    private static async Task<int> SeedWordsFromCsvAsync(AppDbContext context, string contentRootPath, ILogger logger)
    {
        var csvPath = Path.Combine(contentRootPath, "..", "..", "..", "docs", "vocabulary", "vocabulary-all.csv");
        csvPath = Path.GetFullPath(csvPath);

        if (!File.Exists(csvPath))
        {
            logger.LogWarning("Vocabulary CSV not found at {Path}. Skipping CSV import.", csvPath);
            return 0;
        }

        logger.LogInformation("Loading vocabulary from {Path}", csvPath);
        var lines = await File.ReadAllLinesAsync(csvPath);
        if (lines.Length < 2)
        {
            logger.LogWarning("Vocabulary CSV is empty or has no data rows.");
            return 0;
        }

        var added = 0;
        var existingTerms = new HashSet<string>(
            await context.Words.Select(w => w.Term.ToLower()).ToListAsync(),
            StringComparer.OrdinalIgnoreCase);

        // Skip header (line 0), parse data rows
        for (var i = 1; i < lines.Length; i++)
        {
            var line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var fields = ParseCsvLine(line);
            if (fields.Length < 4)
            {
                logger.LogWarning("Skipping malformed CSV line {Line}: {Content}", i + 1, line);
                continue;
            }

            var term = fields[0].Trim();
            var meaning = fields[1].Trim();
            var categoryStr = fields[2].Trim();
            var difficultyStr = fields[3].Trim();

            if (string.IsNullOrEmpty(term) || string.IsNullOrEmpty(meaning))
                continue;

            // Skip if already exists (from curated words or previous iteration)
            if (existingTerms.Contains(term.ToLower()))
                continue;

            if (!TryParseCategory(categoryStr, out var category))
            {
                logger.LogWarning("Unknown category '{Category}' for term '{Term}', defaulting to GeneralWorkplace", categoryStr, term);
                category = WordCategory.GeneralWorkplace;
            }

            if (!Enum.TryParse<WordDifficulty>(difficultyStr, ignoreCase: true, out var difficulty))
            {
                logger.LogWarning("Unknown difficulty '{Difficulty}' for term '{Term}', defaulting to Beginner", difficultyStr, term);
                difficulty = WordDifficulty.Beginner;
            }

            var word = Word.Create(term, meaning, category, difficulty, source: "vocabulary-all.csv");
            context.Words.Add(word);
            existingTerms.Add(term.ToLower());
            added++;
        }

        await context.SaveChangesAsync();
        logger.LogInformation("Imported {Count} words from CSV.", added);
        return added;
    }

    private static async Task<int> SeedCuratedWordsAsync(AppDbContext context, ILogger logger)
    {
        var existingTerms = new HashSet<string>(
            await context.Words.Select(w => w.Term.ToLower()).ToListAsync(),
            StringComparer.OrdinalIgnoreCase);

        var curatedWords = new[]
        {
            // ─── Scrum / Agile ───────────────────────────────────────────────
            CreateWord("impediment", "An obstacle or blocker that prevents the team from completing work", WordCategory.Scrum, WordDifficulty.Intermediate,
                notes: "Used in Scrum to describe anything slowing the team down", tags: new[] { "scrum", "blocker", "sprint" },
                chineseMeaning: "阻碍团队完成工作的障碍或阻塞点"),

            CreateWord("velocity", "The amount of work a team completes in a single sprint, measured in story points", WordCategory.Scrum, WordDifficulty.Beginner,
                notes: "Used to forecast how much can be done in future sprints", tags: new[] { "scrum", "metrics", "planning" },
                chineseMeaning: "团队在一个Sprint中完成的工作量，以故事点衡量"),

            CreateWord("retrospective", "A Scrum ceremony held at the end of each sprint to reflect on process and improve", WordCategory.Scrum, WordDifficulty.Intermediate,
                notes: "Often shortened to 'retro'", tags: new[] { "scrum", "ceremony", "improvement" },
                chineseMeaning: "在每个Sprint结束时举行的回顾与改进会议"),

            CreateWord("backlog refinement", "The ongoing process of reviewing, estimating, and prioritising backlog items", WordCategory.Agile, WordDifficulty.Intermediate,
                notes: "Also called backlog grooming", tags: new[] { "agile", "backlog", "planning" },
                chineseMeaning: "持续审查、估算和排列待办事项优先级的过程"),

            CreateWord("increment", "A potentially shippable piece of software produced at the end of a sprint", WordCategory.Scrum, WordDifficulty.Intermediate,
                tags: new[] { "scrum", "delivery" },
                chineseMeaning: "Sprint结束时产出的可交付的软件增量"),

            CreateWord("burndown", "A chart showing remaining work vs. time in a sprint or project", WordCategory.Scrum, WordDifficulty.Beginner,
                tags: new[] { "scrum", "metrics", "chart" },
                chineseMeaning: "显示Sprint或项目中剩余工作量与时间关系的图表"),

            CreateWord("acceptance criteria", "The conditions that a user story must meet to be accepted as complete", WordCategory.Agile, WordDifficulty.Intermediate,
                tags: new[] { "agile", "requirements", "quality" },
                chineseMeaning: "用户故事必须满足的完成验收条件"),

            CreateWord("epic", "A large body of work that can be broken down into smaller user stories", WordCategory.Agile, WordDifficulty.Beginner,
                tags: new[] { "agile", "planning", "requirements" },
                chineseMeaning: "可以拆分为更小用户故事的大型工作项"),

            CreateWord("definition of done", "A shared agreement on what 'done' means for a user story or increment", WordCategory.Scrum, WordDifficulty.Intermediate,
                notes: "Abbreviated as DoD", tags: new[] { "scrum", "quality", "standards" },
                chineseMeaning: "团队对'完成'标准的共识定义"),

            CreateWord("timebox", "A fixed period of time allocated for a specific activity, such as a meeting or sprint", WordCategory.Agile, WordDifficulty.Intermediate,
                tags: new[] { "agile", "time-management" },
                chineseMeaning: "为特定活动（如会议或Sprint）分配的固定时间段"),

            // ─── DevOps / Cloud Native ────────────────────────────────────────
            CreateWord("pipeline", "An automated sequence of steps for building, testing, and deploying software", WordCategory.DevOps, WordDifficulty.Beginner,
                notes: "Refers to CI/CD pipelines", tags: new[] { "devops", "ci-cd", "automation" },
                chineseMeaning: "用于构建、测试和部署软件的自动化步骤序列"),

            CreateWord("deployment", "The process of releasing software to a target environment (staging, production, etc.)", WordCategory.DevOps, WordDifficulty.Beginner,
                tags: new[] { "devops", "release" },
                chineseMeaning: "将软件发布到目标环境（预发布、生产等）的过程"),

            CreateWord("rollback", "Reverting a deployment to a previous stable version after a failed release", WordCategory.DevOps, WordDifficulty.Intermediate,
                tags: new[] { "devops", "incident", "recovery" },
                chineseMeaning: "发布失败后将部署回滚到之前稳定版本的操作"),

            CreateWord("infrastructure as code", "Managing and provisioning infrastructure through machine-readable configuration files", WordCategory.CloudNative, WordDifficulty.Advanced,
                notes: "IaC tools include Terraform, Bicep, Pulumi", tags: new[] { "devops", "iac", "cloud" },
                chineseMeaning: "通过机器可读的配置文件来管理和配置基础设施"),

            CreateWord("canary release", "A deployment strategy where a new version is gradually released to a small subset of users", WordCategory.DevOps, WordDifficulty.Advanced,
                tags: new[] { "devops", "deployment-strategy", "risk" },
                chineseMeaning: "将新版本逐步发布给少量用户的部署策略"),

            CreateWord("container", "A lightweight, isolated unit that packages an application and its dependencies", WordCategory.CloudNative, WordDifficulty.Intermediate,
                notes: "Docker is the most common container runtime", tags: new[] { "devops", "docker", "cloud" },
                chineseMeaning: "将应用及其依赖打包在一起的轻量级隔离单元"),

            CreateWord("orchestration", "Automated management of containerised applications across a cluster of nodes", WordCategory.Kubernetes, WordDifficulty.Advanced,
                notes: "Kubernetes is the de facto orchestration platform", tags: new[] { "kubernetes", "cloud", "infrastructure" },
                chineseMeaning: "跨节点集群对容器化应用的自动化管理"),

            CreateWord("pod", "The smallest deployable unit in Kubernetes, containing one or more containers", WordCategory.Kubernetes, WordDifficulty.Intermediate,
                tags: new[] { "kubernetes", "cloud" },
                chineseMeaning: "Kubernetes中最小的可部署单元，包含一个或多个容器"),

            CreateWord("service mesh", "Infrastructure layer for managing service-to-service communication in a microservices architecture", WordCategory.CloudNative, WordDifficulty.Advanced,
                notes: "Examples: Istio, Linkerd", tags: new[] { "cloud-native", "microservices", "networking" },
                chineseMeaning: "在微服务架构中管理服务间通信的基础设施层"),

            CreateWord("artifact", "A file produced as output of a build process (e.g., compiled binary, Docker image, NuGet package)", WordCategory.DevOps, WordDifficulty.Intermediate,
                tags: new[] { "devops", "build", "ci-cd" },
                chineseMeaning: "构建过程产生的输出文件（如编译产物、Docker镜像、NuGet包）"),

            // ─── General Workplace English ────────────────────────────────────
            CreateWord("escalate", "To raise an issue to a higher authority or priority level when it cannot be resolved at the current level", WordCategory.GeneralWorkplace, WordDifficulty.Intermediate,
                tags: new[] { "workplace", "communication", "management" },
                chineseMeaning: "当问题无法在当前层级解决时，将其上报给更高级别或更高优先级"),

            CreateWord("bandwidth", "The capacity of a person or team to take on additional work", WordCategory.GeneralWorkplace, WordDifficulty.Intermediate,
                notes: "Used figuratively, not literally in this context — 'I don't have the bandwidth for this right now'", tags: new[] { "workplace", "capacity" },
                chineseMeaning: "个人或团队承担额外工作的能力/精力"),

            CreateWord("align", "To ensure that different people, teams, or plans are in agreement and working towards the same goal", WordCategory.GeneralWorkplace, WordDifficulty.Intermediate,
                tags: new[] { "workplace", "collaboration", "communication" },
                chineseMeaning: "确保不同人员、团队或计划达成一致并朝同一目标努力"),

            CreateWord("stakeholder", "A person or group with an interest in the outcome of a project", WordCategory.GeneralWorkplace, WordDifficulty.Beginner,
                tags: new[] { "workplace", "project-management" },
                chineseMeaning: "对项目结果有利益关系的个人或群体"),

            CreateWord("deliverable", "A tangible output or result that must be produced as part of a project", WordCategory.GeneralWorkplace, WordDifficulty.Intermediate,
                tags: new[] { "workplace", "project-management", "planning" },
                chineseMeaning: "项目中必须产出的具体成果或交付物"),

            CreateWord("triage", "The process of assessing and prioritising issues, bugs, or tasks by urgency and importance", WordCategory.GeneralWorkplace, WordDifficulty.Intermediate,
                notes: "Common in bug triage meetings and incident response", tags: new[] { "workplace", "priority", "incident" },
                chineseMeaning: "根据紧急程度和重要性对问题、缺陷或任务进行评估和排序的过程"),

            CreateWord("mitigate", "To take action to reduce the impact or likelihood of a risk", WordCategory.GeneralWorkplace, WordDifficulty.Advanced,
                tags: new[] { "workplace", "risk-management" },
                chineseMeaning: "采取行动以降低风险的影响或发生概率"),

            CreateWord("feasibility", "The degree to which something is possible or practicable given constraints like time, cost, and resources", WordCategory.GeneralWorkplace, WordDifficulty.Advanced,
                tags: new[] { "workplace", "planning", "analysis" },
                chineseMeaning: "在时间、成本、资源等约束条件下某事可行或可实施的程度"),

            CreateWord("action item", "A specific task agreed upon in a meeting that someone is responsible for completing", WordCategory.GeneralWorkplace, WordDifficulty.Beginner,
                tags: new[] { "workplace", "meeting", "task" },
                chineseMeaning: "会议中商定的、由特定人员负责完成的具体任务"),

            CreateWord("technical debt", "The accumulated cost of shortcuts, workarounds, and suboptimal design decisions in software", WordCategory.Agile, WordDifficulty.Intermediate,
                tags: new[] { "agile", "engineering", "quality" },
                chineseMeaning: "软件中因捷径、变通方案和次优设计决策而累积的代价"),

            CreateWord("throughput", "The amount of work completed by a team or system in a given time period", WordCategory.Agile, WordDifficulty.Advanced,
                tags: new[] { "agile", "metrics", "lean" },
                chineseMeaning: "团队或系统在给定时间内完成的工作量"),

            CreateWord("dependency", "A requirement that one task or component must be completed before another can proceed", WordCategory.GeneralWorkplace, WordDifficulty.Beginner,
                tags: new[] { "workplace", "planning", "risk" },
                chineseMeaning: "一项任务或组件必须在另一项之前完成的要求"),

            CreateWord("bottleneck", "A point in a process where flow is restricted, slowing down the entire system", WordCategory.GeneralWorkplace, WordDifficulty.Intermediate,
                tags: new[] { "workplace", "process", "performance" },
                chineseMeaning: "流程中限制流动、拖慢整体系统的瓶颈点"),
        };

        var added = 0;
        foreach (var word in curatedWords)
        {
            if (existingTerms.Contains(word.Term.ToLower()))
            {
                // Update existing word with Chinese meaning if it has one
                var existing = await context.Words.FirstOrDefaultAsync(w => w.Term.ToLower() == word.Term.ToLower());
                if (existing != null && word.ChineseMeaning != null && existing.ChineseMeaning == null)
                {
                    existing.Update(existing.Term, existing.Meaning, existing.Category, existing.Difficulty, existing.Source, existing.Notes, word.ChineseMeaning);
                    added++;
                }
                continue;
            }

            context.Words.Add(word);
            existingTerms.Add(word.Term.ToLower());
            added++;
        }

        await context.SaveChangesAsync();
        logger.LogInformation("Added {Count} curated words (with Chinese translations).", added);
        return added;
    }

    private static async Task<bool> TableExistsAsync(AppDbContext context, string tableName)
    {
        var connection = context.Database.GetDbConnection();
        var shouldClose = connection.State != System.Data.ConnectionState.Open;

        if (shouldClose)
            await connection.OpenAsync();

        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT COUNT(1) FROM sqlite_master WHERE type = 'table' AND name = @name";

            var param = command.CreateParameter();
            param.ParameterName = "@name";
            param.Value = tableName;
            command.Parameters.Add(param);

            var result = await command.ExecuteScalarAsync();
            return Convert.ToInt32(result) > 0;
        }
        finally
        {
            if (shouldClose)
                await connection.CloseAsync();
        }
    }

    private static async Task MigrateAddColumnAsync(AppDbContext context, string tableName, string columnName, string columnType, ILogger logger)
    {
        var connection = context.Database.GetDbConnection();
        var shouldClose = connection.State != System.Data.ConnectionState.Open;
        if (shouldClose) await connection.OpenAsync();

        try
        {
            await using var checkCmd = connection.CreateCommand();
            checkCmd.CommandText = $"SELECT COUNT(1) FROM pragma_table_info('{tableName}') WHERE name = '{columnName}'";
            var exists = Convert.ToInt32(await checkCmd.ExecuteScalarAsync()) > 0;

            if (!exists)
            {
                logger.LogInformation("Adding column {Column} to table {Table}", columnName, tableName);
                await using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = $"ALTER TABLE {tableName} ADD COLUMN {columnName} {columnType}";
                await alterCmd.ExecuteNonQueryAsync();
            }
        }
        finally
        {
            if (shouldClose) await connection.CloseAsync();
        }
    }

    private static async Task SeedPhrasesAsync(AppDbContext context)
    {
        if (await context.Phrases.AnyAsync())
            return;

        var phrases = new[]
        {
            Phrase.Create(
                "follow up",
                "To take further action on a matter after an initial contact or meeting",
                "Used when someone needs to check on progress or continue a discussion later",
                new[] { "I'll follow up with the client about the deployment timeline.", "Can you follow up on that bug report?" },
                WordCategory.GeneralWorkplace),

            Phrase.Create(
                "root cause",
                "The fundamental underlying reason why a problem occurred",
                "Used in incident investigations and retrospectives to distinguish symptoms from actual causes",
                new[] { "We need to identify the root cause before we deploy a fix.", "The root cause was a missing null check in the payment processor." },
                WordCategory.DevOps),

            Phrase.Create(
                "on track",
                "Progressing as planned and expected to meet the deadline",
                "Used in status updates and standups to confirm progress is going well",
                new[] { "The migration is on track for Friday release.", "We're on track to complete the sprint goal." },
                WordCategory.GeneralWorkplace),

            Phrase.Create(
                "out of scope",
                "Not included in the agreed boundaries of the current project, sprint, or task",
                "Used to politely decline additional work that was not planned",
                new[] { "That feature is out of scope for this sprint.", "We agreed the reporting module is out of scope for v1." },
                WordCategory.Agile),

            Phrase.Create(
                "raise a concern",
                "To formally bring up a potential issue or risk for discussion",
                "More professional than 'complain' — shows proactive risk awareness",
                new[] { "I want to raise a concern about the timeline for the database migration.", "The tech lead raised a concern about the security implications." },
                WordCategory.GeneralWorkplace),

            Phrase.Create(
                "workaround",
                "A temporary solution that avoids a problem without fully resolving it",
                "Common in production support and bug triage",
                new[] { "We implemented a workaround to prevent the service from crashing.", "This is a workaround — we still need to fix the underlying issue." },
                WordCategory.DevOps),

            Phrase.Create(
                "take it offline",
                "To continue a detailed discussion outside of the current meeting to avoid consuming everyone's time",
                "Used when a topic needs more depth than the meeting allows",
                new[] { "Let's take this technical discussion offline and schedule a separate call.", "Good point — let's take it offline after standup." },
                WordCategory.GeneralWorkplace),

            Phrase.Create(
                "circle back",
                "To return to a topic or person at a later time",
                "Used when a decision or discussion needs to be deferred",
                new[] { "Let's circle back on this after we get the QA results.", "I'll circle back with the architecture team before we commit." },
                WordCategory.GeneralWorkplace),

            Phrase.Create(
                "single point of failure",
                "A component in a system that, if it fails, will stop the entire system from working",
                "Used in architecture reviews and RCA meetings",
                new[] { "The database is a single point of failure — we need a replica.", "We identified the load balancer as a single point of failure in our architecture." },
                WordCategory.CloudNative),

            Phrase.Create(
                "move the needle",
                "To make a meaningful impact or noticeable progress on a goal",
                "Used in business and product discussions about priorities",
                new[] { "This feature will really move the needle on user engagement.", "We need to focus on work that moves the needle for our customers." },
                WordCategory.GeneralWorkplace),
        };

        context.Phrases.AddRange(phrases);
        await context.SaveChangesAsync();
    }

    private static Word CreateWord(
        string term,
        string meaning,
        WordCategory category,
        WordDifficulty difficulty,
        string? source = null,
        string? notes = null,
        string[]? tags = null,
        string? chineseMeaning = null)
    {
        var word = Word.Create(term, meaning, category, difficulty, source, notes, chineseMeaning);
        if (tags?.Length > 0)
            word.SetTags(tags);
        return word;
    }

    private static bool TryParseCategory(string value, out WordCategory category)
    {
        var normalized = value.Replace(" ", "").Replace("-", "").Replace("_", "");
        if (Enum.TryParse(normalized, ignoreCase: true, out category))
            return true;

        // Handle common variations
        category = normalized.ToLower() switch
        {
            "cloudnative" or "cloud" => WordCategory.CloudNative,
            "generalworkplace" or "general" or "workplace" => WordCategory.GeneralWorkplace,
            "medicalsoftware" or "medical" => WordCategory.MedicalSoftware,
            "azuredevops" or "azure" => WordCategory.AzureDevOps,
            "k8s" => WordCategory.Kubernetes,
            _ => WordCategory.GeneralWorkplace
        };
        return true;
    }

    /// <summary>
    /// Parse a CSV line, handling quoted fields that may contain commas.
    /// </summary>
    private static string[] ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var current = new System.Text.StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (c == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++; // skip escaped quote
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                fields.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        fields.Add(current.ToString());
        return fields.ToArray();
    }
}
